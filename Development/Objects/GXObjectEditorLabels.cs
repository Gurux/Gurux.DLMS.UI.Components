// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------

using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using Gurux.DLMS.Objects;

namespace Gurux.DLMS.UI.Components.Objects;

/// <summary>Reuses translated protocol field names for structured COSEM editors.</summary>
internal static class GXObjectEditorLabels
{
    private static readonly ResourceManager ProtocolResources = new("Gurux.DLMS.Properties.Resources", typeof(GXDLMSObject).Assembly);

    /// <summary>Resolves an existing UI or protocol resource, falling back to a readable field name.</summary>
    internal static string Text(string name)
    {
        name = name switch { "ClassId" => "ClassID", "MacAddress" => "MACAddress", _ => name };
        foreach (var key in new[] { name, name + "Label", "Cosem" + name, "CosemPlc" + name })
        {
            var value = Properties.Resources.ResourceManager.GetString(key, CultureInfo.CurrentUICulture)
                ?? ProtocolResources.GetString(key, CultureInfo.CurrentUICulture);
            if (!string.IsNullOrWhiteSpace(value)) return value;
        }
        return Regex.Replace(name, "([a-z0-9])([A-Z])", "$1 $2");
    }

    /// <summary>Resolves field names in their protocol column order.</summary>
    internal static string[] Columns(params string[] names) => names.Select(Text).ToArray();
}
