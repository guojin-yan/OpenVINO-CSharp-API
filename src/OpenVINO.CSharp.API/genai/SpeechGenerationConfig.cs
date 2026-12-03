// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

#nullable enable

using System;
using OpenVinoSharp.Internal;
using OpenVinoSharp.native;

namespace OpenVinoSharp.GenAI
{
    /// <summary>
    /// SpeechT5、Kokoro、Qwen3-TTS 语音生成配置，需要提供语音合成入口的 GenAI runtime（2026.5+）。
    /// Speech generation configuration for SpeechT5, Kokoro, and Qwen3-TTS (GenAI 2026.5+).
    /// Construction checks this feature only; older runtimes can continue using other GenAI APIs.
    /// </summary>
    public sealed class SpeechGenerationConfig : DisposableOvObject
    {
        /// <summary>创建默认配置 / Creates a default speech generation configuration.</summary>
        public SpeechGenerationConfig()
        {
            RuntimeCompatibility.RequireGenAI(nameof(GenAINativeMethods.ov_genai_speech_generation_config_free));
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_create(ref _ptr));
        }

        /// <summary>
        /// 从 JSON 文件加载配置 / Loads configuration from a JSON file.
        /// The upstream 2026.5 Windows implementation may reject non-ASCII JSON file paths; use an ASCII path.
        /// </summary>
        public SpeechGenerationConfig(string jsonPath)
        {
            if (string.IsNullOrEmpty(jsonPath))
                throw new ArgumentException("JSON path cannot be empty.", nameof(jsonPath));
            RuntimeCompatibility.RequireGenAI(nameof(GenAINativeMethods.ov_genai_speech_generation_config_free));
            ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptr(jsonPath, path =>
                GenAINativeMethods.ov_genai_speech_generation_config_create_from_json(path, ref _ptr)));
        }

        internal SpeechGenerationConfig(IntPtr ptr) : base(ptr) { }

        /// <summary>释放拥有的原生配置 / Releases the owned native configuration.</summary>
        protected override void DisposeUnmanaged()
        {
            if (_ptr != IntPtr.Zero)
            {
                GenAINativeMethods.ov_genai_speech_generation_config_free(_ptr);
                _ptr = IntPtr.Zero;
            }
            base.DisposeUnmanaged();
        }

        /// <summary>验证参数组合 / Validates the configuration.</summary>
        public void Validate()
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_validate(_ptr));
        }

        /// <summary>返回独立的文本生成配置副本，调用方负责释放 / Returns an owned independent GenerationConfig copy.</summary>
        public GenerationConfig GetGenerationConfig()
        {
            ThrowIfDisposed();
            IntPtr config = IntPtr.Zero;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_generation_config(_ptr, ref config));
            return new GenerationConfig(config);
        }

        /// <summary>仅更新基础文本生成字段，保留语音专用字段 / Applies base generation fields while preserving speech-specific fields.</summary>
        public SpeechGenerationConfig SetGenerationConfig(GenerationConfig config)
        {
            ThrowIfDisposed();
            if (config == null)
                throw new ArgumentNullException(nameof(config));
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_generation_config(_ptr, config.OvPtr));
            GC.KeepAlive(config);
            return this;
        }

        /// <summary>SpeechT5 minimum output/input length ratio.</summary>
        public float MinLengthRatio { get => GetMinLengthRatio(); set => SetMinLengthRatio(value); }

        /// <summary>Sets speecht5 minimum output/input length ratio.</summary>
        public SpeechGenerationConfig SetMinLengthRatio(float value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_minlenratio(_ptr, value));
            return this;
        }

        /// <summary>Gets speecht5 minimum output/input length ratio.</summary>
        public float GetMinLengthRatio()
        {
            ThrowIfDisposed();
            float value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_minlenratio(_ptr, ref value));
            return value;
        }

        /// <summary>SpeechT5 maximum output/input length ratio.</summary>
        public float MaxLengthRatio { get => GetMaxLengthRatio(); set => SetMaxLengthRatio(value); }

        /// <summary>Sets speecht5 maximum output/input length ratio.</summary>
        public SpeechGenerationConfig SetMaxLengthRatio(float value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_maxlenratio(_ptr, value));
            return this;
        }

        /// <summary>Gets speecht5 maximum output/input length ratio.</summary>
        public float GetMaxLengthRatio()
        {
            ThrowIfDisposed();
            float value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_maxlenratio(_ptr, ref value));
            return value;
        }

        /// <summary>SpeechT5 decoding stop threshold.</summary>
        public float Threshold { get => GetThreshold(); set => SetThreshold(value); }

        /// <summary>Sets speecht5 decoding stop threshold.</summary>
        public SpeechGenerationConfig SetThreshold(float value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_threshold(_ptr, value));
            return this;
        }

        /// <summary>Gets speecht5 decoding stop threshold.</summary>
        public float GetThreshold()
        {
            ThrowIfDisposed();
            float value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_threshold(_ptr, ref value));
            return value;
        }

        /// <summary>Kokoro speech speed multiplier.</summary>
        public float Speed { get => GetSpeed(); set => SetSpeed(value); }

        /// <summary>Sets kokoro speech speed multiplier.</summary>
        public SpeechGenerationConfig SetSpeed(float value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_speed(_ptr, value));
            return this;
        }

        /// <summary>Gets kokoro speech speed multiplier.</summary>
        public float GetSpeed()
        {
            ThrowIfDisposed();
            float value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_speed(_ptr, ref value));
            return value;
        }

        /// <summary>Maximum phoneme length.</summary>
        public uint MaxPhonemeLength { get => GetMaxPhonemeLength(); set => SetMaxPhonemeLength(value); }

        /// <summary>Sets maximum phoneme length.</summary>
        public SpeechGenerationConfig SetMaxPhonemeLength(uint value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_max_phoneme_length(_ptr, value));
            return this;
        }

        /// <summary>Gets maximum phoneme length.</summary>
        public uint GetMaxPhonemeLength()
        {
            ThrowIfDisposed();
            uint value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_max_phoneme_length(_ptr, ref value));
            return value;
        }

        /// <summary>Qwen3-TTS non-streaming prompt assembly (not an audio streaming callback).</summary>
        public bool NonStreamingMode { get => GetNonStreamingMode(); set => SetNonStreamingMode(value); }

        /// <summary>Sets qwen3-tts non-streaming prompt assembly (not an audio streaming callback).</summary>
        public SpeechGenerationConfig SetNonStreamingMode(bool value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_non_streaming_mode(_ptr, value ? (byte)1 : (byte)0));
            return this;
        }

        /// <summary>Gets qwen3-tts non-streaming prompt assembly (not an audio streaming callback).</summary>
        public bool GetNonStreamingMode()
        {
            ThrowIfDisposed();
            byte value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_non_streaming_mode(_ptr, ref value));
            return value != 0;
        }

        /// <summary>Qwen3-TTS subtalker sampling.</summary>
        public bool SubtalkerDoSample { get => GetSubtalkerDoSample(); set => SetSubtalkerDoSample(value); }

        /// <summary>Sets qwen3-tts subtalker sampling.</summary>
        public SpeechGenerationConfig SetSubtalkerDoSample(bool value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_subtalker_dosample(_ptr, value ? (byte)1 : (byte)0));
            return this;
        }

        /// <summary>Gets qwen3-tts subtalker sampling.</summary>
        public bool GetSubtalkerDoSample()
        {
            ThrowIfDisposed();
            byte value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_subtalker_dosample(_ptr, ref value));
            return value != 0;
        }

        /// <summary>Qwen3-TTS subtalker top-k.</summary>
        public uint SubtalkerTopK { get => GetSubtalkerTopK(); set => SetSubtalkerTopK(value); }

        /// <summary>Sets qwen3-tts subtalker top-k.</summary>
        public SpeechGenerationConfig SetSubtalkerTopK(uint value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_subtalker_top_k(_ptr, value));
            return this;
        }

        /// <summary>Gets qwen3-tts subtalker top-k.</summary>
        public uint GetSubtalkerTopK()
        {
            ThrowIfDisposed();
            uint value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_subtalker_top_k(_ptr, ref value));
            return value;
        }

        /// <summary>Qwen3-TTS subtalker top-p.</summary>
        public float SubtalkerTopP { get => GetSubtalkerTopP(); set => SetSubtalkerTopP(value); }

        /// <summary>Sets qwen3-tts subtalker top-p.</summary>
        public SpeechGenerationConfig SetSubtalkerTopP(float value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_subtalker_top_p(_ptr, value));
            return this;
        }

        /// <summary>Gets qwen3-tts subtalker top-p.</summary>
        public float GetSubtalkerTopP()
        {
            ThrowIfDisposed();
            float value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_subtalker_top_p(_ptr, ref value));
            return value;
        }

        /// <summary>Qwen3-TTS subtalker temperature.</summary>
        public float SubtalkerTemperature { get => GetSubtalkerTemperature(); set => SetSubtalkerTemperature(value); }

        /// <summary>Sets qwen3-tts subtalker temperature.</summary>
        public SpeechGenerationConfig SetSubtalkerTemperature(float value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_subtalker_temperature(_ptr, value));
            return this;
        }

        /// <summary>Gets qwen3-tts subtalker temperature.</summary>
        public float GetSubtalkerTemperature()
        {
            ThrowIfDisposed();
            float value = 0;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_get_subtalker_temperature(_ptr, ref value));
            return value;
        }

        /// <summary>Optional fallback phonemizer model directory; null clears it.</summary>
        public string? PhonemizeFallbackModelDirectory { get => GetPhonemizeFallbackModelDirectory(); set => SetPhonemizeFallbackModelDirectory(value); }

        /// <summary>Sets optional fallback phonemizer model directory; null clears it.</summary>
        public SpeechGenerationConfig SetPhonemizeFallbackModelDirectory(string? value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptr(value!, text =>
                GenAINativeMethods.ov_genai_speech_generation_config_set_phonemize_fallback_model_dir(_ptr, text)));
            return this;
        }

        /// <summary>Gets optional fallback phonemizer model directory; null clears it. Returns null when the native field is NOT_FOUND.</summary>
        public string? GetPhonemizeFallbackModelDirectory()
        {
            ThrowIfDisposed();
            return GenAIStringHelper.GetOptionalString(_ptr, GenAINativeMethods.ov_genai_speech_generation_config_get_phonemize_fallback_model_dir);
        }

        /// <summary>Qwen3-TTS language; null clears it.</summary>
        public string? Language { get => GetLanguage(); set => SetLanguage(value); }

        /// <summary>Sets qwen3-tts language; null clears it.</summary>
        public SpeechGenerationConfig SetLanguage(string? value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptr(value!, text =>
                GenAINativeMethods.ov_genai_speech_generation_config_set_language(_ptr, text)));
            return this;
        }

        /// <summary>Gets qwen3-tts language; null clears it. Returns null when the native field is NOT_FOUND.</summary>
        public string? GetLanguage()
        {
            ThrowIfDisposed();
            return GenAIStringHelper.GetOptionalString(_ptr, GenAINativeMethods.ov_genai_speech_generation_config_get_language);
        }

        /// <summary>Qwen3-TTS speaker name; null clears it.</summary>
        public string? Speaker { get => GetSpeaker(); set => SetSpeaker(value); }

        /// <summary>Sets qwen3-tts speaker name; null clears it.</summary>
        public SpeechGenerationConfig SetSpeaker(string? value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptr(value!, text =>
                GenAINativeMethods.ov_genai_speech_generation_config_set_speaker(_ptr, text)));
            return this;
        }

        /// <summary>Gets qwen3-tts speaker name; null clears it. Returns null when the native field is NOT_FOUND.</summary>
        public string? GetSpeaker()
        {
            ThrowIfDisposed();
            return GenAIStringHelper.GetOptionalString(_ptr, GenAINativeMethods.ov_genai_speech_generation_config_get_speaker);
        }

        /// <summary>Qwen3-TTS style instruction; null clears it.</summary>
        public string? Instruction { get => GetInstruction(); set => SetInstruction(value); }

        /// <summary>Sets qwen3-tts style instruction; null clears it.</summary>
        public SpeechGenerationConfig SetInstruction(string? value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptr(value!, text =>
                GenAINativeMethods.ov_genai_speech_generation_config_set_instruct(_ptr, text)));
            return this;
        }

        /// <summary>Gets qwen3-tts style instruction; null clears it. Returns null when the native field is NOT_FOUND.</summary>
        public string? GetInstruction()
        {
            ThrowIfDisposed();
            return GenAIStringHelper.GetOptionalString(_ptr, GenAINativeMethods.ov_genai_speech_generation_config_get_instruct);
        }

        /// <summary>Qwen3 Base ICL reference transcript; null clears it.</summary>
        public string? ReferenceText { get => GetReferenceText(); set => SetReferenceText(value); }

        /// <summary>Sets qwen3 base icl reference transcript; null clears it.</summary>
        public SpeechGenerationConfig SetReferenceText(string? value)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptr(value!, text =>
                GenAINativeMethods.ov_genai_speech_generation_config_set_ref_text(_ptr, text)));
            return this;
        }

        /// <summary>Gets qwen3 base icl reference transcript; null clears it. Returns null when the native field is NOT_FOUND.</summary>
        public string? GetReferenceText()
        {
            ThrowIfDisposed();
            return GenAIStringHelper.GetOptionalString(_ptr, GenAINativeMethods.ov_genai_speech_generation_config_get_ref_text);
        }

        /// <summary>Sets F32 reference audio at 24000 Hz; no resampling is performed. The native configuration copies the tensor; null clears it.</summary>
        public SpeechGenerationConfig SetReferenceAudio(Tensor? tensor)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_ref_audio(
                _ptr, tensor == null ? IntPtr.Zero : tensor.OvPtr));
            GC.KeepAlive(tensor);
            return this;
        }

        /// <summary>Gets an owned tensor copy (F32 reference audio at 24000 Hz; no resampling is performed); null when unset. Dispose the returned tensor.</summary>
        public Tensor? GetReferenceAudio()
        {
            ThrowIfDisposed();
            IntPtr tensor = IntPtr.Zero;
            ExceptionStatus status = GenAINativeMethods.ov_genai_speech_generation_config_get_ref_audio(_ptr, ref tensor);
            if (status == ExceptionStatus.NOT_FOUND)
                return null;
            ExceptionHandler.ThrowOnError(status);
            return new Tensor(tensor);
        }

        /// <summary>Sets I64 reference codec IDs. The native configuration copies the tensor; null clears it.</summary>
        public SpeechGenerationConfig SetReferenceCodecIds(Tensor? tensor)
        {
            ThrowIfDisposed();
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_speech_generation_config_set_ref_codec_ids(
                _ptr, tensor == null ? IntPtr.Zero : tensor.OvPtr));
            GC.KeepAlive(tensor);
            return this;
        }

        /// <summary>Gets an owned tensor copy (I64 reference codec IDs); null when unset. Dispose the returned tensor.</summary>
        public Tensor? GetReferenceCodecIds()
        {
            ThrowIfDisposed();
            IntPtr tensor = IntPtr.Zero;
            ExceptionStatus status = GenAINativeMethods.ov_genai_speech_generation_config_get_ref_codec_ids(_ptr, ref tensor);
            if (status == ExceptionStatus.NOT_FOUND)
                return null;
            ExceptionHandler.ThrowOnError(status);
            return new Tensor(tensor);
        }

    }
}
