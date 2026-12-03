using System;
using System.IO;
using System.Runtime.InteropServices;

namespace OpenVinoSharp.Tests
{
    // Run each runtime in a separate testhost. Never swap native versions in one process.
    internal static class TestRuntimeConfiguration
    {
        private static readonly object Sync = new object();
        private static bool _initialized;

#if NET6_0_OR_GREATER
        [System.Runtime.CompilerServices.ModuleInitializer]
#endif
        internal static void Initialize()
        {
            lock (Sync)
            {
                if (_initialized)
                    return;
                string? directory = Environment.GetEnvironmentVariable("OPENVINO_TEST_NATIVE_DIR");
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    string core = Path.Combine(directory, NativeLibraryLoader.GetLibraryName());
                    if (!File.Exists(core))
                        throw new FileNotFoundException("OPENVINO_TEST_NATIVE_DIR must contain the Core C library.", core);
                    string genai = Path.Combine(directory, GenAINativeLibraryLoader.GetLibraryName());
                    // GenAI configures Windows dependency directories before Core is loaded.
                    if (File.Exists(genai))
                        OpenVinoSharp.GenAI.GenAI.Initialize(genai);
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        Environment.SetEnvironmentVariable("PATH", directory + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH"));
                    Ov.Initialize(core);
                }
                _initialized = true;
            }
        }
    }
}
