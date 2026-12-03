// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

#nullable enable

using System;
using OpenVinoSharp.Internal;
using OpenVinoSharp.native;

namespace OpenVinoSharp.GenAI
{
    /// <summary>
    /// 拥有的语音生成结果。返回的 Tensor 和 PerformanceMetrics 是独立拥有对象，使用后需释放。
    /// Owned speech results. Returned tensors and metrics are independently owned and must be disposed.
    /// </summary>
    public sealed class TextToSpeechDecodedResults : DisposableOvObject
    {
        internal TextToSpeechDecodedResults(IntPtr ptr) : base(ptr) { }

        /// <summary>释放原生结果 / Releases the owned native results.</summary>
        protected override void DisposeUnmanaged()
        {
            if (_ptr != IntPtr.Zero)
            {
                GenAINativeMethods.ov_genai_text2speech_decoded_results_free(_ptr);
                _ptr = IntPtr.Zero;
            }
            base.DisposeUnmanaged();
        }

        /// <summary>生成的音频段数 / Number of generated waveforms.</summary>
        public ulong SpeechCount
        {
            get
            {
                ThrowIfDisposed();
                UIntPtr count = UIntPtr.Zero;
                ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_decoded_results_get_speeches_count(_ptr, ref count));
                return StringUtils.FromNativeSize(count);
            }
        }

        /// <summary>输出采样率，Hz / Output sample rate in Hz.</summary>
        public uint SampleRate
        {
            get
            {
                ThrowIfDisposed();
                uint rate = 0;
                ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_decoded_results_get_output_sample_rate(_ptr, ref rate));
                return rate;
            }
        }

        /// <summary>性能指标中的生成样本总数 / Total generated samples reported by performance metrics.</summary>
        public ulong GeneratedSampleCount
        {
            get
            {
                ThrowIfDisposed();
                UIntPtr count = UIntPtr.Zero;
                ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_decoded_results_get_num_generated_samples(_ptr, ref count));
                return StringUtils.FromNativeSize(count);
            }
        }

        /// <summary>返回第 index 段音频的独立 F32 张量，调用方负责释放 / Returns an owned F32 waveform tensor; dispose it after use.</summary>
        public Tensor GetSpeechAt(ulong index)
        {
            ThrowIfDisposed();
            IntPtr speech = IntPtr.Zero;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_decoded_results_get_speech_at(
                _ptr, StringUtils.ToNativeSize(index), ref speech));
            return new Tensor(speech);
        }

        /// <summary>
        /// 返回拥有的性能指标，需释放。Throughput 单位是 samples/s，文本 token 指标不适用于语音。
        /// Returns owned metrics. Throughput is samples/second; text token metrics are not populated for speech.
        /// </summary>
        public PerformanceMetrics GetPerformanceMetrics()
        {
            ThrowIfDisposed();
            RuntimeCompatibility.RequireGenAI(nameof(GenAINativeMethods.ov_genai_text2speech_decoded_results_perf_metrics_free));
            IntPtr metrics = IntPtr.Zero;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_decoded_results_get_perf_metrics(_ptr, ref metrics));
            return new PerformanceMetrics(metrics, GenAINativeMethods.ov_genai_text2speech_decoded_results_perf_metrics_free);
        }

        /// <summary>返回 Qwen3 Base 的说话人嵌入副本，未提供时为 null；调用方负责释放 / Returns an owned Qwen3 Base speaker embedding copy, or null.</summary>
        public Tensor? GetSpeakerEmbedding()
        {
            return GetOptionalTensor(GenAINativeMethods.ov_genai_text2speech_decoded_results_get_speaker_embedding);
        }

        /// <summary>返回 Qwen3 Base ICL 的参考 codec IDs 副本，未提供时为 null；调用方负责释放 / Returns owned Qwen3 Base ICL reference codec IDs, or null.</summary>
        public Tensor? GetReferenceCodecIds()
        {
            return GetOptionalTensor(GenAINativeMethods.ov_genai_text2speech_decoded_results_get_ref_codec_ids);
        }

        private delegate ExceptionStatus TensorGetter(IntPtr results, ref IntPtr tensor);

        private Tensor? GetOptionalTensor(TensorGetter getter)
        {
            ThrowIfDisposed();
            IntPtr tensor = IntPtr.Zero;
            ExceptionStatus status = getter(_ptr, ref tensor);
            if (status == ExceptionStatus.NOT_FOUND)
                return null;
            ExceptionHandler.ThrowOnError(status);
            return new Tensor(tensor);
        }
    }
}
