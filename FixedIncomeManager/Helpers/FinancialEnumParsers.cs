using FixedIncomeManager.Models;
using System.Globalization;
using System.Text;

namespace FixedIncomeManager.Helpers
{
    public static class FinancialEnumParsers
    {
        public static AssetRateType ParseRateType(string input)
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
                    return AssetRateType.FIXED;
                case "pos":
                case "posfixado":
                case "floating":
                    return AssetRateType.FLOATING;
                default:
                    return AssetRateType.UNKNOWN;
            }
        }
        public static AssetIndex ParseIndexer(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return default;
            }
            switch (input.ToLower())
            {
                case "ipca":
                    return AssetIndex.INFLATION_LINKED;
                case "cdi":
                    return AssetIndex.CDI;
                case "cdi+":
                    return AssetIndex.LINKED;
                default:
                    return default;
            }
        }
        public static AssetType ParseBondType(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return default;
            }
            return (AssetType)Enum.Parse(typeof(AssetType), input);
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
        private static string EnumToPtBr(this AssetRateType rateType) => rateType switch
        {
            AssetRateType.FIXED => "Pré",
            AssetRateType.FLOATING => "Pós",
            _ => rateType.ToString()
        };
    }
}
