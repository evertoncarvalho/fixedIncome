using FixedIncomeManager.Models;
using System.Globalization;
using System.Text;

namespace FixedIncomeManager.Helpers
{
    public static class FinancialEnumParsers
    {
        public static AssetIndex ParseIndex(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return default;
            }
            string cleanInput = RemoveDiacritcs(input.Trim().ToLowerInvariant());
            switch (input.ToLower())
            {
                case "ipca":
                case "ipca+":
                case "inflacao":
                    return AssetIndex.INFLATION_LINKED;
                case "cdi":
                case "pos":
                case "posfixado":
                case "floating":
                    return AssetIndex.FLOATING;
                case "cdi+":
                    return AssetIndex.LINKED;
                case "pre":
                case "prefixado":
                case "fixed":
                    return AssetIndex.FIXED;
                default:
                    return default;
            }
        }
        /// <summary>
        /// The value of arg "type" define if it is fixed or floating. If it is floating, the arg "rateType" define if it related with cdi or ipca
        /// </summary>
        /// <param name="rateType">Represents the index even if it is fixed (CDI, IPCA, CDI+)</param>
        /// <param name="type">Represents if it is floating of fixed (pré, pró)</param>
        /// <returns></returns>
        public static AssetIndex ParseIndex(string rateType, string type)
        {
            AssetIndex fromType = ParseIndex(type);
            if(fromType == AssetIndex.FIXED)
            {
                return fromType;
            }
            return ParseIndex(rateType);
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
        private static string EnumToPtBr(this AssetIndex index) => index switch
        {
            AssetIndex.FIXED => "Pré",
            AssetIndex.LINKED => "Pós",
            AssetIndex.FLOATING => "Pós",
            AssetIndex.INFLATION_LINKED => "Inflação",
            _ => index.ToString()
        };
    }
}
