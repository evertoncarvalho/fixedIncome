using Newtonsoft.Json;

namespace TaxRequester
{
    public class IPCAData
    {
        public string AsString
        {
            get
            {
                return "ipca acumulado em 12 meses " + Rate;
            }
        }

        [JsonProperty("taxaInflacao")]
        [JsonConverter(typeof(RateConverter))]
        public double Rate { get; internal set; } = 0f;

        internal static string FormatResponse(string responseContent)
        {
            // {"conteudo":[{"titulo":"INDICADOR_INFLACAO","anoMeta":2026.0,"taxaMeta":3.0,"margemErro":1.5,"taxaInflacao":4.63,"Acumulada":3.59}]}
            int begin = responseContent.IndexOf("[");
            return responseContent.Substring(begin + 1,
                responseContent.Length - begin - 3);
        }
    }
}
