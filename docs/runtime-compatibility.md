# API 与 runtime 兼容性 / API and Runtime Compatibility

托管 API 包与 native runtime 独立发布。API 版本描述 C# 能力，runtime 版本描述实际
执行推理的原生库；两者不要求版本号相同。选型时先看推荐组合，再看所用功能需要的入口。

The managed API and native runtimes are versioned independently. Use the recommended
combination for new applications; an older runtime can keep serving features whose
native entry points it provides.

## 推荐组合 / Recommended Combinations

| 托管 API | Core runtime NuGet | GenAI runtime NuGet（可选） | 说明 |
| --- | --- | --- | --- |
| 3.3.1（已发布） | 2026.3.0 | 2026.3.0 | 上一稳定版本的对齐组合 |
| 3.4.1 | 2026.5.0 | 2026.5.0 | 当前推荐组合；VLM 初始化最多四组属性，包含 TTS |
| 3.4.0 | 2026.5.0 | 2026.5.0 | 前一版本的对齐组合，包含 TTS |
| 3.4.0–3.4.1 | 2026.3.0 | 2026.3.0 | 既有功能兼容路径；不包含 TTS 和属性数组入口 |

GenAI 官方归档版本为 `2026.5.0.0`，其 NuGet runtime 版本为 `2026.5.0`。
Core 与 GenAI 同时使用时，应来自同一套官方 runtime 发行版。GenAI runtime 包已经包含
Core 依赖，通常只需安装对应平台的 GenAI 包；不要另外混入不同版本的 Core DLL。

GenAI archives use `2026.5.0.0`; NuGet packages use `2026.5.0`. A GenAI runtime
package includes its Core dependencies. Keep these native components from the same
release and avoid deploying another Core version alongside them.

## 按功能选择 / Feature Requirements

| 能力 | 原生要求 | 缺少新入口时的行为 |
| --- | --- | --- |
| 既有 Core 模型读取、张量和推理 | 所调用的既有 C API 入口 | 不增加全局版本限制 |
| Core 编译、设备属性字典（1–3 组） | 原有变参入口或新的数组入口 | 自动回退原有调用 |
| Core 编译、设备属性字典（4 组及以上） | 对应 `*_props` / `ov_core_set_properties`，官方 2026.4+ | 调用该功能时抛 `NotSupportedException` |
| `CompiledModel.SetProperties()` | 多属性需要 `ov_compiled_model_set_properties`，官方 2026.4+ | 单属性回退；多属性在修改前报不支持 |
| 带属性的远程上下文、远程张量 | 对应 `*_props`，官方 2026.4+ | 空属性回退；非空属性按需报不支持 |
| 预处理颜色平面名称 | 新数组入口，或旧变参入口 | 旧调用最多四个平面名称 |
| AUTO `COMPILE_FOR_ALL` 属性 | 官方 2026.5+ 的 AUTO 插件，并配置缓存目录 | 由插件验证属性，不仅由 C 导出符号判断 |
| LLM、Whisper、VLM | 所调用的 GenAI 入口 | 不要求具备 TTS 入口 |
| VLM 初始化四组属性（API 3.4.1+） | 既有 `ov_genai_vlm_pipeline_create` 变参入口；已验证 2026.3 / 2026.5 的原生调用 | 不依赖 Core 属性数组入口；超过四组在进入原生调用前报错 |
| 文本转语音、语音生成配置 | 对应 `ov_genai_*speech*` 入口，官方 2026.5+ | 使用时报告缺失入口；其余功能继续可用 |

上述版本是对应官方接口的引入版本。定制 runtime 可能裁剪或回移植功能，因此实际导出
符号决定入口是否可用；设备、插件、模型格式和驱动等要求仍需分别满足。入口存在并不等于
某种模型或硬件必然可用，也不保证任意更早或未来版本都兼容。

Versions above identify upstream introduction points. Export checks also accommodate
custom builds, but cannot guarantee device, model, driver, or plugin support.

## 运行时检查 / Capability Checks

初始化不会一次性检查所有新增符号。`Core` 不会加载 GenAI；普通 GenAI 功能也不会在
启动时强制要求 TTS。调用新增方法时若缺少其依赖入口，会给出入口名称及建议版本。

```csharp
using OpenVinoSharp;
using OpenVinoSharp.GenAI;

bool supportsPropertyArrays = Ov.IsFunctionAvailable("ov_core_compile_model_props");

// GenAI is optional: first check that its native library can be loaded.
bool supportsSpeech = GenAI.IsAvailable && GenAI.IsTextToSpeechAvailable;
if (supportsSpeech)
{
    using var pipeline = new TextToSpeechPipeline("models/tts", "CPU");
    using var result = pipeline.Generate("Hello from OpenVINO.");
    using var waveform = result.GetSpeechAt(0);
    float[] samples = waveform.GetFloatData();
    uint sampleRate = result.SampleRate;
}
```

`IsFunctionAvailable()` 对缺少的符号返回 `false`；原生库本身无法加载时仍抛加载异常。
`IsTextToSpeechAvailable` 显式读取时检查全部 56 个 TTS 入口。它不会在其他 GenAI
功能初始化时执行；也不会加载模型或验证某个 TTS 模型能否生成。

On modern .NET, the default import resolver uses the same loaded library handle as
capability probes. If an application installs its own assembly import resolver first,
that resolver is retained; the application must route imports to the runtime selected
by `Ov.Initialize()` / `GenAI.Initialize()`. Select native paths before the first use,
and use separate processes to test different runtime versions.

现代 .NET 的默认入口解析与能力检查使用相同的已加载句柄。应用若预先注册了自己的程序集
解析器，本库会保留它；此时应用应确保其解析结果与初始化时选择的 runtime 一致。
必须在首次使用前确定原生路径；切换 runtime 版本请重新启动进程。

## 验证范围 / Validation Scope

新增兼容性 CI 配置为分别使用 Windows x64 Core / GenAI 2026.3.0 和 2026.5.0：检查实际版本、
符号探测、三组属性编译及 ReLU 推理、四组属性行为、Unicode 模型路径和旧 GenAI 配置。
2026.5 额外验证 TTS 配置字段、UTF-8 文本、布尔值和张量所有权。

模型推理测试需要对应模型，不能用配置测试代替端到端验证。语音生成测试通过
`OPENVINO_GENAI_TTS_MODEL_DIR` 指定支持默认说话人的已导出模型；未提供时明确跳过。
其他操作系统、GPU、实际语音模型及部署设备应由应用在目标环境中回归验证。

参见 [3.4.1 版本说明](release-notes/3.4.1.md)、[3.4.0 版本说明](release-notes/3.4.0.md) 和
[TTS 示例](articles/samples/genai-text-to-speech.md)。
