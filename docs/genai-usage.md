# OpenVINO GenAI Usage / GenAI 使用说明

## Overview / 概览

The `OpenVinoSharp.GenAI` namespace wraps the OpenVINO GenAI C API in the same repository as the core OpenVINO C# API. The GenAI native library remains optional: applications that only use `Core`, `Model`, `Tensor`, `CompiledModel`, or `InferRequest` do not load `openvino_genai_c`.

`OpenVinoSharp.GenAI` 命名空间封装 OpenVINO GenAI C API，并与基础 OpenVINO C# API 放在同一仓库中。GenAI 原生库保持可选加载：只使用 `Core`、`Model`、`Tensor`、`CompiledModel` 或 `InferRequest` 的应用不会加载 `openvino_genai_c`。

Covered wrappers:

- `GenerationConfig`
- `LLMPipeline`
- `DecodedResults`
- `PerformanceMetrics`
- `JsonContainer`
- `ChatHistory`
- `WhisperGenerationConfig`
- `WhisperPipeline`
- `WhisperDecodedResults`
- `WhisperDecodedResultChunk`
- `VLMPipeline`
- `VLMDecodedResults`
- `SpeechGenerationConfig` (GenAI 2026.5+)
- `TextToSpeechPipeline` (GenAI 2026.5+)
- `TextToSpeechDecodedResults` (GenAI 2026.5+)

## Runtime Loading / Runtime 加载

Install a GenAI runtime package when using `OpenVinoSharp.GenAI`:

```bash
dotnet add package JYPPX.OpenVINO.CSharp.API
dotnet add package JYPPX.OpenVINO.GenAI.runtime.win
```

Use the platform-specific GenAI runtime package for normal applications. Set
`OPENVINO_GENAI_RUNTIME_DIR` or initialize with an explicit library path only
when validating a local native runtime build.

正常应用请安装对应平台的 GenAI runtime NuGet 包。只有在验证本地 native runtime 构建时，
才需要设置 `OPENVINO_GENAI_RUNTIME_DIR` 或传入显式库路径。

```csharp
using OpenVinoSharp.GenAI;

GenAI.Initialize();

// Optional local native runtime override for diagnostics only.
GenAI.Initialize(
    @"D:\local-runtimes\openvino_genai\runtime\bin\intel64\Release\openvino_genai_c.dll");
```

## Text Generation / 文本生成

```csharp
using OpenVinoSharp.GenAI;

GenAI.Initialize();

using var config = new GenerationConfig()
    .SetMaxNewTokens(128)
    .SetTemperature(0.7f)
    .SetTopP(0.9f)
    .SetStopStrings("</s>");

using var pipe = new LLMPipeline(@"D:\models\qwen2.5-ov", "CPU");
using DecodedResults results = pipe.Generate("你好，请介绍 OpenVINO。", config);

Console.WriteLine(results.Text);
```

## Streaming / 流式输出

```csharp
using var pipe = new LLMPipeline(@"D:\models\qwen2.5-ov", "GPU");

using DecodedResults results = pipe.Generate(
    "Write a short introduction for OpenVINO GenAI.",
    text =>
    {
        Console.Write(text);
        return StreamingStatus.Running;
    });
```

## Chat History / 聊天历史

```csharp
using var history = new ChatHistory()
    .AddUserMessage("你好")
    .AddAssistantMessage("你好，请问有什么可以帮你？")
    .AddUserMessage("请用一句话解释 OpenVINO。");

using var pipe = new LLMPipeline(@"D:\models\chat-model-ov", "CPU");
using DecodedResults results = pipe.GenerateWithHistory(history);
Console.WriteLine(results.Text);
```

## Whisper / 语音识别

`WhisperGenerationConfig` configures Whisper decoding. `WhisperPipeline` accepts raw `float` speech samples and returns `WhisperDecodedResults`.

`WhisperGenerationConfig` 用于配置 Whisper 解码行为。`WhisperPipeline` 接收原始 `float` 语音采样并返回 `WhisperDecodedResults`。

```csharp
using OpenVinoSharp.GenAI;

GenAI.Initialize();

using var whisperConfig = new WhisperGenerationConfig()
    .SetLanguage("zh")
    .SetTask("transcribe")
    .SetReturnTimestamps(true)
    .SetInitialPrompt("你好 OpenVINO")
    .SetHotwords("OpenVINO 热词");

using var pipe = new WhisperPipeline(@"D:\models\whisper-ov", "CPU");
using WhisperDecodedResults results = pipe.Generate(rawSpeechFloatArray, whisperConfig);

Console.WriteLine(results.GetString());

if (results.HasChunks)
{
    for (ulong i = 0; i < results.ChunkCount; i++)
    {
        using WhisperDecodedResultChunk? chunk = results.GetChunkAt(i);
        Console.WriteLine($"{chunk?.StartTimestamp}-{chunk?.EndTimestamp}: {chunk?.Text}");
    }
}
```

## VLM / 视觉语言模型

`VLMPipeline` supports text-only prompts, optional image tensors, chat-history generation, and streaming callbacks. Image tensors are borrowed during the call; callers still own and dispose the `Tensor` instances.

`VLMPipeline` 支持纯文本 prompt、可选图像 Tensor、聊天历史生成和流式回调。图像 Tensor 在调用期间是借用关系，仍由调用方负责释放。

```csharp
using OpenVinoSharp;
using OpenVinoSharp.GenAI;

GenAI.Initialize();

using var config = new GenerationConfig().SetMaxNewTokens(64);
using var pipe = new VLMPipeline(@"D:\models\vlm-ov", "CPU");

// Optional image tensors. They remain owned by the caller.
Tensor[] images = LoadImageTensors();

using VLMDecodedResults results = pipe.Generate("Describe this image.", images, config);
Console.WriteLine(results.Text);
```

## Text to Speech / 文本转语音（3.4.0+）

The GenAI 2026.5 C API adds SpeechT5, Kokoro, and Qwen3-TTS. TTS is checked on
demand: missing speech entry points do not prevent existing LLM, Whisper, or VLM
features from loading. See [API / runtime compatibility](runtime-compatibility.md).

GenAI 2026.5 C API 增加 SpeechT5、Kokoro、Qwen3-TTS 语音合成能力。只有使用时才检查
相应入口，旧 runtime 不会因为缺少 TTS 而无法使用原有功能。

```csharp
using OpenVinoSharp.GenAI;

if (GenAI.IsAvailable && GenAI.IsTextToSpeechAvailable)
{
    using var pipe = new TextToSpeechPipeline("models/tts", "CPU");
    using var config = pipe.GetGenerationConfig();
    using var result = pipe.Generate("Hello from C sharp.", config: config);
    using var speech = result.GetSpeechAt(0);
    float[] waveform = speech.GetFloatData();
    uint sampleRate = result.SampleRate;
}
```

Use `GenerateBatch(string[])` for multiple prompts. Returned tensors and metrics
are independently owned and must be disposed. Input speaker tensors and configuration
objects remain caller-owned. Kokoro requires a model-specific F32 speaker tensor;
query `GetSpeakerEmbeddingShape()` before constructing it.

多文本使用 `GenerateBatch(string[])`。返回的音频 Tensor 与性能指标都需要释放，输入的
说话人 Tensor 和配置仍由调用方拥有。Kokoro 需要与模型匹配的 F32 说话人嵌入，可通过
`GetSpeakerEmbeddingShape()` 查询形状。

For Qwen3-TTS, `Language`, `Speaker`, `Instruction`, and `ReferenceText` apply to the
corresponding model variants. Reference audio must be F32 at 24000 Hz; the API does
not resample. Reference codec IDs use I64. `NonStreamingMode` controls prompt assembly;
it does not enable an audio streaming callback. TTS metric throughput is samples/s.
On Windows, upstream 2026.5 may reject non-ASCII JSON configuration paths; use an
ASCII path with `new SpeechGenerationConfig(jsonPath)`.

Qwen3-TTS 的语言、说话人、指令、参考文本等字段由具体模型变体决定。参考音频需要
F32、24000 Hz，API 不自动重采样；参考 codec IDs 使用 I64。`NonStreamingMode`
控制提示词构造，不是音频流回调。语音吞吐量单位为 samples/s。Windows 原生 2026.5
读取中文路径 JSON 时可能失败，配置 JSON 请使用 ASCII 路径。

完整运行与 WAV 输出见 [TTS 示例](articles/samples/genai-text-to-speech.md)。

## Model-Gated Tests / 模型门控测试

Pipeline integration tests are skipped unless model directories are configured:

```powershell
$env:OPENVINO_GENAI_WHISPER_MODEL_DIR = "D:\models\whisper-ov"
$env:OPENVINO_GENAI_VLM_MODEL_DIR = "D:\models\vlm-ov"
$env:OPENVINO_GENAI_TTS_MODEL_DIR = "D:\models\tts-with-default-voice-ov"
dotnet test tests/OpenVINO.CSharp.API.Tests/OpenVINO.CSharp.API.Tests.csproj --framework net8.0
```
