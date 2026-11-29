using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ICOT.Core.Utils.Enums;

namespace ICOT.Core.Utils.DTOs;

/// <summary>
/// Standardized multilingual text DTO supporting platform languages (<c>fa</c>, <c>en</c>, <c>ar</c>, <c>tr</c>).
/// Unknown JSON keys are captured in <see cref="AdditionalData"/> so request validators can reject them with HTTP 422.
/// </summary>
public class LanguageDto
{
    [JsonPropertyName(LanguageCode.Fa)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Fa { get; set; }

    [JsonPropertyName(LanguageCode.En)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? En { get; set; }

    [JsonPropertyName(LanguageCode.Ar)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Ar { get; set; }

    [JsonPropertyName(LanguageCode.Tr)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tr { get; set; }

    /// <summary>
    /// Captures any unsupported JSON properties sent in the payload for validation.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; set; }

    /// <summary>
    /// Returns any unsupported language keys present in <see cref="AdditionalData"/>.
    /// </summary>
    public IReadOnlyCollection<string> GetUnsupportedKeys() =>
        AdditionalData is { Count: > 0 } ? AdditionalData.Keys : Array.Empty<string>();

    /// <summary>
    /// Converts non-null language properties into a dictionary keyed by <see cref="LanguageCode"/>.
    /// Empty strings are preserved; an empty <see cref="LanguageDto"/> produces an empty dictionary.
    /// </summary>
    public Dictionary<string, string> ToDictionary()
    {
        var result = new Dictionary<string, string>();
        if (Fa is not null) result[LanguageCode.Fa] = Fa;
        if (En is not null) result[LanguageCode.En] = En;
        if (Ar is not null) result[LanguageCode.Ar] = Ar;
        if (Tr is not null) result[LanguageCode.Tr] = Tr;
        return result;
    }

    /// <summary>
    /// Creates a <see cref="LanguageDto"/> from a dictionary of language codes and localized strings.
    /// </summary>
    public static LanguageDto? FromDictionary(IReadOnlyDictionary<string, string>? values)
    {
        if (values is null) return null;

        var dto = new LanguageDto();
        foreach (var (key, value) in values)
        {
            if (string.Equals(key, LanguageCode.Fa, StringComparison.OrdinalIgnoreCase)) dto.Fa = value;
            else if (string.Equals(key, LanguageCode.En, StringComparison.OrdinalIgnoreCase)) dto.En = value;
            else if (string.Equals(key, LanguageCode.Ar, StringComparison.OrdinalIgnoreCase)) dto.Ar = value;
            else if (string.Equals(key, LanguageCode.Tr, StringComparison.OrdinalIgnoreCase)) dto.Tr = value;
        }

        return dto;
    }
}
