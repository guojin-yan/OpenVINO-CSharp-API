using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using OpenVinoSharp.GenAI;
using OpenVinoSharp.native;
using Xunit;

namespace OpenVinoSharp.Tests.IntegrationTests
{
    [Collection("OpenVINO Integration Tests")]
    public class RuntimeCompatibilityTests
    {
        internal static string ModelPath => Path.Combine(AppContext.BaseDirectory, "TestModels", "relu.xml");

        internal static Dictionary<string, string> Properties(bool fourth = true)
        {
            var properties = new Dictionary<string, string>
            {
                { "INFERENCE_NUM_THREADS", "1" },
                { "NUM_STREAMS", "1" },
                { "PERFORMANCE_HINT", "LATENCY" }
            };
            if (fourth)
                properties.Add("ENABLE_CPU_PINNING", "NO");
            return properties;
        }

        [Fact]
        public void CapabilityProbe_RejectsInvalidNamesBeforeLoading()
        {
            Assert.Throws<ArgumentException>(() => Ov.IsFunctionAvailable(null!));
            Assert.Throws<ArgumentException>(() => Ov.IsFunctionAvailable(" "));
            Assert.Throws<ArgumentException>(() => OpenVinoSharp.GenAI.GenAI.IsFunctionAvailable(""));
        }

        [Fact]
        public void NativePropertyArray_PreservesAbiAndUtf8()
        {
            Assert.Equal(2 * IntPtr.Size, Marshal.SizeOf<ov_property_t>());
            Assert.Equal(new IntPtr(IntPtr.Size), Marshal.OffsetOf<ov_property_t>(nameof(ov_property_t.value)));
            using var properties = new NativePropertyArray(new Dictionary<string, string> { { "目录", "缓存/模型" } });
            Assert.Equal("目录", StringUtils.Utf8PtrToString(properties.Items[0].key));
            Assert.Equal("缓存/模型", StringUtils.Utf8PtrToString(properties.Items[0].value));
            Assert.Throws<ArgumentException>(() => new NativePropertyArray(new Dictionary<string, string> { { "", "value" } }));
        }

        [OpenVINOFact]
        public void CapabilityProbe_UsesLoadedRuntime()
        {
            Assert.True(Ov.IsFunctionAvailable("ov_core_create"));
            Assert.False(Ov.IsFunctionAvailable("ov_nonexistent_test_entry_point"));
            string? expected = Environment.GetEnvironmentVariable("OPENVINO_TEST_EXPECTED_VERSION");
            if (!string.IsNullOrWhiteSpace(expected))
                Assert.StartsWith(expected, Ov.get_openvino_version().buildNumber);
            string? expectedArrays = Environment.GetEnvironmentVariable("OPENVINO_TEST_EXPECT_PROPERTY_ARRAYS");
            if (expectedArrays != null)
                Assert.Equal(bool.Parse(expectedArrays), Ov.IsFunctionAvailable("ov_core_compile_model_props"));
        }

        [Fact]
        public void ConfiguredRuntimeMatrix_MustLoadRequestedLibraries()
        {
            string? expected = Environment.GetEnvironmentVariable("OPENVINO_TEST_EXPECTED_VERSION");
            if (string.IsNullOrWhiteSpace(expected))
                return;

            // A configured CI matrix must fail if native tests would otherwise all be skipped.
            TestRuntimeConfiguration.Initialize();
            Assert.StartsWith(expected, Ov.get_openvino_version().buildNumber);
            Assert.True(Ov.IsFunctionAvailable("ov_core_create"));
            string? expectedArrays = Environment.GetEnvironmentVariable("OPENVINO_TEST_EXPECT_PROPERTY_ARRAYS");
            if (expectedArrays != null)
                Assert.Equal(bool.Parse(expectedArrays), Ov.IsFunctionAvailable("ov_core_compile_model_props"));
            string? expectedSpeech = Environment.GetEnvironmentVariable("OPENVINO_TEST_EXPECT_TTS");
            if (expectedSpeech != null)
            {
                Assert.True(OpenVinoSharp.GenAI.GenAI.TryInitialize(out string error), error);
                Assert.Equal(bool.Parse(expectedSpeech), OpenVinoSharp.GenAI.GenAI.IsTextToSpeechAvailable);
                using var config = new GenerationConfig();
                config.SetMaxNewTokens(8);
                Assert.Equal(8UL, config.GetMaxNewTokens());
            }
        }

        [OpenVINOFact]
        public void ThreeProperties_CompileAndInferOnNewAndOldRuntimes()
        {
            using var core = new Core();
            using var model = core.ReadModel(ModelPath);
            using var compiled = core.CompileModel(model, "CPU", Properties(false));
            using var request = compiled.CreateInferRequest();
            using var input = request.GetInputTensor();
            input.SetData(new float[] { -2, 3, -1, 4 });
            request.Infer();
            using var output = request.GetOutputTensor();
            Assert.Equal(new float[] { 0, 3, 0, 4 }, output.GetFloatData());
        }

        [OpenVINOFact]
        public void FourProperties_CompileFromModelAndFileOrReportMissingFeature()
        {
            using var core = new Core();
            using var model = core.ReadModel(ModelPath);
            if (Ov.IsFunctionAvailable("ov_core_compile_model_props"))
            {
                using var compiled = core.CompileModel(model, "CPU", Properties());
                using var fromFile = core.CompileModel(ModelPath, "CPU", Properties());
                Assert.True(compiled.IsValid);
                Assert.True(fromFile.IsValid);
            }
            else
            {
                var error = Assert.Throws<NotSupportedException>(() => core.CompileModel(model, "CPU", Properties()));
                Assert.Contains("ov_core_compile_model_props", error.Message);
                Assert.Throws<NotSupportedException>(() => core.CompileModel(ModelPath, "CPU", Properties()));
                // A rejected new operation must not disable existing operations.
                using var compiled = core.CompileModel(model, "CPU", Properties(false));
                Assert.True(compiled.IsValid);
            }
        }

        [OpenVINOFact]
        public void SetCoreProperties_UsesArraysOrLegacyFallback()
        {
            using var core = new Core();
            core.SetProperty("CPU", Properties(false));
            Assert.Equal("1", core.GetProperty("CPU", "INFERENCE_NUM_THREADS"));
            if (Ov.IsFunctionAvailable("ov_core_set_properties"))
                core.SetProperty("CPU", Properties());
            else
                Assert.Throws<NotSupportedException>(() => core.SetProperty("CPU", Properties()));
        }

        [OpenVINOGenAIFact]
        public void TextToSpeech_IsOptionalAndDoesNotDisableExistingGenAI()
        {
            Assert.True(OpenVinoSharp.GenAI.GenAI.IsFunctionAvailable("ov_genai_generation_config_create"));
            Assert.False(OpenVinoSharp.GenAI.GenAI.IsFunctionAvailable("ov_genai_nonexistent_test_entry_point"));
            string? expected = Environment.GetEnvironmentVariable("OPENVINO_TEST_EXPECT_TTS");
            if (expected != null)
                Assert.Equal(bool.Parse(expected), OpenVinoSharp.GenAI.GenAI.IsTextToSpeechAvailable);
            if (!OpenVinoSharp.GenAI.GenAI.IsFunctionAvailable("ov_genai_speech_generation_config_create"))
            {
                var error = Assert.Throws<NotSupportedException>(() => new SpeechGenerationConfig());
                Assert.Contains("2026.5.0", error.Message);
                Assert.Contains("ov_genai_speech_generation_config", error.Message);
            }
            using var config = new GenerationConfig();
            config.SetMaxNewTokens(12);
            Assert.Equal(12UL, config.GetMaxNewTokens());
        }
    }
}
