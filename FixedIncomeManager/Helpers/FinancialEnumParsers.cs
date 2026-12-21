using FixedIncomeManager.Models;
using System.Globalization;
using System.Text;

namespace FixedIncomeManager.Helpers
{
    public static class FinancialEnumParsers
    {
        public static bool ParseRateType(string input, out FixedIncomeRateType rateType)
        {
            rateType = default;
            if(string.IsNullOrEmpty(input))
            {
                return false;
            }
            string cleanInput = RemoveDiacritcs(input.Trim().ToLowerInvariant());
            switch (cleanInput)
            {
                case "pre":
                case "prefixado":
                case "fixed":
                    rateType = FixedIncomeRateType.FIXED_RATE;
                    return true;
                case "pos":
                case "posfixado":
                case "floating":
                    rateType = FixedIncomeRateType.FLOATING_RATE;
                    return true;
                default:
                    return false;
            }
        }
        private static string RemoveDiacritcs(string rawInput)
        {
            string normalizedInput = rawInput.Normalize(NormalizationForm.FormD);
            StringBuilder builder = new StringBuilder(normalizedInput.Length);
            foreach(char c in normalizedInput)
            {
                if(CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }
            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
        private static string EnumToPtBr(this FixedIncomeRateType rateType) => rateType switch
        {
            FixedIncomeRateType.FIXED_RATE => "Pré",
            FixedIncomeRateType.FLOATING_RATE => "Pós",
            _ => rateType.ToString()
        };
    }
}
