using Newtonsoft.Json;

namespace TaxRequester
{
    public class CDIData
    {
        private const double cdiTick_ = .25;
        private const double over_ = .1;
        private double rate_ = 0d;

        [JsonIgnore]
        public string AsString
        {
            get
            {
                return "cdi " + Rate;
            }
        }

        [JsonProperty("MetaSelic")]
        [JsonConverter(typeof(RateConverter))]
        public double Rate
        {
            get
            {
                return rate_;
            }
            internal set
            {
                rate_ = value % cdiTick_ == 0
                    ? value - over_
                    : value;
            }
        }

        internal static string FormatResponse(string responseContent)
        {
            // {"conteudo":[{"DataReuniaoCopom":"2026-11-04T03:00:00Z","Vies":"n/a","MetaSelic":13.75}]}
            int begin = responseContent.IndexOf("[");
            return responseContent.Substring(begin + 1,
                responseContent.Length - begin - 3);
        }
    }
}
