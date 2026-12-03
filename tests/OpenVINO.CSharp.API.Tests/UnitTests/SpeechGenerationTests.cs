using System;
using System.IO;
using OpenVinoSharp.GenAI;
using Xunit;

namespace OpenVinoSharp.Tests.UnitTests
{
    public class SpeechGenerationTests
    {
        [Fact]
        public void Constructors_ValidateArgumentsBeforeNativeLoading()
        {
            Assert.Throws<ArgumentException>(() => new SpeechGenerationConfig(""));
            Assert.Throws<ArgumentException>(() => new TextToSpeechPipeline(""));
            Assert.Throws<ArgumentException>(() => new TextToSpeechPipeline("model", ""));
        }

        [OpenVINOTextToSpeechFact]
        public void SpeechConfig_ScalarFieldsRoundTrip()
        {
            using var config = new SpeechGenerationConfig();
            config.SetMinLengthRatio(0.1f).SetMaxLengthRatio(12).SetThreshold(0.6f)
                .SetSpeed(1.1f).SetMaxPhonemeLength(300).SetSubtalkerTopK(30)
                .SetSubtalkerTopP(0.8f).SetSubtalkerTemperature(0.7f);
            Assert.Equal(0.1f, config.MinLengthRatio);
            Assert.Equal(12f, config.MaxLengthRatio);
            Assert.Equal(0.6f, config.Threshold);
            Assert.Equal(1.1f, config.Speed);
            Assert.Equal(300U, config.MaxPhonemeLength);
            Assert.Equal(30U, config.SubtalkerTopK);
            Assert.Equal(0.8f, config.SubtalkerTopP);
            Assert.Equal(0.7f, config.SubtalkerTemperature);
            config.NonStreamingMode = true;
            config.SubtalkerDoSample = true;
            Assert.True(config.NonStreamingMode);
            Assert.True(config.SubtalkerDoSample);
            config.NonStreamingMode = false;
            config.SubtalkerDoSample = false;
            Assert.False(config.NonStreamingMode);
            Assert.False(config.SubtalkerDoSample);
            config.Validate();
        }

        [OpenVINOTextToSpeechFact]
        public void SpeechConfig_Utf8StringsCanBeSetAndCleared()
        {
            using var config = new SpeechGenerationConfig();
            Assert.Null(config.PhonemizeFallbackModelDirectory);
            config.SetPhonemizeFallbackModelDirectory("模型/音素")
                .SetLanguage("Chinese").SetSpeaker("说话人")
                .SetInstruction("请用温和的语气朗读。").SetReferenceText("这是一段参考音频。");
            Assert.Contains("音素", config.PhonemizeFallbackModelDirectory!);
            Assert.Equal("Chinese", config.Language);
            Assert.Equal("说话人", config.Speaker);
            Assert.Equal("请用温和的语气朗读。", config.Instruction);
            Assert.Equal("这是一段参考音频。", config.ReferenceText);
            config.PhonemizeFallbackModelDirectory = null;
            config.Language = null;
            config.Speaker = null;
            config.Instruction = null;
            config.ReferenceText = null;
            Assert.Null(config.PhonemizeFallbackModelDirectory);
            Assert.Equal(string.Empty, config.Language);
            Assert.Equal(string.Empty, config.Speaker);
            Assert.Equal(string.Empty, config.Instruction);
            Assert.Equal(string.Empty, config.ReferenceText);
        }

        [OpenVINOTextToSpeechFact]
        public void SpeechConfig_BaseConfigIsCopiedAndPreservesSpeechFields()
        {
            using var config = new SpeechGenerationConfig { Speed = 1.2f, Speaker = "voice" };
            using var generation = new GenerationConfig().SetMaxNewTokens(32);
            config.SetGenerationConfig(generation);
            generation.SetMaxNewTokens(64);
            using var copy = config.GetGenerationConfig();
            Assert.Equal(32UL, copy.GetMaxNewTokens());
            copy.SetMaxNewTokens(16);
            using var secondCopy = config.GetGenerationConfig();
            Assert.Equal(32UL, secondCopy.GetMaxNewTokens());
            Assert.Equal(1.2f, config.Speed);
            Assert.Equal("voice", config.Speaker);
        }

        [OpenVINOTextToSpeechFact]
        public void SpeechConfig_TensorsAreCopiedAndOwnedIndependently()
        {
            var config = new SpeechGenerationConfig();
            using var shape = new Shape(new long[] { 1, 4 });
            using (var audio = new Tensor(shape, new float[] { 0.1f, 0.2f, 0.3f, 0.4f }))
            using (var codes = new Tensor(shape, ElementType.I64))
            {
                codes.SetData(new long[] { 1, 2, 3, 4 });
                config.SetReferenceAudio(audio).SetReferenceCodecIds(codes);
                audio.SetData(new float[] { 0, 0, 0, 0 });
                codes.SetData(new long[] { 0, 0, 0, 0 });
            }
            using var audioCopy = config.GetReferenceAudio();
            using var codeCopy = config.GetReferenceCodecIds();
            Assert.NotNull(audioCopy);
            Assert.NotNull(codeCopy);
            config.SetReferenceAudio(null).SetReferenceCodecIds(null);
            Assert.Null(config.GetReferenceAudio());
            Assert.Null(config.GetReferenceCodecIds());
            config.Dispose();
            Assert.Equal(new float[] { 0.1f, 0.2f, 0.3f, 0.4f }, audioCopy!.GetFloatData());
            Assert.Equal(new long[] { 1, 2, 3, 4 }, codeCopy!.GetLongData());
            Assert.Throws<ObjectDisposedException>(() => config.GetSpeed());
        }

        [OpenVINOTextToSpeechFact]
        public void SpeechConfig_RejectsWrongTensorTypesAndDisposedInputs()
        {
            using var config = new SpeechGenerationConfig();
            using var shape = new Shape(new long[] { 4 });
            using var tensor = new Tensor(shape, ElementType.I32);
            Assert.Throws<OVException>(() => config.SetReferenceAudio(tensor));
            Assert.Throws<OVException>(() => config.SetReferenceCodecIds(tensor));
            tensor.Dispose();
            Assert.Throws<ObjectDisposedException>(() => config.SetReferenceAudio(tensor));
        }

        [OpenVINOTextToSpeechFact]
        public void SpeechConfig_LoadsJsonFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "speech-config-" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                File.WriteAllText(path, "{\"speed\":1.25}");
                using var config = new SpeechGenerationConfig(path);
                Assert.Equal(1.25f, config.Speed);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [OpenVINOTextToSpeechFact("OPENVINO_GENAI_TTS_MODEL_DIR")]
        public void Pipeline_GeneratesSingleAndBatchAudioWithOwnedResults()
        {
            using var pipeline = new TextToSpeechPipeline(Environment.GetEnvironmentVariable("OPENVINO_GENAI_TTS_MODEL_DIR")!);
            using var config = pipeline.GetGenerationConfig();
            pipeline.SetGenerationConfig(config);
            Assert.NotNull(pipeline.GetSpeakerEmbeddingShape());
            using var result = pipeline.Generate("Hello from OpenVINO.", config: config);
            Assert.Equal(1UL, result.SpeechCount);
            Assert.True(result.SampleRate > 0);
            using var audio = result.GetSpeechAt(0);
            using var metrics = result.GetPerformanceMetrics();
            result.Dispose();
            Assert.NotEmpty(audio.GetFloatData());
            Assert.True(metrics.LoadTime >= 0);
            using var batch = pipeline.GenerateBatch(new[] { "Hello.", "Welcome." }, config: config);
            Assert.Equal(2UL, batch.SpeechCount);
            using var second = batch.GetSpeechAt(1);
            Assert.NotEmpty(second.GetFloatData());
        }
    }
}
