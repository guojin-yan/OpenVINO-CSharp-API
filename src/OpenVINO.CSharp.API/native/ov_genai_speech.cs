// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

using System;
using System.Runtime.InteropServices;

namespace OpenVinoSharp.native
{
    internal static class TextToSpeechCapabilities
    {
        // Accessed only when the caller explicitly probes text-to-speech support.
        internal static readonly string[] TextToSpeechEntryPoints =
        {
            "ov_genai_speech_generation_config_create",
            "ov_genai_speech_generation_config_create_from_json",
            "ov_genai_speech_generation_config_free",
            "ov_genai_speech_generation_config_validate",
            "ov_genai_speech_generation_config_get_generation_config",
            "ov_genai_speech_generation_config_set_generation_config",
            "ov_genai_speech_generation_config_set_minlenratio",
            "ov_genai_speech_generation_config_get_minlenratio",
            "ov_genai_speech_generation_config_set_maxlenratio",
            "ov_genai_speech_generation_config_get_maxlenratio",
            "ov_genai_speech_generation_config_set_threshold",
            "ov_genai_speech_generation_config_get_threshold",
            "ov_genai_speech_generation_config_set_speed",
            "ov_genai_speech_generation_config_get_speed",
            "ov_genai_speech_generation_config_set_max_phoneme_length",
            "ov_genai_speech_generation_config_get_max_phoneme_length",
            "ov_genai_speech_generation_config_set_phonemize_fallback_model_dir",
            "ov_genai_speech_generation_config_get_phonemize_fallback_model_dir",
            "ov_genai_speech_generation_config_set_language",
            "ov_genai_speech_generation_config_get_language",
            "ov_genai_speech_generation_config_set_speaker",
            "ov_genai_speech_generation_config_get_speaker",
            "ov_genai_speech_generation_config_set_instruct",
            "ov_genai_speech_generation_config_get_instruct",
            "ov_genai_speech_generation_config_set_non_streaming_mode",
            "ov_genai_speech_generation_config_get_non_streaming_mode",
            "ov_genai_speech_generation_config_set_subtalker_dosample",
            "ov_genai_speech_generation_config_get_subtalker_dosample",
            "ov_genai_speech_generation_config_set_subtalker_top_k",
            "ov_genai_speech_generation_config_get_subtalker_top_k",
            "ov_genai_speech_generation_config_set_subtalker_top_p",
            "ov_genai_speech_generation_config_get_subtalker_top_p",
            "ov_genai_speech_generation_config_set_subtalker_temperature",
            "ov_genai_speech_generation_config_get_subtalker_temperature",
            "ov_genai_speech_generation_config_set_ref_text",
            "ov_genai_speech_generation_config_get_ref_text",
            "ov_genai_speech_generation_config_set_ref_audio",
            "ov_genai_speech_generation_config_get_ref_audio",
            "ov_genai_speech_generation_config_set_ref_codec_ids",
            "ov_genai_speech_generation_config_get_ref_codec_ids",
            "ov_genai_text2speech_pipeline_create",
            "ov_genai_text2speech_pipeline_free",
            "ov_genai_text2speech_pipeline_generate",
            "ov_genai_text2speech_pipeline_generate_batch",
            "ov_genai_text2speech_pipeline_get_generation_config",
            "ov_genai_text2speech_pipeline_set_generation_config",
            "ov_genai_text2speech_pipeline_get_speaker_embedding_shape",
            "ov_genai_text2speech_decoded_results_free",
            "ov_genai_text2speech_decoded_results_get_speeches_count",
            "ov_genai_text2speech_decoded_results_get_output_sample_rate",
            "ov_genai_text2speech_decoded_results_get_speech_at",
            "ov_genai_text2speech_decoded_results_get_perf_metrics",
            "ov_genai_text2speech_decoded_results_perf_metrics_free",
            "ov_genai_text2speech_decoded_results_get_num_generated_samples",
            "ov_genai_text2speech_decoded_results_get_speaker_embedding",
            "ov_genai_text2speech_decoded_results_get_ref_codec_ids",
        };

    }

    internal static partial class GenAINativeMethods
    {
        internal static ExceptionStatus ov_genai_speech_generation_config_create(ref IntPtr config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_create));
            return ov_genai_speech_generation_config_create_native(ref config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_create", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_create_native(ref IntPtr config);

        internal static ExceptionStatus ov_genai_speech_generation_config_create_from_json(IntPtr json_path, ref IntPtr config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_create_from_json));
            return ov_genai_speech_generation_config_create_from_json_native(json_path, ref config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_create_from_json", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_create_from_json_native(IntPtr json_path, ref IntPtr config);

        internal static void ov_genai_speech_generation_config_free(IntPtr config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_free));
            ov_genai_speech_generation_config_free_native(config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_free", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ov_genai_speech_generation_config_free_native(IntPtr config);

        internal static ExceptionStatus ov_genai_speech_generation_config_validate(IntPtr config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_validate));
            return ov_genai_speech_generation_config_validate_native(config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_validate", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_validate_native(IntPtr config);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_generation_config(IntPtr config, ref IntPtr generation_config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_generation_config));
            return ov_genai_speech_generation_config_get_generation_config_native(config, ref generation_config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_generation_config", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_generation_config_native(IntPtr config, ref IntPtr generation_config);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_generation_config(IntPtr config, IntPtr generation_config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_generation_config));
            return ov_genai_speech_generation_config_set_generation_config_native(config, generation_config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_generation_config", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_generation_config_native(IntPtr config, IntPtr generation_config);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_minlenratio(IntPtr config, float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_minlenratio));
            return ov_genai_speech_generation_config_set_minlenratio_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_minlenratio", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_minlenratio_native(IntPtr config, float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_minlenratio(IntPtr config, ref float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_minlenratio));
            return ov_genai_speech_generation_config_get_minlenratio_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_minlenratio", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_minlenratio_native(IntPtr config, ref float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_maxlenratio(IntPtr config, float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_maxlenratio));
            return ov_genai_speech_generation_config_set_maxlenratio_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_maxlenratio", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_maxlenratio_native(IntPtr config, float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_maxlenratio(IntPtr config, ref float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_maxlenratio));
            return ov_genai_speech_generation_config_get_maxlenratio_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_maxlenratio", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_maxlenratio_native(IntPtr config, ref float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_threshold(IntPtr config, float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_threshold));
            return ov_genai_speech_generation_config_set_threshold_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_threshold", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_threshold_native(IntPtr config, float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_threshold(IntPtr config, ref float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_threshold));
            return ov_genai_speech_generation_config_get_threshold_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_threshold", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_threshold_native(IntPtr config, ref float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_speed(IntPtr config, float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_speed));
            return ov_genai_speech_generation_config_set_speed_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_speed", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_speed_native(IntPtr config, float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_speed(IntPtr config, ref float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_speed));
            return ov_genai_speech_generation_config_get_speed_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_speed", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_speed_native(IntPtr config, ref float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_max_phoneme_length(IntPtr config, uint value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_max_phoneme_length));
            return ov_genai_speech_generation_config_set_max_phoneme_length_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_max_phoneme_length", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_max_phoneme_length_native(IntPtr config, uint value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_max_phoneme_length(IntPtr config, ref uint value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_max_phoneme_length));
            return ov_genai_speech_generation_config_get_max_phoneme_length_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_max_phoneme_length", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_max_phoneme_length_native(IntPtr config, ref uint value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_phonemize_fallback_model_dir(IntPtr config, IntPtr path)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_phonemize_fallback_model_dir));
            return ov_genai_speech_generation_config_set_phonemize_fallback_model_dir_native(config, path);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_phonemize_fallback_model_dir", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_phonemize_fallback_model_dir_native(IntPtr config, IntPtr path);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_phonemize_fallback_model_dir(IntPtr config, IntPtr buffer, ref UIntPtr size)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_phonemize_fallback_model_dir));
            return ov_genai_speech_generation_config_get_phonemize_fallback_model_dir_native(config, buffer, ref size);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_phonemize_fallback_model_dir", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_phonemize_fallback_model_dir_native(IntPtr config, IntPtr buffer, ref UIntPtr size);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_language(IntPtr config, IntPtr language)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_language));
            return ov_genai_speech_generation_config_set_language_native(config, language);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_language", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_language_native(IntPtr config, IntPtr language);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_language(IntPtr config, IntPtr buffer, ref UIntPtr size)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_language));
            return ov_genai_speech_generation_config_get_language_native(config, buffer, ref size);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_language", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_language_native(IntPtr config, IntPtr buffer, ref UIntPtr size);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_speaker(IntPtr config, IntPtr speaker)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_speaker));
            return ov_genai_speech_generation_config_set_speaker_native(config, speaker);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_speaker", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_speaker_native(IntPtr config, IntPtr speaker);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_speaker(IntPtr config, IntPtr buffer, ref UIntPtr size)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_speaker));
            return ov_genai_speech_generation_config_get_speaker_native(config, buffer, ref size);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_speaker", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_speaker_native(IntPtr config, IntPtr buffer, ref UIntPtr size);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_instruct(IntPtr config, IntPtr instruct)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_instruct));
            return ov_genai_speech_generation_config_set_instruct_native(config, instruct);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_instruct", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_instruct_native(IntPtr config, IntPtr instruct);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_instruct(IntPtr config, IntPtr buffer, ref UIntPtr size)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_instruct));
            return ov_genai_speech_generation_config_get_instruct_native(config, buffer, ref size);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_instruct", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_instruct_native(IntPtr config, IntPtr buffer, ref UIntPtr size);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_non_streaming_mode(IntPtr config, byte value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_non_streaming_mode));
            return ov_genai_speech_generation_config_set_non_streaming_mode_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_non_streaming_mode", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_non_streaming_mode_native(IntPtr config, byte value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_non_streaming_mode(IntPtr config, ref byte value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_non_streaming_mode));
            return ov_genai_speech_generation_config_get_non_streaming_mode_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_non_streaming_mode", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_non_streaming_mode_native(IntPtr config, ref byte value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_subtalker_dosample(IntPtr config, byte value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_subtalker_dosample));
            return ov_genai_speech_generation_config_set_subtalker_dosample_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_subtalker_dosample", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_subtalker_dosample_native(IntPtr config, byte value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_subtalker_dosample(IntPtr config, ref byte value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_subtalker_dosample));
            return ov_genai_speech_generation_config_get_subtalker_dosample_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_subtalker_dosample", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_subtalker_dosample_native(IntPtr config, ref byte value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_subtalker_top_k(IntPtr config, uint value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_subtalker_top_k));
            return ov_genai_speech_generation_config_set_subtalker_top_k_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_subtalker_top_k", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_subtalker_top_k_native(IntPtr config, uint value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_subtalker_top_k(IntPtr config, ref uint value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_subtalker_top_k));
            return ov_genai_speech_generation_config_get_subtalker_top_k_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_subtalker_top_k", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_subtalker_top_k_native(IntPtr config, ref uint value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_subtalker_top_p(IntPtr config, float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_subtalker_top_p));
            return ov_genai_speech_generation_config_set_subtalker_top_p_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_subtalker_top_p", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_subtalker_top_p_native(IntPtr config, float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_subtalker_top_p(IntPtr config, ref float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_subtalker_top_p));
            return ov_genai_speech_generation_config_get_subtalker_top_p_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_subtalker_top_p", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_subtalker_top_p_native(IntPtr config, ref float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_subtalker_temperature(IntPtr config, float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_subtalker_temperature));
            return ov_genai_speech_generation_config_set_subtalker_temperature_native(config, value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_subtalker_temperature", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_subtalker_temperature_native(IntPtr config, float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_subtalker_temperature(IntPtr config, ref float value)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_subtalker_temperature));
            return ov_genai_speech_generation_config_get_subtalker_temperature_native(config, ref value);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_subtalker_temperature", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_subtalker_temperature_native(IntPtr config, ref float value);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_ref_text(IntPtr config, IntPtr ref_text)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_ref_text));
            return ov_genai_speech_generation_config_set_ref_text_native(config, ref_text);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_ref_text", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_ref_text_native(IntPtr config, IntPtr ref_text);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_ref_text(IntPtr config, IntPtr buffer, ref UIntPtr size)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_ref_text));
            return ov_genai_speech_generation_config_get_ref_text_native(config, buffer, ref size);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_ref_text", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_ref_text_native(IntPtr config, IntPtr buffer, ref UIntPtr size);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_ref_audio(IntPtr config, IntPtr ref_audio)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_ref_audio));
            return ov_genai_speech_generation_config_set_ref_audio_native(config, ref_audio);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_ref_audio", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_ref_audio_native(IntPtr config, IntPtr ref_audio);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_ref_audio(IntPtr config, ref IntPtr ref_audio)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_ref_audio));
            return ov_genai_speech_generation_config_get_ref_audio_native(config, ref ref_audio);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_ref_audio", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_ref_audio_native(IntPtr config, ref IntPtr ref_audio);

        internal static ExceptionStatus ov_genai_speech_generation_config_set_ref_codec_ids(IntPtr config, IntPtr ref_codec_ids)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_set_ref_codec_ids));
            return ov_genai_speech_generation_config_set_ref_codec_ids_native(config, ref_codec_ids);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_set_ref_codec_ids", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_set_ref_codec_ids_native(IntPtr config, IntPtr ref_codec_ids);

        internal static ExceptionStatus ov_genai_speech_generation_config_get_ref_codec_ids(IntPtr config, ref IntPtr ref_codec_ids)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_speech_generation_config_get_ref_codec_ids));
            return ov_genai_speech_generation_config_get_ref_codec_ids_native(config, ref ref_codec_ids);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_speech_generation_config_get_ref_codec_ids", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_speech_generation_config_get_ref_codec_ids_native(IntPtr config, ref IntPtr ref_codec_ids);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_create(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_create));
            return ov_genai_text2speech_pipeline_create_native(models_path, device, property_args_size, ref pipeline);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_create", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_create_native(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_create(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline, IntPtr property0, IntPtr property1)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_create));
            return ov_genai_text2speech_pipeline_create_native(models_path, device, property_args_size, ref pipeline, property0, property1);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_create", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_create_native(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline, IntPtr property0, IntPtr property1);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_create(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline, IntPtr property0, IntPtr property1, IntPtr property2, IntPtr property3)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_create));
            return ov_genai_text2speech_pipeline_create_native(models_path, device, property_args_size, ref pipeline, property0, property1, property2, property3);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_create", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_create_native(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline, IntPtr property0, IntPtr property1, IntPtr property2, IntPtr property3);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_create(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline, IntPtr property0, IntPtr property1, IntPtr property2, IntPtr property3, IntPtr property4, IntPtr property5)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_create));
            return ov_genai_text2speech_pipeline_create_native(models_path, device, property_args_size, ref pipeline, property0, property1, property2, property3, property4, property5);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_create", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_create_native(IntPtr models_path, IntPtr device, UIntPtr property_args_size, ref IntPtr pipeline, IntPtr property0, IntPtr property1, IntPtr property2, IntPtr property3, IntPtr property4, IntPtr property5);

        internal static void ov_genai_text2speech_pipeline_free(IntPtr pipeline)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_free));
            ov_genai_text2speech_pipeline_free_native(pipeline);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_free", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ov_genai_text2speech_pipeline_free_native(IntPtr pipeline);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_generate(IntPtr pipeline, IntPtr text, IntPtr speaker_embedding, IntPtr config, ref IntPtr results)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_generate));
            return ov_genai_text2speech_pipeline_generate_native(pipeline, text, speaker_embedding, config, ref results);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_generate", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_generate_native(IntPtr pipeline, IntPtr text, IntPtr speaker_embedding, IntPtr config, ref IntPtr results);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_generate_batch(IntPtr pipeline, IntPtr texts, UIntPtr count, IntPtr speaker_embedding, IntPtr config, ref IntPtr results)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_generate_batch));
            return ov_genai_text2speech_pipeline_generate_batch_native(pipeline, texts, count, speaker_embedding, config, ref results);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_generate_batch", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_generate_batch_native(IntPtr pipeline, IntPtr texts, UIntPtr count, IntPtr speaker_embedding, IntPtr config, ref IntPtr results);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_get_generation_config(IntPtr pipeline, ref IntPtr config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_get_generation_config));
            return ov_genai_text2speech_pipeline_get_generation_config_native(pipeline, ref config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_get_generation_config", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_get_generation_config_native(IntPtr pipeline, ref IntPtr config);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_set_generation_config(IntPtr pipeline, IntPtr config)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_set_generation_config));
            return ov_genai_text2speech_pipeline_set_generation_config_native(pipeline, config);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_set_generation_config", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_set_generation_config_native(IntPtr pipeline, IntPtr config);

        internal static ExceptionStatus ov_genai_text2speech_pipeline_get_speaker_embedding_shape(IntPtr pipeline, ref ov_shape_t shape)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_pipeline_get_speaker_embedding_shape));
            return ov_genai_text2speech_pipeline_get_speaker_embedding_shape_native(pipeline, ref shape);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_pipeline_get_speaker_embedding_shape", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_pipeline_get_speaker_embedding_shape_native(IntPtr pipeline, ref ov_shape_t shape);

        internal static void ov_genai_text2speech_decoded_results_free(IntPtr results)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_free));
            ov_genai_text2speech_decoded_results_free_native(results);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_free", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ov_genai_text2speech_decoded_results_free_native(IntPtr results);

        internal static ExceptionStatus ov_genai_text2speech_decoded_results_get_speeches_count(IntPtr results, ref UIntPtr count)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_get_speeches_count));
            return ov_genai_text2speech_decoded_results_get_speeches_count_native(results, ref count);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_get_speeches_count", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_decoded_results_get_speeches_count_native(IntPtr results, ref UIntPtr count);

        internal static ExceptionStatus ov_genai_text2speech_decoded_results_get_output_sample_rate(IntPtr results, ref uint sample_rate)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_get_output_sample_rate));
            return ov_genai_text2speech_decoded_results_get_output_sample_rate_native(results, ref sample_rate);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_get_output_sample_rate", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_decoded_results_get_output_sample_rate_native(IntPtr results, ref uint sample_rate);

        internal static ExceptionStatus ov_genai_text2speech_decoded_results_get_speech_at(IntPtr results, UIntPtr index, ref IntPtr speech)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_get_speech_at));
            return ov_genai_text2speech_decoded_results_get_speech_at_native(results, index, ref speech);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_get_speech_at", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_decoded_results_get_speech_at_native(IntPtr results, UIntPtr index, ref IntPtr speech);

        internal static ExceptionStatus ov_genai_text2speech_decoded_results_get_perf_metrics(IntPtr results, ref IntPtr metrics)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_get_perf_metrics));
            return ov_genai_text2speech_decoded_results_get_perf_metrics_native(results, ref metrics);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_get_perf_metrics", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_decoded_results_get_perf_metrics_native(IntPtr results, ref IntPtr metrics);

        internal static void ov_genai_text2speech_decoded_results_perf_metrics_free(IntPtr metrics)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_perf_metrics_free));
            ov_genai_text2speech_decoded_results_perf_metrics_free_native(metrics);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_perf_metrics_free", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ov_genai_text2speech_decoded_results_perf_metrics_free_native(IntPtr metrics);

        internal static ExceptionStatus ov_genai_text2speech_decoded_results_get_num_generated_samples(IntPtr results, ref UIntPtr count)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_get_num_generated_samples));
            return ov_genai_text2speech_decoded_results_get_num_generated_samples_native(results, ref count);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_get_num_generated_samples", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_decoded_results_get_num_generated_samples_native(IntPtr results, ref UIntPtr count);

        internal static ExceptionStatus ov_genai_text2speech_decoded_results_get_speaker_embedding(IntPtr results, ref IntPtr speaker_embedding)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_get_speaker_embedding));
            return ov_genai_text2speech_decoded_results_get_speaker_embedding_native(results, ref speaker_embedding);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_get_speaker_embedding", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_decoded_results_get_speaker_embedding_native(IntPtr results, ref IntPtr speaker_embedding);

        internal static ExceptionStatus ov_genai_text2speech_decoded_results_get_ref_codec_ids(IntPtr results, ref IntPtr ref_codec_ids)
        {
            RuntimeCompatibility.RequireGenAI(nameof(ov_genai_text2speech_decoded_results_get_ref_codec_ids));
            return ov_genai_text2speech_decoded_results_get_ref_codec_ids_native(results, ref ref_codec_ids);
        }

        [DllImport(GenAILibrary, EntryPoint = "ov_genai_text2speech_decoded_results_get_ref_codec_ids", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_genai_text2speech_decoded_results_get_ref_codec_ids_native(IntPtr results, ref IntPtr ref_codec_ids);

    }
}
