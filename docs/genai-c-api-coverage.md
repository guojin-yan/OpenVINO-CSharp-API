# OpenVINO GenAI C API Coverage / GenAI C API 覆盖矩阵

Source headers: [OpenVINO GenAI 2026.5.0.0 C headers](https://github.com/openvinotoolkit/openvino.genai/tree/2026.5.0.0/src/c/include/openvino/genai/c).

Compared with 2026.3.0.0, the existing nine headers are unchanged. Two new headers
add 56 speech functions (40 configuration + 16 pipeline/results), all wrapped in
3.4.0. This describes C API coverage, not all features of the upstream
C++ or Python APIs.

相较 2026.3.0.0，原有九份 C 头文件未变化；两份新增头文件共增加 56 个语音接口，
3.4.0 已全部封装。这里统计 C API 覆盖，不代表上游 C++ / Python 的全部能力。

## Covered / 已覆盖

| Header | C# wrapper | Ownership and ABI notes |
| --- | --- | --- |
| `generation_config.h` | `GenerationConfig` | `size_t` maps to `UIntPtr`; C bool uses 1-byte marshalling; UTF-8 strings are explicitly allocated and freed. |
| `llm_pipeline.h` | `LLMPipeline`, `DecodedResults` | Pipeline and decoded results own native pointers; streaming callbacks are kept alive for the native call. |
| `perf_metrics.h` | `PerformanceMetrics` | Metrics returned by result objects are owned by managed wrappers and released with the matching native free function. |
| `json_container.h` | `JsonContainer` | JSON strings use the two-call UTF-8 buffer pattern. |
| `chat_history.h` | `ChatHistory` | Message JSON containers returned from native are owned by managed wrappers. |
| `whisper_generation_config.h` | `WhisperGenerationConfig` | Optional native strings map `NOT_FOUND` to `null`; token arrays are pinned only for the native call. |
| `whisper_pipeline.h` | `WhisperPipeline`, `WhisperDecodedResults`, `WhisperDecodedResultChunk` | Raw audio buffers are pinned for `generate`; result chunks and metrics are owned by returned wrappers. Whisper metrics use the exported decoded-results metrics free function because 2026.3 does not export a generic metrics free symbol. |
| `vlm_pipeline.h` | `VLMPipeline`, `VLMDecodedResults` | Image tensors are borrowed from callers; only the pointer array is pinned during native calls. |
| `speech_generation_config.h` | `SpeechGenerationConfig` | 40 functions; bool = byte, uint32_t = uint. Base generation config is copied. F32 reference audio (24000 Hz) and I64 codec IDs are copied in/out; returned tensors must be disposed. |
| `text2speech_pipeline.h` | `TextToSpeechPipeline`, `TextToSpeechDecodedResults` | 16 functions; single/batch text, owned waveforms and sample rate, optional voice tensors, and metrics released with the dedicated speech metrics free function. No audio streaming callback is exported. |
| `visibility.h` | No managed wrapper required | Macro-only export/visibility header. |

## Runtime Loading / Runtime 加载

- 基础 OpenVINO API 不会主动加载 `openvino_genai_c`。
- GenAI runtime only loads when code calls `OpenVinoSharp.GenAI` APIs such as `GenAI.Initialize`, `GenerationConfig`, `LLMPipeline`, `WhisperPipeline`, or `VLMPipeline`.
- `OPENVINO_GENAI_RUNTIME_DIR` can point to a GenAI runtime root for local development, but official NuGet runtime packages are built from GitHub Actions downloads of Intel archives.
- TTS symbols are checked only when the feature is requested. Older GenAI runtimes can keep using existing APIs. See [runtime compatibility](runtime-compatibility.md).

## ABI Rules / ABI 规则

- `size_t` maps to `UIntPtr`, with public `ulong` helpers where convenient.
- C `bool` maps to a 1-byte value (`byte`) at the P/Invoke boundary.
- `char*` and `const char*` are represented as `IntPtr` and converted with explicit UTF-8 helpers.
- `char**` and arrays are pinned or allocated for the shortest possible native call scope.
- Owned native pointers use `DisposableOvObject` and matching `*_free` functions.
- Borrowed native pointers, such as VLM input tensors, remain owned by the caller and are documented in XML comments.
- OpenVINO GenAI 2026.3 exports `ov_genai_vlm_pipeline_generate_with_history`; the managed VLM sample uses this history-based API. The older `start_chat`/`finish_chat` entry points remain available but are marked obsolete by the managed wrapper.

## Test Coverage / 测试覆盖

- Runtime-gated unit tests cover config objects, JSON containers, chat history, default decoded result objects, metrics release paths, and constructor validation.
- TTS capability-gated tests cover numeric and boolean fields, UTF-8 text, base configuration copies, JSON loading, tensor element types, deep copies, and disposal.
- Model-gated integration tests use:
  - `OPENVINO_GENAI_WHISPER_MODEL_DIR`
  - `OPENVINO_GENAI_VLM_MODEL_DIR`
  - `OPENVINO_GENAI_TTS_MODEL_DIR` (an exported model with a default voice)
- When model variables are absent, xUnit marks those pipeline integration tests as skipped.
