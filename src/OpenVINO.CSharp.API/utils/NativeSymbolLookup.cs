// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

using System;
using System.Runtime.InteropServices;

namespace OpenVinoSharp
{
    internal static class NativeSymbolLookup
    {
        internal static bool IsAvailable(IntPtr handle, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Native entry point cannot be empty. / 原生入口名称不能为空。", nameof(name));
#if HAS_NATIVELIBRARY
            return NativeLibrary.TryGetExport(handle, name, out _);
#else
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return GetProcAddress(handle, name) != IntPtr.Zero;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return DlsymMac(handle, name) != IntPtr.Zero;
            return DlsymLinux(handle, name) != IntPtr.Zero;
#endif
        }

#if !HAS_NATIVELIBRARY
        [DllImport("kernel32", EntryPoint = "GetProcAddress", ExactSpelling = true, CharSet = CharSet.Ansi)]
        private static extern IntPtr GetProcAddress(IntPtr handle, string name);

        [DllImport("libdl", EntryPoint = "dlsym", CharSet = CharSet.Ansi)]
        private static extern IntPtr DlsymLinux(IntPtr handle, string name);

        [DllImport("libSystem.dylib", EntryPoint = "dlsym", CharSet = CharSet.Ansi)]
        private static extern IntPtr DlsymMac(IntPtr handle, string name);
#endif
    }

    internal static class RuntimeCompatibility
    {
        internal static NotSupportedException MissingFunction(string library, string name, string minimumVersion)
        {
            return new NotSupportedException(
                $"The loaded {library} runtime does not export '{name}'. This operation requires OpenVINO " +
                $"{minimumVersion}+ or a runtime exporting this entry point. Other supported operations remain available. / " +
                $"当前加载的 {library} 缺少入口 '{name}'；此操作需要 {minimumVersion}+ 或提供该入口的 runtime。" +
                "其他已支持的操作仍可继续使用。");
        }

        internal static void RequireCore(string name)
        {
            if (!NativeLibraryLoader.IsFunctionAvailable(name))
                throw MissingFunction("openvino_c", name, "2026.4.0");
        }

        internal static void RequireGenAI(string name)
        {
            if (!GenAINativeLibraryLoader.IsFunctionAvailable(name))
                throw MissingFunction("openvino_genai_c", name, "2026.5.0");
        }
    }
}
