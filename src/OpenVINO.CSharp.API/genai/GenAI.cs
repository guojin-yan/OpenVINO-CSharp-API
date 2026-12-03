// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

using System;

namespace OpenVinoSharp.GenAI
{
    /// <summary>
    /// OpenVINO GenAI 全局入口 / Global entry point for OpenVINO GenAI.
    /// <para>
    /// GenAI 是可选扩展；基础 OpenVINO API 不会自动加载 <c>openvino_genai_c</c>。
    /// GenAI is optional; core OpenVINO APIs do not automatically load <c>openvino_genai_c</c>.
    /// </para>
    /// </summary>
    public static class GenAI
    {
        /// <summary>
        /// 初始化 GenAI 原生运行时 / Initializes the GenAI native runtime.
        /// <para>
        /// 仅在使用 <c>OpenVinoSharp.GenAI</c> 功能时调用；如果只使用基础推理接口，只需安装基础 runtime 包。
        /// Call this only when using <c>OpenVinoSharp.GenAI</c>; core inference APIs only require the core runtime package.
        /// </para>
        /// </summary>
        /// <param name="libraryPath">
        /// 可选的 <c>openvino_genai_c</c> 完整路径；为空时自动搜索。
        /// Optional full path to <c>openvino_genai_c</c>; auto-searches when null.
        /// </param>
        public static void Initialize(string libraryPath = null)
        {
            GenAINativeLibraryLoader.Load(libraryPath);
        }

        /// <summary>
        /// 尝试初始化 GenAI 原生运行时 / Tries to initialize the GenAI native runtime.
        /// </summary>
        /// <param name="errorMessage">失败原因 / Failure reason.</param>
        /// <returns>如果 GenAI 可用则为 true / True when GenAI is available.</returns>
        public static bool TryInitialize(out string errorMessage)
        {
            return GenAINativeLibraryLoader.TryEnsureLoaded(out errorMessage);
        }

        /// <summary>
        /// 按需检查 GenAI 原生入口；缺少入口返回 false，runtime 加载错误仍抛出。
        /// Checks a GenAI entry point on demand; missing symbols return false and library load errors propagate.
        /// </summary>
        /// <param name="functionName">C API 入口名称 / C API entry point name.</param>
        public static bool IsFunctionAvailable(string functionName)
        {
            if (string.IsNullOrWhiteSpace(functionName))
                throw new ArgumentException("Entry point cannot be empty.", nameof(functionName));
            return GenAINativeLibraryLoader.IsFunctionAvailable(functionName);
        }

        /// <summary>
        /// 当前 GenAI runtime 是否导出全部文本转语音入口（2026.5+）。读取时才加载 GenAI。
        /// Whether all text-to-speech entry points are exported (2026.5+). Loads GenAI only when read.
        /// </summary>
        public static bool IsTextToSpeechAvailable
        {
            get
            {
                foreach (string name in native.TextToSpeechCapabilities.TextToSpeechEntryPoints)
                    if (!IsFunctionAvailable(name))
                        return false;
                return true;
            }
        }

        /// <summary>
        /// 检查当前进程是否可以加载 GenAI runtime / Checks whether GenAI runtime can be loaded in this process.
        /// </summary>
        public static bool IsAvailable
        {
            get
            {
                string _;
                return TryInitialize(out _);
            }
        }
    }
}
