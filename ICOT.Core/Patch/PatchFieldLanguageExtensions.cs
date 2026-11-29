using System.Collections.Generic;
using ICOT.Core.Utils.DTOs;

namespace ICOT.Core.Patch;

/// <summary>
/// Conversion helpers between <see cref="PatchField{LanguageDto}"/> and <see cref="PatchField{T}"/>
/// backed by <see cref="Dictionary{TKey, TValue}"/> entity columns.
/// </summary>
public static class PatchFieldLanguageExtensions
{
    /// <summary>
    /// Converts a tri-state <see cref="PatchField{LanguageDto}"/> into a <see cref="PatchField{T}"/>
    /// of <see cref="Dictionary{TKey, TValue}"/> while preserving <c>Unspecified</c>, <c>Null</c>, and <c>Value</c> states.
    /// </summary>
    public static PatchField<Dictionary<string, string>> ToDictionaryPatchField(this PatchField<LanguageDto> field) =>
        field.State switch
        {
            PatchFieldState.Null => PatchField<Dictionary<string, string>>.Null,
            PatchFieldState.Value => PatchField<Dictionary<string, string>>.From(field.Value.ToDictionary()),
            _ => PatchField<Dictionary<string, string>>.Unspecified
        };
}
