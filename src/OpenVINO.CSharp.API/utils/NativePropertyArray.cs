// Copyright (c) 2026 Guojin Yan
// Licensed under the Apache-2.0 License.

using System;
using System.Collections.Generic;
using OpenVinoSharp.native;

namespace OpenVinoSharp
{
    /// <summary>Owns UTF-8 strings for a single non-variadic native property call.</summary>
    internal sealed class NativePropertyArray : IDisposable
    {
        internal ov_property_t[] Items { get; }
        internal UIntPtr Count => StringUtils.ToNativeSize((ulong)Items.Length);

        internal NativePropertyArray(IDictionary<string, string> properties)
        {
            Items = new ov_property_t[properties == null ? 0 : properties.Count];
            if (properties == null)
                return;
            int index = 0;
            try
            {
                foreach (var property in properties)
                {
                    if (string.IsNullOrEmpty(property.Key))
                        throw new ArgumentException("Property key cannot be empty. / 属性名不能为空。", nameof(properties));
                    Items[index].key = StringUtils.StringToUtf8Ptr(property.Key);
                    Items[index].value = StringUtils.StringToUtf8Ptr(property.Value ?? string.Empty);
                    index++;
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            for (int index = 0; index < Items.Length; index++)
            {
                StringUtils.FreeUtf8Ptr(Items[index].key);
                StringUtils.FreeUtf8Ptr(Items[index].value);
                Items[index] = default;
            }
        }
    }
}
