# C# 文本转语音 / Text to Speech

3.4.0 新增 `TextToSpeechPipeline`，对应 OpenVINO GenAI 2026.5 C API。
可以为单条或多条文本生成音频，读取每条 F32 波形及输出采样率，并使用
`SpeechGenerationConfig` 配置对应模型的语音参数。

## 环境和模型

需要已导出的 SpeechT5、Kokoro 或 Qwen3-TTS 模型目录，不能直接传入 PyTorch
检查点或任意单个 ONNX 文件。Windows 示例默认安装 GenAI runtime 2026.5.0，
其他平台需选择对应 runtime 包，具体部署要求见 [兼容说明](../../runtime-compatibility.md)。

Kokoro 需要模型对应的 F32 说话人嵌入；其他模型可使用其默认说话人。
Qwen3-TTS 各变体支持的语言、说话人、指令和参考音频参数可能不同，应按模型说明设置。

## 运行示例

从仓库根目录执行：

```powershell
dotnet run --project samples/GenAI/TextToSpeech -- --help
dotnet run --project samples/GenAI/TextToSpeech -- --model D:/models/speecht5-ov --prompt "Hello from OpenVINO." --output speech.wav
```

重复 `--prompt` 参数可使用批量生成，每条文本输出一个 `speech-<序号>.wav`。
示例按结果报告的采样率保存单声道 PCM16 WAV，不依赖系统音频播放组件。
Kokoro 请额外传 `--speaker-embedding voice.bin`：文件为小端 float32 数组，
元素数量应与 `GetSpeakerEmbeddingShape()` 一致。

## C# 调用

```csharp
using OpenVinoSharp.GenAI;

if (!GenAI.IsAvailable || !GenAI.IsTextToSpeechAvailable)
    throw new NotSupportedException("Text-to-speech requires GenAI 2026.5+ C entry points.");

using var pipeline = new TextToSpeechPipeline("models/tts", "CPU");
using var config = pipeline.GetGenerationConfig();
using var results = pipeline.GenerateBatch(new[] { "Hello.", "Welcome." }, config: config);
for (ulong i = 0; i < results.SpeechCount; i++)
{
    using var waveform = results.GetSpeechAt(i);
    float[] samples = waveform.GetFloatData();
    uint sampleRate = results.SampleRate;
    // Send samples to your audio writer or playback component.
}
```

结果、Tensor、配置和性能指标都有各自的原生资源，使用后需释放。
结果中取出的 Tensor 可在结果释放后独立使用。

参考音频必须为 24000 Hz 的 F32 张量；API 不会自动重采样。参考 codec IDs 为 I64。
当前 C API 返回完整语音结果，没有音频流回调。`NonStreamingMode` 是 Qwen3-TTS
的提示词构造选项，与返回音频流无关。

示例源码和完整参数说明见
[samples/GenAI/TextToSpeech](https://github.com/guojin-yan/OpenVINO-CSharp-API/tree/csharp3.3/samples/GenAI/TextToSpeech)。
本次已验证配置与互操作；实际语音生成尚需准备模型并在目标设备验证，详见
[3.4.0 版本说明](../../release-notes/3.4.0.md)。
