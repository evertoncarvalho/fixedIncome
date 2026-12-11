using FixedIncomeManager.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TaxRequester;

namespace FixedIncomeManager.Persistence
{
    public class SpreadsheetCsvParser
        : IBondsPersistency<FixedIncomeModel, CDIData>
    {
        private string _sourceString = null;
        public string SourceString
        {
            get
            {
                return _sourceString;
            }
        }

        public SpreadsheetCsvParser(string sourceString = "")
        {
            _sourceString = string.IsNullOrWhiteSpace(sourceString)
                ? "persistency/fixedIncomeSample.csv"
                : sourceString;
        }

        public ICollection<FixedIncomeModel> GetBonds()
        {
            List<FixedIncomeModel> items = new List<FixedIncomeModel>(0);
            try
            {
                if (File.Exists(SourceString))
                {
                    using (StreamReader reader = new StreamReader(SourceString))
                    {
                        string line = reader.ReadLine();
                        string[] parts = line.Split(';');
                        DateTime lastBondValueUpdate = DateTime.Parse(parts[2]);
                        while ((line = reader.ReadLine()) != null)
                        {
                            var fixedIncome = GetFixedIncomeDataFromCSV(
                                line,
                                lastBondValueUpdate);
                            if(fixedIncome != null)
                            {
                                items.Add(fixedIncome);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //TODO log
                Console.WriteLine(ex.Message);
            }
            return items;
        }

        public bool SaveBonds(ICollection<FixedIncomeModel> items)
        {
            return true;
        }

        public bool SaveRates(ICollection<CDIData> rates)
        {
            return false;
        }

        public ICollection<CDIData> GetRates()
        {
            return null;
        }

        protected FixedIncomeRateType GetFixedIncomeRateType(string rateType)
        {
            return rateType.Equals("Pós")
                || rateType.Equals("P�s")
                ? FixedIncomeRateType.FLOATING_RATE
                : FixedIncomeRateType.FIXED_RATE;
        }

        protected FixedIncomeIndexer GetFixedIncomeIndexer(string indexer)
        {
            switch (indexer.ToLower())
            {
                case "ipca":
                    return FixedIncomeIndexer.IPCA;
                case "cdi":
                    return FixedIncomeIndexer.CDI;
                default:
                    return FixedIncomeIndexer.CDI_PLUS;
            }
        }

        protected FixedIncomeModel GetFixedIncomeDataFromCSV(
            string csv,
            DateTime? lastBondValueUpdate = null)
        {
            char separator = ';';
            string[] parts = null;
            if (string.IsNullOrEmpty(csv)
                || csv.IndexOf(separator) == 0)
            {
                throw new ArgumentException("invalid csv");
            }
            parts = csv.Split(';');
            if (string.IsNullOrWhiteSpace(parts[2]))
            {
                return null;
            }

            FixedIncomeModel fixedIncome = new FixedIncomeModel(
                parts[0],
                parts[4],
                double.Parse(parts[1], System.Globalization.NumberStyles.Currency),
                double.Parse(parts[2], System.Globalization.NumberStyles.Currency),
                double.Parse(parts[5].Trim('%')),
                (FixedIncomeType)Enum.Parse(typeof(FixedIncomeType), parts[8]),
                GetFixedIncomeRateType(parts[7]),
                GetFixedIncomeIndexer(parts[6]),
                DateTime.Parse(parts[3]),
                DateTime.Parse(parts[18]));
            if (lastBondValueUpdate != null)
            {
                fixedIncome.LastBondValueUpdate = lastBondValueUpdate.Value;
            }
            return fixedIncome;
        }
    }
}
