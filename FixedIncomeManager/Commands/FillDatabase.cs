using FixedIncomeManager.Helpers;
using FixedIncomeManager.Models;
using Serilog;

namespace FixedIncomeManager.Commands
{
    public class FillDataBase : ICommand<string>
    {
        public FillDataBase()
        {
            //NOOP
        }
        public bool Available { get { return true; } }
        public string Name { get { return "fill-database"; } }
        public string Usage { get { return Name + "<csv-path>"; } }
        public string Discription { get { return "Import csv to sqlite database."; } }
        public async Task<object> ExecuteAsync(string[] args, CancellationToken cancellationToken = default)
            => await ExecuteTypedAsync(args, cancellationToken);
        public async Task<string> ExecuteTypedAsync(string[] args, CancellationToken cancellationToken = default)
        {
            string csvFilePath = args[0];
            List<FixedIncomeModel> fromCSV = GetBonds(csvFilePath);
            Log.Information($"GetBonds from csv {fromCSV.Count}");
            string result = PortifolioManager.Instance.FillDatabase(fromCSV);
            if(!string.IsNullOrEmpty(result))
            {
                return result;
            }
            return "ok";
        }
        protected List<FixedIncomeModel> GetBonds(string csvFilePath)
        {
            List<FixedIncomeModel> items = new(0);
            if (!File.Exists(csvFilePath)
                || new FileInfo(csvFilePath).Length == 0)
            {
                return items;
            }

            using (StreamReader reader = new (csvFilePath))
            {
                string? line = reader.ReadLine();
                string[] parts = !string.IsNullOrEmpty(line)
                    ? line.Split(';')
                    : [];
                DateTime lastBondValueUpdate = DateTime.Parse(parts[2]);
                while ((line = reader.ReadLine()) != null)
                {
                    var fixedIncome = CSVToBond(line, lastBondValueUpdate);
                    if (fixedIncome != null)
                    {
                        items.Add(fixedIncome);
                    }
                }
            }
            return items;
        }
        protected FixedIncomeModel? CSVToBond(string csv, DateTime? lastBondValueUpdate = null)
        {
            char separator = ';';
            if (csv.IndexOf(separator) == 0)
            {
                return null;
            }

            string[] parts = csv.Split(separator);
            FixedIncomeModel fixedIncome = new FixedIncomeModel(
                parts[0],
                parts[4],
                double.Parse(parts[1], System.Globalization.NumberStyles.Currency),
                double.Parse(parts[2], System.Globalization.NumberStyles.Currency),
                double.Parse(parts[5].Trim('%')),
                FinancialEnumParsers.ParseBondType(parts[8]),
                FinancialEnumParsers.ParseRateType(parts[7]),
                FinancialEnumParsers.ParseIndexer(parts[6]),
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
