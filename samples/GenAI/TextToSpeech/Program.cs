// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

using GenAI.Common;
using OpenVinoSharp;
using OpenVinoSharp.GenAI;
using System.Text;

return GenAISample.Run(() =>
{
    SampleOptions options = SampleOptions.Parse(args);
    if (options.Has("help"))
    {
        Console.WriteLine("Text to speech / 文本转语音 (GenAI 2026.5+)");
        Console.WriteLine("dotnet run --project samples/GenAI/TextToSpeech -- --model <MODEL_DIR> --prompt <TEXT> [--prompt <TEXT>] [--output speech.wav] [--device CPU]");
        Console.WriteLine("Options: --speaker-embedding <F32_FILE> --language <LANGUAGE> --speaker <NAME> --instruction <TEXT> --speed <FLOAT>");
        Console.WriteLine("Kokoro requires a model-specific F32 speaker embedding; SpeechT5/Qwen3-TTS may use a default voice.");
        return 0;
    }
    if (!GenAISample.EnsureGenAIAvailable())
        return 2;
    if (!OpenVinoSharp.GenAI.GenAI.IsTextToSpeechAvailable)
        throw new NotSupportedException("Text-to-speech requires the GenAI 2026.5+ C API. Upgrade the runtime package.");

    string model = GenAISample.RequireModelDirectory(options.Require("model", "OPENVINO_GENAI_TTS_MODEL_DIR"));
    string device = options.Get("device", "CPU", "OPENVINO_GENAI_DEVICE")!;
    string output = Path.GetFullPath(options.Get("output", "speech.wav")!);
    string[] prompts = options.GetAll("prompt").ToArray();
    if (prompts.Length == 0)
        prompts = new[] { "Hello from OpenVINO and C sharp." };

    using TextToSpeechPipeline pipeline = new(model, device);
    using SpeechGenerationConfig config = pipeline.GetGenerationConfig();
    if (options.Has("language")) config.Language = options.Get("language");
    if (options.Has("speaker")) config.Speaker = options.Get("speaker");
    if (options.Has("instruction")) config.Instruction = options.Get("instruction");
    if (options.Has("speed")) config.Speed = options.GetFloat("speed", 1);

    using Tensor? embedding = LoadSpeakerEmbedding(pipeline, options.Get("speaker-embedding"));
    using TextToSpeechDecodedResults results = prompts.Length == 1
        ? pipeline.Generate(prompts[0], embedding, config)
        : pipeline.GenerateBatch(prompts, embedding, config);
    Directory.CreateDirectory(Path.GetDirectoryName(output)!);
    for (ulong index = 0; index < results.SpeechCount; index++)
    {
        using Tensor speech = results.GetSpeechAt(index);
        string path = results.SpeechCount == 1 ? output : Path.Combine(
            Path.GetDirectoryName(output)!, $"{Path.GetFileNameWithoutExtension(output)}-{index + 1}.wav");
        float[] samples = speech.GetFloatData();
        WritePcm16Wave(path, samples, results.SampleRate);
        Console.WriteLine($"{path} ({results.SampleRate} Hz, {samples.Length} samples)");
    }
    using PerformanceMetrics metrics = results.GetPerformanceMetrics();
    Console.WriteLine($"Generated samples: {results.GeneratedSampleCount}; load: {metrics.LoadTime:F2} ms; throughput: {metrics.Throughput.Mean:F2} samples/s");
    return 0;
});

static Tensor? LoadSpeakerEmbedding(TextToSpeechPipeline pipeline, string? path)
{
    if (string.IsNullOrWhiteSpace(path))
        return null;
    long[] dimensions = pipeline.GetSpeakerEmbeddingShape();
    long count = dimensions.Aggregate(1L, (product, dimension) => checked(product * dimension));
    byte[] bytes = File.ReadAllBytes(path);
    if (bytes.LongLength != checked(count * sizeof(float)))
        throw new ArgumentException($"Speaker embedding needs shape [{string.Join(", ", dimensions)}], float32, little-endian.");
    float[] values = new float[checked((int)count)];
    using (BinaryReader reader = new(new MemoryStream(bytes)))
        for (int i = 0; i < values.Length; i++) values[i] = reader.ReadSingle();
    using Shape shape = new(dimensions);
    return new Tensor(shape, values);
}

static void WritePcm16Wave(string path, float[] samples, uint sampleRate)
{
    if (sampleRate == 0)
        throw new InvalidOperationException("The runtime returned an invalid output sample rate.");
    int dataSize = checked(samples.Length * sizeof(short));
    using BinaryWriter writer = new(File.Create(path));
    writer.Write(Encoding.ASCII.GetBytes("RIFF"));
    writer.Write(checked(36 + dataSize));
    writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
    writer.Write(16);
    writer.Write((short)1); // PCM
    writer.Write((short)1); // Mono
    writer.Write(sampleRate);
    writer.Write(checked(sampleRate * 2));
    writer.Write((short)2);
    writer.Write((short)16);
    writer.Write(Encoding.ASCII.GetBytes("data"));
    writer.Write(dataSize);
    foreach (float sample in samples)
        writer.Write((short)Math.Round(Math.Clamp(float.IsFinite(sample) ? sample : 0, -1f, 1f) * short.MaxValue));
}
