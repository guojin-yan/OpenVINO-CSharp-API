// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

using System;
using System.Runtime.InteropServices;

namespace OpenVinoSharp.native
{
    /// <summary>
    /// ABI-stable key/value pair. Values may point to UTF-8 strings, native handles, or callback structures.
    /// The caller retains ownership of both pointers for the duration of the native call.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ov_property_t
    {
        /// <summary>UTF-8 property key / UTF-8 属性名。</summary>
        public IntPtr key;
        /// <summary>Property value pointer / 字符串、原生句柄或回调结构指针。</summary>
        public IntPtr value;
    }

    public static partial class NativeMethods
    {
        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_compiled_model_set_properties(IntPtr compiled_model, UIntPtr num_properties, ov_property_t[] properties)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_compiled_model_set_properties));
            return ov_compiled_model_set_properties_native(compiled_model, num_properties, properties);
        }

        [DllImport("openvino_c", EntryPoint = "ov_compiled_model_set_properties", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_compiled_model_set_properties_native(IntPtr compiled_model, UIntPtr num_properties, [In] ov_property_t[] properties);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_core_set_properties(IntPtr core, IntPtr device_name, UIntPtr num_properties, ov_property_t[] properties)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_core_set_properties));
            return ov_core_set_properties_native(core, device_name, num_properties, properties);
        }

        [DllImport("openvino_c", EntryPoint = "ov_core_set_properties", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_core_set_properties_native(IntPtr core, IntPtr device_name, UIntPtr num_properties, [In] ov_property_t[] properties);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_core_compile_model_props(IntPtr core, IntPtr model, IntPtr device_name, UIntPtr num_properties, ov_property_t[] properties, ref IntPtr compiled_model)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_core_compile_model_props));
            return ov_core_compile_model_props_native(core, model, device_name, num_properties, properties, ref compiled_model);
        }

        [DllImport("openvino_c", EntryPoint = "ov_core_compile_model_props", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_core_compile_model_props_native(IntPtr core, IntPtr model, IntPtr device_name, UIntPtr num_properties, [In] ov_property_t[] properties, ref IntPtr compiled_model);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_core_compile_model_from_file_props(IntPtr core, IntPtr model_path, IntPtr device_name, UIntPtr num_properties, ov_property_t[] properties, ref IntPtr compiled_model)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_core_compile_model_from_file_props));
            return ov_core_compile_model_from_file_props_native(core, model_path, device_name, num_properties, properties, ref compiled_model);
        }

        [DllImport("openvino_c", EntryPoint = "ov_core_compile_model_from_file_props", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_core_compile_model_from_file_props_native(IntPtr core, IntPtr model_path, IntPtr device_name, UIntPtr num_properties, [In] ov_property_t[] properties, ref IntPtr compiled_model);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_core_compile_model_from_file_unicode_props(IntPtr core, string model_path, IntPtr device_name, UIntPtr num_properties, ov_property_t[] properties, ref IntPtr compiled_model)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_core_compile_model_from_file_unicode_props));
            return ov_core_compile_model_from_file_unicode_props_native(core, model_path, device_name, num_properties, properties, ref compiled_model);
        }

        [DllImport("openvino_c", EntryPoint = "ov_core_compile_model_from_file_unicode_props", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_core_compile_model_from_file_unicode_props_native(IntPtr core, [MarshalAs(UnmanagedType.LPWStr)] string model_path, IntPtr device_name, UIntPtr num_properties, [In] ov_property_t[] properties, ref IntPtr compiled_model);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_core_create_context_props(IntPtr core, IntPtr device_name, UIntPtr num_properties, ov_property_t[] properties, ref IntPtr context)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_core_create_context_props));
            return ov_core_create_context_props_native(core, device_name, num_properties, properties, ref context);
        }

        [DllImport("openvino_c", EntryPoint = "ov_core_create_context_props", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_core_create_context_props_native(IntPtr core, IntPtr device_name, UIntPtr num_properties, [In] ov_property_t[] properties, ref IntPtr context);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_core_compile_model_with_context_props(IntPtr core, IntPtr model, IntPtr context, UIntPtr num_properties, ov_property_t[] properties, ref IntPtr compiled_model)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_core_compile_model_with_context_props));
            return ov_core_compile_model_with_context_props_native(core, model, context, num_properties, properties, ref compiled_model);
        }

        [DllImport("openvino_c", EntryPoint = "ov_core_compile_model_with_context_props", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_core_compile_model_with_context_props_native(IntPtr core, IntPtr model, IntPtr context, UIntPtr num_properties, [In] ov_property_t[] properties, ref IntPtr compiled_model);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_preprocess_input_tensor_info_set_color_format_with_subnames(IntPtr info, uint color_format, UIntPtr count, IntPtr[] sub_names)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_preprocess_input_tensor_info_set_color_format_with_subnames));
            return ov_preprocess_input_tensor_info_set_color_format_with_subnames_native(info, color_format, count, sub_names);
        }

        [DllImport("openvino_c", EntryPoint = "ov_preprocess_input_tensor_info_set_color_format_with_subnames", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_preprocess_input_tensor_info_set_color_format_with_subnames_native(IntPtr info, uint color_format, UIntPtr count, [In] IntPtr[] sub_names);

        /// <summary>Non-variadic OpenVINO 2026.4+ API; checks the loaded runtime entry point on use.</summary>
        public static ExceptionStatus ov_remote_context_create_tensor_props(IntPtr context, uint type, ov_shape_t shape, UIntPtr num_properties, ov_property_t[] properties, ref IntPtr tensor)
        {
            RuntimeCompatibility.RequireCore(nameof(ov_remote_context_create_tensor_props));
            return ov_remote_context_create_tensor_props_native(context, type, shape, num_properties, properties, ref tensor);
        }

        [DllImport("openvino_c", EntryPoint = "ov_remote_context_create_tensor_props", CallingConvention = CallingConvention.Cdecl)]
        private static extern ExceptionStatus ov_remote_context_create_tensor_props_native(IntPtr context, uint type, ov_shape_t shape, UIntPtr num_properties, [In] ov_property_t[] properties, ref IntPtr tensor);

    }
}
