# Text to Speech / 文本转语音

Requires the OpenVINO GenAI 2026.5+ C API and an exported SpeechT5, Kokoro, or
Qwen3-TTS model directory. The Windows sample restores runtime 2026.5.0 by default.

需要 OpenVINO GenAI 2026.5+ C API，以及已导出的 SpeechT5、Kokoro 或 Qwen3-TTS
模型目录。Windows 示例默认还原 runtime 2026.5.0；模型权重需要自行准备。

```powershell
dotnet run --project samples/GenAI/TextToSpeech -- --help
dotnet run --project samples/GenAI/TextToSpeech -- --model D:/models/speecht5-ov --prompt "Hello from OpenVINO." --output speech.wav
```

Use repeated `--prompt` options for batch generation. Multiple waveforms are
written as `speech-1.wav`, `speech-2.wav`, etc. The sample writes mono PCM16 WAV
using the output sample rate reported by the runtime.

重复传入 `--prompt` 可批量生成，每条文本输出一个 WAV 文件。输出采样率取自结果，
不会固定成某个值；输出文件为单声道 PCM16 WAV。

Kokoro requires `--speaker-embedding voice.bin`: a model-specific, little-endian
float32 binary tensor whose element count matches `GetSpeakerEmbeddingShape()`.
Other models may use a default voice. `--language`, `--speaker`, `--instruction`,
and `--speed` are model-specific options; check the model's documentation.

Kokoro 必须传入 `--speaker-embedding voice.bin`，其内容为与模型匹配的小端 float32
二进制张量，元素数量与 `GetSpeakerEmbeddingShape()` 一致。其他模型可以使用其默认
说话人。语言、说话人名称、指令、速度参数只对相应模型生效，请按模型说明设置。

For voice cloning, use `SpeechGenerationConfig.SetReferenceAudio()` (F32 at
24000 Hz, no automatic resampling), `SetReferenceText()`, or
`SetReferenceCodecIds()` (I64) in your application. This CLI does not load or
resample reference audio. The C API returns complete audio results; it does not
expose an audio streaming callback.

声音克隆可在应用中使用 F32、24000 Hz 的参考音频及参考文本，或 I64 参考 codec IDs。
本命令行示例不负责参考音频的读取和重采样。当前 C API 返回完整音频结果，不提供音频流回调。
