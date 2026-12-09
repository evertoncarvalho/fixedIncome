
namespace FixedIncomeManager.Models
{
    public enum RateType
    {
        CDI,
        IPCA12
    }
    public class RateModel
    {
        /// <summary>
        /// Used with DbEntities
        /// </summary>
        public ulong Id { get; set; }
        public double Rate { get; private set; } = 1d;
        public RateType Type { get; private set; }
        public DateTime Date { get; set; }
        public RateModel(RateType type)
        {
            Type = type;
            Date = DateTime.Now.Date;
        }
        internal protected void UpdateRate(double rate)
        {
            Rate = rate;
        }
        public override bool Equals(object? obj)
        {
            var other = obj as RateModel;
            if (other == null)
            {
                return false;
            }
            return Rate == other.Rate
                && Type == other.Type;
        }
        public override int GetHashCode()
        {
            return GetHashCode();
        }
    }
}
