using System;

namespace GodotSharpSome.Tables;

/// <summary> Column of a table of items. </summary>
/// <param name="Header"> Name of the column; a table with no name has no header. </param>
/// <param name="Text"> Gets the text of the item. </param>
public readonly record struct TableColumn<T>(string? Header, Func<T, string?> Text);
