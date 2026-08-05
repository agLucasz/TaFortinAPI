using System.Globalization;
using System.Text;

namespace TaFortin.Shared.Extensions
{
    public static class StringExtensions
    {
        public static string OnlyDigits(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return new string(value.Where(char.IsDigit).ToArray());
        }

        public static string NormalizeForComparison(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var decomposed = value.Trim().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);
            var previousWasWhiteSpace = false;

            foreach (var character in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if (char.IsWhiteSpace(character))
                {
                    if (!previousWasWhiteSpace)
                    {
                        builder.Append(' ');
                    }

                    previousWasWhiteSpace = true;
                    continue;
                }

                previousWasWhiteSpace = false;
                builder.Append(char.ToUpperInvariant(character));
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }

        public static bool EqualsNormalized(this string? value, string? other)
        {
            return value.NormalizeForComparison() == other.NormalizeForComparison();
        }
    }
}
