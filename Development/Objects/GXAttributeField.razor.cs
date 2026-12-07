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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects;
using Gurux.UI.Components;
using Gurux.UI.Components.Table;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;

namespace Gurux.DLMS.UI.Components.Objects;

/// <summary>Displays and edits a COSEM attribute or a nested value within it.</summary>
public partial class GXAttributeField : IDisposable
{
    /// <summary>Optional typed table supplied by the owning object view; this avoids wire conversion for display.</summary>
    [Parameter] public RenderFragment<GXAttributeField>? TableContent { get; set; }
    /// <summary>Whether the current access policy permits table commands.</summary>
    public bool CanEdit => CanEditNow;
    /// <summary>Gets or sets the shared edit state used to read and stage attribute values.</summary>
    [Parameter, EditorRequired] public GXDLMSObjectEditState Edit { get; set; } = default!;
    /// <summary>Gets or sets the one-based COSEM attribute index.</summary>
    [Parameter]
    public int Index
    {
        get; set;
    }
    /// <summary>Gets or sets a zero-based structure element index when no path is specified.</summary>
    [Parameter]
    public int? Part
    {
        get; set;
    }
    /// <summary>Gets or sets the dot-separated, zero-based element path within the attribute.</summary>
    [Parameter]
    public string? Path
    {
        get; set;
    }
    /// <summary>Gets or sets the label displayed beside the field.</summary>
    [Parameter] public string Label { get; set; } = string.Empty;
    /// <summary>Gets or sets whether editing is enabled, subject to object access rights.</summary>
    [Parameter]
    public bool Enabled
    {
        get; set;
    }
    /// <summary>Gets or sets the enum type used to display and edit numeric or bit-string values.</summary>
    [Parameter]
    public Type? EnumType
    {
        get; set;
    }
    /// <summary>Gets or sets whether the named-value bit editor displays its format selector.</summary>
    [Parameter] public bool ShowFormatSelector { get; set; } = true;

    /// <summary>Gets or sets the value representations shown by the named-value bit editor.</summary>
    [Parameter]
    public Gurux.UI.Components.Enums.GXBitEditorFormats DisplayFormats { get; set; } = Gurux.UI.Components.Enums.GXBitEditorFormats.All;
    /// <summary>Gets or sets the requested number of input rows.</summary>
    [Parameter] public int Rows { get; set; } = 1;
    /// <summary>Gets or sets the column headings for collection values.</summary>
    [Parameter]
    public string[]? Columns
    {
        get; set;
    }
    /// <summary>Gets or sets the zero-based structure element indices displayed as columns.</summary>
    [Parameter]
    public int[]? ColumnIndices
    {
        get; set;
    }
    /// <summary>Gets or sets the dot-separated element paths displayed as collection columns.</summary>
    [Parameter]
    public string[]? ColumnPaths
    {
        get; set;
    }
    /// <summary>Gets or sets the invariant-culture format strings used for collection columns.</summary>
    [Parameter]
    public string[]? ColumnFormats
    {
        get; set;
    }
    /// <summary>Optionally formats a visible column's raw value; returning null uses the default cell formatting.</summary>
    [Parameter] public Func<int, object?, string?>? CellFormatter { get; set; }
    /// <summary>Gets or sets labels for fields in the structured value editor.</summary>
    [Parameter]
    public string[]? EditorLabels
    {
        get; set;
    }
    /// <summary>Gets or sets input kinds for structured editor fields and collection columns.</summary>
    [Parameter]
    public string[]? EditorKinds
    {
        get; set;
    }
    /// <summary>Gets or sets labels keyed by nested editor element path.</summary>
    [Parameter]
    public IReadOnlyDictionary<string, string>? EditorPathLabels
    {
        get; set;
    }
    /// <summary>Gets or sets input kinds keyed by nested editor element path.</summary>
    [Parameter]
    public IReadOnlyDictionary<string, string>? EditorPathKinds
    {
        get; set;
    }
    /// <summary>Gets or sets factories for creating nested values at the specified editor paths.</summary>
    [Parameter]
    public IReadOnlyDictionary<string, Func<object>>? EditorPathFactories
    {
        get; set;
    }
    /// <summary>Gets or sets paths at which the structured editor offers value type selection.</summary>
    [Parameter]
    public string[]? EditorTypePaths
    {
        get; set;
    }
    /// <summary>Gets or sets defaults for CHOICE alternatives with a defined structure.</summary>
    [Parameter] public IReadOnlyDictionary<Gurux.DLMS.Enums.DataType, Func<object>>? EditorTypeFactories { get; set; }
    /// <summary>Gets or sets the permitted CHOICE data types at each editor path.</summary>
    [Parameter] public IReadOnlyDictionary<string, Gurux.DLMS.Enums.DataType[]>? EditorTypeChoices { get; set; }
    /// <summary>Gets or sets whether the entire attribute is a CHOICE whose root type can change.</summary>
    [Parameter] public bool AllowTypeChange { get; set; }
    /// <summary>Gets or sets the factory used to create a collection row before editing it.</summary>
    [Parameter]
    public Func<object>? CreateRow
    {
        get; set;
    }
    /// <summary>Gets or sets the input kind used to display, parse, and edit the value.</summary>
    [Parameter]
    public string? InputKind
    {
        get; set;
    }
    /// <summary>Gets or sets the invariant-culture format string for the displayed value.</summary>
    [Parameter]
    public string? Format
    {
        get; set;
    }
    /// <summary>Gets or sets the cascading access rules for the target object.</summary>
    [CascadingParameter]
    public GXObjectEditorAccess? Access
    {
        get; set;
    }
    /// <summary>Gets whether the current target and access rights permit editing.</summary>
    private bool CanEditNow => Enabled && !_disposed && (Access is null ? GXDLMSObjectAccess.CanEdit(Edit.Target, Index) : ReferenceEquals(Access.Target, Edit.Target) && Access.CanEdit(Index));
    /// <summary>Gets or sets the uncommitted text being edited.</summary>
    public string Draft { get; set; } = string.Empty;
    /// <summary>Gets the current validation or editing error, or null when no error is present.</summary>
    public string? Error
    {
        get; private set;
    }
    /// <summary>Gets whether an editing session is open.</summary>
    public bool Editing
    {
        get; private set;
    }
    /// <summary>Retains the edit state for which the current dialog was opened. Retains the previously rendered edit state to detect target changes.</summary>
    private GXDLMSObjectEditState? _openedEdit, _lastEdit;
    /// <summary>Retains the previously rendered attribute index.</summary>
    private int _lastIndex;
    /// <summary>Retains the previously rendered nested attribute path.</summary>
    private string? _lastPath;
    /// <summary>Gets the nested structure indices selected by the path or part parameter.</summary>
    private int[] Indices => Path is not null ? Path.Split('.').Select(int.Parse).ToArray() : Part.HasValue ? [Part.Value] : [];
    /// <summary>Gets the dot-separated path of the selected nested value.</summary>
    private string CurrentPath => string.Join('.', Indices);
    /// <summary>Gets the selected nested value from the pending or confirmed attribute.</summary>
    private object? ReadAttribute() => GXWireValue.Read(Edit, Index, useConfirmedWire: TableContent is null);
    private object? CurrentValue => At(ReadAttribute(), Indices);
    /// <summary>Gets manufacturer choices for the complete attribute, excluding nested elements.</summary>
    private Gurux.DLMS.ManufacturerSettings.GXObisValueItemCollection? ValueItems =>
        Indices.Length == 0 ? Edit.Target.Attributes.Find(Index)?.Values : null;
    /// <summary>Gets the current value for the read-only bit view, tolerating unavailable wire values.</summary>
    private object? BitValue
    {
        get
        {
            try { return CurrentValue; }
            catch (Exception ex) when (ex is not OutOfMemoryException) { return null; }
        }
    }
    /// <summary>Holds the isolated wire value edited by the dialog.</summary>
    private object? _wireDraft;
    /// <summary>References the nested editor used to validate the wire draft.</summary>
    private GXWireValueEditor? _wireEditor;
    /// <summary>Prevents callbacks from updating a component after disposal.</summary>
    private bool _disposed;
    /// <summary>Stores the collection row selected for the dialog operation.</summary>
    private int? _row;
    /// <summary>Tracks whether the dialog is confirming removal of a collection row.</summary>
    private bool _remove;
    /// <summary>Retains the original value fingerprint for stale-edit detection.</summary>
    private string? _openedFingerprint;
    /// <summary>Combines the CLR type and formatted value to detect changes during editing.</summary>
    /// <param name="value">The input value to convert, format or stage.</param>
    /// <returns>Combines the CLR type and formatted value to detect changes during editing.</returns>
    private static string Fingerprint(object? value) => value?.GetType().FullName + ":" + GXDLMSObjectEditState.Format(value);
    /// <summary>Provides an instance-unique prefix for the editor&apos;s HTML element identifiers.</summary>
    private readonly string _id = $"gx-attribute-{Guid.NewGuid():N}";
    /// <summary>References the rendered table so edits can refresh its rows.</summary>
    private GXTable<int>? _table;
    /// <summary>Selected row for the table's built-in context menu.</summary>
    private int _menuRow = -1;
    /// <summary>Formats the current value for display, masking passwords and applying field-specific formatting.</summary>
    private string Display
    {
        get
        {
            try
            {
                var value = CurrentValue;
                if (value is byte[] { Length: 0 })
                {
                    return string.Empty;
                }

                if (InputKind == "password" && !string.IsNullOrEmpty(GXWireValue.Display(value)))
                {
                    return "••••••••";
                }

                if (InputKind == "hex" && value is byte[] hexBytes)
                {
                    return GXDLMSTranslator.ToHex(hexBytes);
                }

                if (Format is not null && value is IFormattable formatted)
                {
                    return formatted.ToString(Format, CultureInfo.InvariantCulture);
                }

                if (value is byte[] bytes && InputKind is "text" or "ascii" or "password")
                {
                    return InputKind == "password" && bytes.Length > 0 ? "••••••••" : System.Text.Encoding.UTF8.GetString(bytes);
                }

                if (InputKind == "ip" && value is byte[] ipBytes)
                {
                    return new System.Net.IPAddress(ipBytes).ToString();
                }

                if (InputKind == "ip" && value is uint address)
                {
                    return new System.Net.IPAddress(BitConverter.GetBytes(address).Reverse().ToArray()).ToString();
                }

                if (InputKind == "scaler")
                {
                    return Math.Pow(10, Convert.ToSByte(value, CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture);
                }

                if (EnumType?.IsEnum == true)
                {
                    return Enum.ToObject(EnumType, Convert.ToInt64(value, CultureInfo.InvariantCulture)).ToString() ?? string.Empty;
                }

                return value is GXArray array ? string.Format(System.Globalization.CultureInfo.CurrentCulture, Properties.Resources.Text0Items, array.Count) : GXWireValue.Display(value);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException) { return ex.Message; }
        }
    }
    /// <summary>Gets whether the selected value needs a collection editor.</summary>
    private bool IsCollection
    {
        get
        {
            try
            {
                return CurrentValue is GXArray;
            }
            catch { return false; }
        }
    }
    /// <summary>Gets whether the selected value can use the inline scalar editor.</summary>
    private bool IsSimple
    {
        get
        {
            try
            {
                return EditorTypePaths?.Contains("") != true && CurrentValue is not (GXArray or GXStructure) && (Indices.Length != 0 || !Edit.IsXmlAttribute(Index));
            }
            catch { return false; }
        }
    }
    /// <summary>Gets the active input draft or the formatted value before editing begins.</summary>
    private string InlineValue => Editing ? Draft : DraftText();
    /// <summary>Validates and stages a scalar value entered inline.</summary>
    /// <param name="value">The new text entered in the field.</param>
    /// <returns>A task that completes after validation and any table refresh.</returns>
    public async System.Threading.Tasks.Task ChangeInlineAsync(string value)
    {
        if (!IsSimple || !CanEditNow)
        {
            return;
        }

        if (!Editing)
        {
            BeginEdit();
        }

        Draft = value;
        await AcceptAsync();
    }
    /// <summary>Gets the input or table variant selected for the current value.</summary>
    private string Kind => CurrentValue is GXDateTime ? "datetime" : InputKind ?? (CurrentValue is bool ? "bool" : Edit.IsXmlAttribute(Index) && Indices.Length == 0 ? "textarea" : "text");
    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (!ReferenceEquals(_lastEdit, Edit) || _lastIndex != Index || _lastPath != CurrentPath)
        {
            CancelEdit();
            _menuRow = -1;
        }

        if (TableContent is null && (CurrentValue is not GXArray rows || _menuRow >= rows.Count)) _menuRow = -1;

        _lastEdit = Edit;
        _lastIndex = Index;
        _lastPath = CurrentPath;
    }
    /// <summary>Follows nested collection indices and returns the selected value.</summary>
    /// <param name="value">The input value to convert, format or stage.</param>
    /// <param name="path">The zero-based indices to follow through nested collections.</param>
    /// <returns>The selected or copied value, or null when the source value is null.</returns>
    private static object? At(object? value, IEnumerable<int> path)
    {
        foreach (var part in path)
        {
            value = ((IList<object>)value!)[part];
        }

        return value;
    }
    /// <summary>Copies the containing collections and replaces the selected nested value.</summary>
    /// <param name="root">The root collection containing the selected nested value.</param>
    /// <param name="value">The input value to convert, format or stage.</param>
    /// <returns>The selected or copied value, or null when the source value is null.</returns>
    private object? Replace(object? root, object? value)
    {
        var path = Indices;
        if (path.Length == 0)
        {
            return value;
        }

        var parent = (IList<object>)At(root, path.Take(path.Length - 1))!;
        parent[path[^1]] = value!;
        return root;
    }
    /// <summary>Starts an editing session with a copy of the current attribute value.</summary>
    public void BeginEdit()
    {
        if (!CanEditNow)
        {
            return;
        }

        _openedEdit = Edit;
        _row = null;
        _remove = false;
        _openedFingerprint = Fingerprint(CurrentValue);
        _wireDraft = GXWireValue.Copy(CurrentValue);
        Draft = DraftText();
        Error = null;
        Editing = true;
    }
    /// <summary>Formats the current value for the field&apos;s input representation.</summary>
    /// <returns>The formatted text for the supplied value.</returns>
    private string DraftText()
    {
        var value = CurrentValue;
        if (ValueItems is { Count: > 0 })
        {
            return value is GXBitString bits ? bits.ToInteger().ToString(CultureInfo.InvariantCulture)
                : value is Enum ? Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)
                : Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        }
        if (InputKind == "logicalname" && value is byte[] name)
        {
            return string.Join(".", name);
        }
        if (InputKind is "scaler" or "ip" || Format is not null)
        {
            return Display;
        }

        if (value is GXBitString flags && EnumType is not null)
        {
            return flags.ToInteger().ToString(CultureInfo.InvariantCulture);
        }

        if (value is byte[] bytes && InputKind is "text" or "ascii" or "password")
        {
            return System.Text.Encoding.UTF8.GetString(bytes);
        }

        return Indices.Length != 0 || value is GXBitString ? GXWireValue.Editable(value) : Edit.AttributeText(Index);
    }
    /// <summary>Starts editing a copy of a collection row.</summary>
    /// <param name="row">The zero-based index of the collection row.</param>
    public void BeginRow(int row)
    {
        if (CurrentValue is not GXArray rows || row < 0 || row >= rows.Count) return;
        BeginEdit();
        if (!Editing)
        {
            return;
        }

        _row = row;
        _wireDraft = GXWireValue.Copy(((GXArray)CurrentValue!)[row]);
    }
    /// <summary>Starts editing a new collection row using the row factory or the first existing row.</summary>
    public void BeginAdd()
    {
        BeginEdit();
        if (!Editing)
        {
            return;
        }

        var values = (GXArray)CurrentValue!;
        if (CreateRow is null && values.Count == 0)
        {
            CancelEdit();
            return;
        }
        _row = -1;
        _wireDraft = GXWireValue.Copy(CreateRow?.Invoke() ?? values[0]);
    }
    /// <summary>Opens a confirmation session for removing a collection row.</summary>
    /// <param name="row">The zero-based index of the row to remove.</param>
    public void BeginRemove(int row)
    {
        BeginRow(row);
        _remove = Editing;
    }
    /// <summary>Discards the current editing session and clears its error.</summary>
    public void CancelEdit()
    {
        Editing = false;
        Error = null;
        _openedEdit = null;
        _row = null;
        _wireEditor = null;
    }
    /// <summary>Validates and stages the current draft or collection change in the shared edit state.</summary>
    /// <returns>A task that completes after staging the change and refreshing the table.</returns>
    public async System.Threading.Tasks.Task AcceptAsync()
    {
        if (!Editing || !CanEditNow || !ReferenceEquals(Edit, _openedEdit))
        {
            return;
        }

        try
        {
            if (InputKind == "hex" && _wireDraft is not (GXArray or GXStructure) && !_row.HasValue)
            {
                _ = Convert.FromHexString(string.Concat(Draft.Where(character => !char.IsWhiteSpace(character))));
            }

            if (_openedFingerprint != Fingerprint(CurrentValue))
            {
                Error = Properties.Resources.TheValueChangedCancelAndOpenTheEditorAgain;
                return;
            }
            if (_wireEditor is not null && !_wireEditor.IsValid)
            {
                Error = Properties.Resources.CorrectTheInvalidFieldsBeforeAccepting;
                return;
            }
            object? value;
            if (_row is int row)
            {
                var values = (GXArray)CurrentValue!;
                if (_remove)
                {
                    values.RemoveAt(row);
                }
                else if (row < 0)
                {
                    values.Add(_wireDraft!);
                }
                else
                {
                    values[row] = _wireDraft!;
                }

                value = Replace(ReadAttribute(), values);
            }
            else if (_wireDraft is GXArray or GXStructure || EditorTypePaths?.Contains("") == true)
            {
                value = Replace(ReadAttribute(), _wireDraft);
            }
            else if (Indices.Length > 0)
            {
                object partValue;
                if (InputKind == "scaler")
                {
                    var exponent = Math.Log10(double.Parse(Draft, CultureInfo.InvariantCulture));
                    if (!double.IsFinite(exponent) || Math.Abs(exponent - Math.Round(exponent)) > 1e-9 || exponent < sbyte.MinValue || exponent > sbyte.MaxValue)
                    {
                        throw new FormatException(Properties.Resources.ScalerMustBeAPositivePowerOfTen);
                    }

                    partValue = (sbyte)Math.Round(exponent);
                }
                else if (CurrentValue is byte[] && InputKind is "text" or "ascii" or "password")
                {
                    partValue = System.Text.Encoding.UTF8.GetBytes(Draft);
                }
                else if (CurrentValue is byte[] && InputKind == "ip")
                {
                    partValue = System.Net.IPAddress.Parse(Draft).GetAddressBytes();
                }
                else if (Format?.StartsWith('X') == true)
                {
                    partValue = Convert.ChangeType(ulong.Parse(Draft, NumberStyles.HexNumber, CultureInfo.InvariantCulture), CurrentValue!.GetType(), CultureInfo.InvariantCulture);
                }
                else
                {
                    partValue = GXWireValue.Parse(Draft, CurrentValue);
                }

                value = Replace(ReadAttribute(), partValue);
            }
            else
            {
                var text = CurrentValue is GXBitString bits && (EnumType is not null || ValueItems is { Count: > 0 }) ? new GXBitString(uint.Parse(Draft, CultureInfo.InvariantCulture), (byte)bits.ToString().Length).ToString() : Draft;
                if (InputKind == "datetime" && Draft.Contains('T') && DateTime.TryParse(Draft, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                {
                    text = new GXDateTime(date).ToFormatMeterString(CultureInfo.InvariantCulture);
                }

                if (CurrentValue is byte[] && InputKind is "text" or "ascii" or "password")
                {
                    text = GXDLMSTranslator.ToHex(System.Text.Encoding.UTF8.GetBytes(Draft));
                }

                if (ValueItems is not { Count: > 0 } && Format?.StartsWith('X') == true)
                {
                    text = ulong.Parse(Draft, NumberStyles.HexNumber, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
                }

                if (!GXWireValue.TryAttribute(Edit, Index, text, out var validation))
                {
                    Error = validation;
                    return;
                }
                Edit.EditAttribute(Index, text);
                CancelEdit();
                await RefreshTable();
                return;
            }
            if (!Edit.TryEditAttributeValue(Index, value, out var error,
                allowTypeChange: !_row.HasValue && Indices.Length == 0 && AllowTypeChange,
                useConfirmedWire: TableContent is null))
            {
                Error = error;
                return;
            }
            CancelEdit();
            await RefreshTable();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException) { Error = ex.Message; }
    }
    /// <summary>Refreshes the collection table when a table instance is available.</summary>
    /// <returns>A task that completes when the request or callback has finished.</returns>
    private System.Threading.Tasks.Task RefreshTable() => _table?.RefreshDataAsync(false) ?? System.Threading.Tasks.Task.CompletedTask;
    /// <summary>Supplies the current row indices and total count to the table.</summary>
    /// <param name="request">The table request; this provider returns the complete current row set.</param>
    /// <returns>The current table rows together with their total count.</returns>
    private ValueTask<ItemsProviderResult<int>> ProvideRows(GXItemsProviderRequest request)
    {
        var count = ((GXArray)CurrentValue!).Count;
        return ValueTask.FromResult(new ItemsProviderResult<int>(Enumerable.Range(0, count), count));
    }
    /// <summary>Formats the selected row into the table&apos;s visible cells.</summary>
    /// <param name="row">The zero-based row index in the current table.</param>
    /// <returns>The formatted text for the supplied value.</returns>
    private string[] Cells(int row)
    {
        var value = ((GXArray)CurrentValue!)[row];
        if (ColumnPaths is not null)
        {
            return ColumnPaths.Select((path, column) => FormatCell(At(value, path.Split('.').Select(int.Parse)), EditorKinds?.ElementAtOrDefault(column) ?? InputKind, ColumnFormats?.ElementAtOrDefault(column), column)).ToArray();
        }

        var cells = value is GXStructure structure ? structure.ToArray() : new[] { value };
        if (ColumnIndices is not null)
        {
            cells = ColumnIndices.Select(index => cells.ElementAtOrDefault(index)).ToArray()!;
        }

        if (Columns?.Length == 1)
        {
            return [string.Join(" / ", cells.Select((cell, column) => FormatCell(cell, EditorKinds?.ElementAtOrDefault(column) ?? InputKind, ColumnFormats?.ElementAtOrDefault(column), column)))];
        }

        if (Columns is not null && cells.Length != Columns.Length)
        {
            var flattened = Flatten(value).ToArray();
            if (flattened.Length == Columns.Length)
            {
                cells = flattened;
            }
        }
        return cells.Select((cell, column) => FormatCell(cell, EditorKinds?.ElementAtOrDefault(ColumnIndices?.ElementAtOrDefault(column) ?? column) ?? InputKind, ColumnFormats?.ElementAtOrDefault(column), column)).ToArray();
    }
    /// <summary>Formats a cell using its configured input kind and display format.</summary>
    /// <param name="value">The input value to convert, format or stage.</param>
    /// <param name="kind">The configured scalar input kind for this cell.</param>
    /// <param name="format">The optional display format applied to scalar cell values.</param>
    /// <param name="column">The zero-based visible column index.</param>
    /// <returns>The formatted text for the supplied value.</returns>
    private string FormatCell(object? value, string? kind, string? format, int column)
    {
        if (CellFormatter?.Invoke(column, value) is { } textValue) return textValue;
        if (format == "ascii-or-hex" && value is byte[] data)
        {
            return data.All(character => character is >= 0x20 and <= 0x7E or 0x09 or 0x0A or 0x0D)
                ? System.Text.Encoding.ASCII.GetString(data)
                : GXDLMSTranslator.ToHex(data);
        }
        if (!string.IsNullOrEmpty(format) && value is IFormattable formatted)
        {
            return formatted.ToString(format, CultureInfo.InvariantCulture);
        }

        if (kind == "password")
        {
            return string.IsNullOrEmpty(GXWireValue.Display(value)) ? string.Empty : "••••••••";
        }

        if (kind is "text" or "ascii" && value is byte[] text)
        {
            return System.Text.Encoding.UTF8.GetString(text);
        }

        if (kind == "hex" && value is byte[] hex)
        {
            return GXDLMSTranslator.ToHex(hex);
        }

        if (kind == "ip" && value is byte[] bytes)
        {
            return new System.Net.IPAddress(bytes).ToString();
        }

        if (kind == "ip" && value is uint address)
        {
            return new System.Net.IPAddress(BitConverter.GetBytes(address).Reverse().ToArray()).ToString();
        }

        if (kind == "datetime" && value is byte[] date)
        {
            return GXDLMSObjectEditState.Format(GXDLMSClient.ChangeType(date, date.Length == 4 ? DataType.Time : date.Length == 5 ? DataType.Date : DataType.DateTime, false));
        }

        return GXWireValue.Display(value);
    }
    /// <summary>Enumerates scalar leaves of nested GXStructure values.</summary>
    /// <param name="value">The input value to convert, format or stage.</param>
    /// <returns>Enumerates scalar leaves of nested GXStructure values.</returns>
    private static IEnumerable<object?> Flatten(object? value) => value is GXStructure structure ? structure.SelectMany(Flatten) : [value];
    /// <summary>Prevents further editing and discards the current editing session.</summary>
    public void Dispose()
    {
        _disposed = true;
        CancelEdit();
    }
}
