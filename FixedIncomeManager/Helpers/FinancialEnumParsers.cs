using FixedIncomeManager.Models;
using System.Globalization;
using System.Text;

namespace FixedIncomeManager.Helpers
{
    public static class FinancialEnumParsers
    {
        public static FixedIncomeRateType ParseRateType(string input)
        {
            if(string.IsNullOrEmpty(input))
            {
                return default;
            }
            string cleanInput = RemoveDiacritcs(input.Trim().ToLowerInvariant());
            switch (cleanInput)
            {
                case "pre":
                case "prefixado":
                case "fixed":
                    return FixedIncomeRateType.FIXED_RATE;
                case "pos":
                case "posfixado":
                case "floating":
                    return FixedIncomeRateType.FLOATING_RATE;
                default:
                    return FixedIncomeRateType.UNKNOWN;
            }
        }
        public static FixedIncomeIndexer ParseIndexer(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return default;
            }
            switch (input.ToLower())
            {
                case "ipca":
                    return FixedIncomeIndexer.IPCA;
                case "cdi":
                    return FixedIncomeIndexer.CDI;
                case "cdi+":
                    return FixedIncomeIndexer.CDI_PLUS;
                default:
                    return default;
            }
        }
        public static FixedIncomeType ParseBondType(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return default;
            }
            return (FixedIncomeType)Enum.Parse(typeof(FixedIncomeType), input);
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
