using System;
using System.Collections.Generic;
using FluentValidation;
using ICOT.Core.Utils.Enums;

namespace ICOT.Core.Utils.DTOs;

/// <summary>
/// Validates <see cref="LanguageDto"/> instances, rejecting any keys outside <see cref="LanguageCode.All"/>.
/// </summary>
public sealed class LanguageDtoValidator : AbstractValidator<LanguageDto>
{
    public LanguageDtoValidator()
    {
        RuleFor(x => x).Custom((dto, context) =>
        {
            var unsupported = dto?.GetUnsupportedKeys();
            if (unsupported is { Count: > 0 })
            {
                context.AddFailure(LanguageDtoValidationExtensions.BuildUnsupportedKeysMessage(unsupported));
            }
        });
    }
}

/// <summary>
/// FluentValidation extensions for <see cref="LanguageDto"/>.
/// </summary>
public static class LanguageDtoValidationExtensions
{
    /// <summary>
    /// Ensures the <see cref="LanguageDto"/> contains only supported language keys (<see cref="LanguageCode.All"/>).
    /// Designed to compose cleanly inside <c>RuleForPatch(...).WhenHasValue(r =&gt; r.ValidLanguage())</c>.
    /// </summary>
    public static IRuleBuilderOptionsConditions<T, LanguageDto> ValidLanguage<T>(
        this IRuleBuilder<T, LanguageDto> ruleBuilder)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);

        return ruleBuilder.Custom((dto, context) =>
        {
            var unsupported = dto?.GetUnsupportedKeys();
            if (unsupported is { Count: > 0 })
            {
                context.AddFailure(BuildUnsupportedKeysMessage(unsupported));
            }
        });
    }

    internal static string BuildUnsupportedKeysMessage(IEnumerable<string> unsupportedKeys) =>
        $"Unsupported language key(s): {string.Join(", ", unsupportedKeys)}. Allowed languages are: {string.Join(", ", LanguageCode.All)}.";
}
