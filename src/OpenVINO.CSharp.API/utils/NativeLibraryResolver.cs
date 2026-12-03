// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

using System;
#if HAS_NATIVELIBRARY
using System.Reflection;
using System.Runtime.InteropServices;
#endif

namespace OpenVinoSharp
{
    /// <summary>Keeps P/Invoke calls and capability probes on the same loaded runtime.</summary>
    internal static class NativeLibraryResolver
    {
#if HAS_NATIVELIBRARY
        private static readonly object Sync = new object();
        private static bool _registered;
#endif

        internal static void EnsureRegistered()
        {
#if HAS_NATIVELIBRARY
            lock (Sync)
            {
                if (_registered)
                    return;
                try
                {
                    NativeLibrary.SetDllImportResolver(typeof(NativeLibraryResolver).Assembly, Resolve);
                }
                catch (InvalidOperationException)
                {
                    // Respect a resolver already installed by the application.
                }
                _registered = true;
            }
#endif
        }

#if HAS_NATIVELIBRARY
        private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (libraryName == "openvino_c")
                return NativeLibraryLoader.Load();
            if (libraryName == "openvino_genai_c")
                return GenAINativeLibraryLoader.Load();
            return IntPtr.Zero;
        }
#endif
    }
}
