// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

#nullable enable

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenVinoSharp.Internal;
using OpenVinoSharp.native;

namespace OpenVinoSharp.GenAI
{
    /// <summary>
    /// GenAI 文本转语音管线（2026.5+）；拥有原生管线，不影响旧 runtime 的其他功能。
    /// Text-to-speech pipeline (GenAI 2026.5+). Owns the native pipeline; other features remain usable on older runtimes.
    /// </summary>
    public sealed class TextToSpeechPipeline : DisposableOvObject
    {
        /// <summary>从已导出的模型目录创建管线 / Creates a pipeline from an exported model directory.</summary>
        public TextToSpeechPipeline(string modelsPath, string device = "CPU") : this(modelsPath, device, null) { }

        /// <summary>
        /// 创建带至多三组属性的管线。GenAI 此入口仍使用可变参数；与 Core 属性数组接口不同。
        /// Creates a pipeline with up to three property pairs; this GenAI C entry point still uses variadic arguments.
        /// </summary>
        public TextToSpeechPipeline(string modelsPath, string device, IDictionary<string, string>? properties)
        {
            if (string.IsNullOrEmpty(modelsPath))
                throw new ArgumentException("Model path cannot be empty.", nameof(modelsPath));
            if (string.IsNullOrEmpty(device))
                throw new ArgumentException("Device cannot be empty.", nameof(device));
            if (properties != null && properties.Count > 3)
                throw new ArgumentException("This GenAI constructor supports up to three property pairs.", nameof(properties));

            RuntimeCompatibility.RequireGenAI(nameof(GenAINativeMethods.ov_genai_text2speech_pipeline_free));
            using (var values = new NativePropertyArray(properties!))
            {
                var items = values.Items;
                ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptrs(modelsPath, device, (path, target) =>
                {
                    UIntPtr count = StringUtils.ToNativeSize((ulong)items.Length * 2);
                    switch (items.Length)
                    {
                        case 0:
                            return GenAINativeMethods.ov_genai_text2speech_pipeline_create(path, target, count, ref _ptr);
                        case 1:
                            return GenAINativeMethods.ov_genai_text2speech_pipeline_create(path, target, count, ref _ptr, items[0].key, items[0].value);
                        case 2:
                            return GenAINativeMethods.ov_genai_text2speech_pipeline_create(path, target, count, ref _ptr, items[0].key, items[0].value, items[1].key, items[1].value);
                        default:
                            return GenAINativeMethods.ov_genai_text2speech_pipeline_create(path, target, count, ref _ptr, items[0].key, items[0].value, items[1].key, items[1].value, items[2].key, items[2].value);
                    }
                }));
            }
        }

        /// <summary>释放拥有的原生管线 / Releases the owned native pipeline.</summary>
        protected override void DisposeUnmanaged()
        {
            if (_ptr != IntPtr.Zero)
            {
                GenAINativeMethods.ov_genai_text2speech_pipeline_free(_ptr);
                _ptr = IntPtr.Zero;
            }
            base.DisposeUnmanaged();
        }

        /// <summary>
        /// 生成语音。speakerEmbedding 为借用的 F32 张量，Kokoro 必须提供；配置与张量仍由调用方拥有。
        /// Generates speech. The optional F32 speaker tensor is borrowed (required by Kokoro); inputs remain caller-owned.
        /// </summary>
        public TextToSpeechDecodedResults Generate(string text, Tensor? speakerEmbedding = null, SpeechGenerationConfig? config = null)
        {
            ThrowIfDisposed();
            if (string.IsNullOrEmpty(text))
                throw new ArgumentException("Text cannot be empty.", nameof(text));
            IntPtr speaker = speakerEmbedding == null ? IntPtr.Zero : speakerEmbedding.OvPtr;
            IntPtr configuration = config == null ? IntPtr.Zero : config.OvPtr;
            RuntimeCompatibility.RequireGenAI(nameof(GenAINativeMethods.ov_genai_text2speech_decoded_results_free));
            IntPtr result = IntPtr.Zero;
            ExceptionHandler.ThrowOnError(StringUtils.WithUtf8Ptr(text, input =>
                GenAINativeMethods.ov_genai_text2speech_pipeline_generate(_ptr, input, speaker, configuration, ref result)));
            GC.KeepAlive(speakerEmbedding);
            GC.KeepAlive(config);
            return new TextToSpeechDecodedResults(result);
        }

        /// <summary>
        /// 为多条文本各生成一段语音，共享说话人张量 / Generates one waveform per prompt using a shared speaker tensor.
        /// </summary>
        public TextToSpeechDecodedResults GenerateBatch(string[] texts, Tensor? speakerEmbedding = null, SpeechGenerationConfig? config = null)
        {
            ThrowIfDisposed();
            if (texts == null)
                throw new ArgumentNullException(nameof(texts));
            if (texts.Length == 0)
                throw new ArgumentException("At least one text is required.", nameof(texts));
            foreach (string text in texts)
                if (string.IsNullOrEmpty(text))
                    throw new ArgumentException("Texts cannot contain null or empty entries.", nameof(texts));
            IntPtr speaker = speakerEmbedding == null ? IntPtr.Zero : speakerEmbedding.OvPtr;
            IntPtr configuration = config == null ? IntPtr.Zero : config.OvPtr;
            RuntimeCompatibility.RequireGenAI(nameof(GenAINativeMethods.ov_genai_text2speech_decoded_results_free));
            IntPtr[] inputs = new IntPtr[texts.Length];
            IntPtr result = IntPtr.Zero;
            try
            {
                for (int i = 0; i < texts.Length; i++)
                    inputs[i] = StringUtils.StringToUtf8Ptr(texts[i]);
                unsafe
                {
                    fixed (IntPtr* inputArray = inputs)
                        ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_pipeline_generate_batch(
                            _ptr, (IntPtr)inputArray, StringUtils.ToNativeSize((ulong)inputs.Length), speaker, configuration, ref result));
                }
                GC.KeepAlive(speakerEmbedding);
                GC.KeepAlive(config);
                return new TextToSpeechDecodedResults(result);
            }
            finally
            {
                StringUtils.FreeUtf8PtrArray(inputs);
            }
        }

        /// <summary>获取拥有的配置副本，调用方负责释放 / Returns an owned configuration copy; dispose it after use.</summary>
        public SpeechGenerationConfig GetGenerationConfig()
        {
            ThrowIfDisposed();
            RuntimeCompatibility.RequireGenAI(nameof(GenAINativeMethods.ov_genai_speech_generation_config_free));
            IntPtr config = IntPtr.Zero;
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_pipeline_get_generation_config(_ptr, ref config));
            return new SpeechGenerationConfig(config);
        }

        /// <summary>复制默认配置到管线，输入配置仍由调用方拥有 / Copies default configuration into the pipeline; input remains caller-owned.</summary>
        public void SetGenerationConfig(SpeechGenerationConfig config)
        {
            ThrowIfDisposed();
            if (config == null)
                throw new ArgumentNullException(nameof(config));
            ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_pipeline_set_generation_config(_ptr, config.OvPtr));
            GC.KeepAlive(config);
        }

        /// <summary>返回说话人嵌入张量的预期形状 / Returns the expected speaker embedding shape.</summary>
        public long[] GetSpeakerEmbeddingShape()
        {
            ThrowIfDisposed();
            ov_shape_t shape = default;
            try
            {
                ExceptionHandler.ThrowOnError(GenAINativeMethods.ov_genai_text2speech_pipeline_get_speaker_embedding_shape(_ptr, ref shape));
                long[] dimensions = new long[checked((int)shape.rank)];
                if (dimensions.Length > 0)
                    Marshal.Copy(shape.dims, dimensions, 0, dimensions.Length);
                return dimensions;
            }
            finally
            {
                if (shape.dims != IntPtr.Zero)
                    NativeMethods.ov_shape_free(ref shape);
            }
        }
    }
}
