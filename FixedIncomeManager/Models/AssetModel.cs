using FixedIncomeManager.Helpers;
using Newtonsoft.Json;

namespace FixedIncomeManager.Models;

public enum AssetIndex
    : short
{
    UNKNOWN,
    LINKED, // Has a fixed rate part plus floating with CDI (Certificado de Depósito Bancário)
    INFLATION_LINKED, // Same as above but floating with inflation rate (IPCA - Índice nacional de Preços ao Consumidor Amplo (12 meses))
    FIXED, // (Pré fixado)
    FLOATING // (Pós fixado)
}

public enum AssetType
    : short
{
    LC, // Letra de Câmbio
    LCA, // Letra de Crédito de Agronegócio
    LCI, // Letra de Crédito Imobiliário
    CDB, // Certificado de Depósito Bancário
    CRA, // Certificado de Recebíveis de Agronegócio (Não garantido pelo FGC - Fundo Garantidor de Crédito)
    CRI // Certificado de Recebívies Imobiliário (Não garantido pelo FGC - Fundo Garantidor de Crédito)
}

public class AssetModel
{
    /// <summary>
    /// Used for future values projections
    /// </summary>
    private readonly FixedIncomeCalculator _calculator;

    /// <summary>
    /// Used with DbEntities
    /// </summary>
    public ulong Id { get; set; }
    /// <summary>
    /// Name of the company
    /// </summary>
    public string Name { get; private set; }
    /// <summary>
    /// Name of the broker
    /// </summary>
    public string Broker { get; private set; }
    /// <summary>
    /// The value pay for the assets
    /// </summary>
    public double Capital { get; private set; }
    /// <summary>
    /// Remuneration rate
    /// </summary>
    public double Remuneration { get; private set; }
    /// <summary>
    /// Flavor of the fixed income.
    /// </summary>
    public AssetType Type { get; protected set; }
    /// <summary>
    /// Rate used for assets remuneration
    /// </summary>
    public AssetIndex Index { get; private set; }
    /// <summary>
    /// Hiring date
    /// </summary>
    public DateTime Hiring { get; protected set; }
    /// <summary>
    /// Expiration Data
    /// </summary>
    public DateTime Expiration { get; protected set; }
    /// <summary>
    /// Update date of asset value. It changes when the remuneration rate change.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
    /// <summary>
    /// asset value at registration or before rate update
    /// </summary>
    public double LastAssetValue { get; private set; }
    /// <summary>
    /// Current asset value projection
    /// </summary>
    public double CurrentAssetValue { get; set; }
    /// <summary>
    /// asset value projection at the expiration
    /// </summary>
    public double AssetValueAtExpiration { get; set; }
    /// <summary>
    /// asset value projection at the expiration without fees
    /// </summary>
    public double NetAssetValueAtExpiration { get; set; }
    /// <summary>
    /// Net Profit at assets the expiration
    /// </summary>
    public double Profit
    {
        get
        {
            return NetAssetValueAtExpiration - Capital;
        }
    }
    /// <summary>
    /// Brazilian taxation for fixed income
    /// </summary>
    public virtual double Tax
    {
        get
        {
            if (Type == AssetType.LCA
                || Type == AssetType.LCI)
            {
                return 0f;
            }

            int daysUntilDeadline = (Expiration - Hiring).Days;
            if (daysUntilDeadline < 180)
            {
                return 0.225f;
            }
            if (daysUntilDeadline < 360)
            {
                return 0.20f;
            }
            if (daysUntilDeadline < 720)
            {
                return 0.175f;
            }
            return 0.15f;
        }
    }
    [JsonConstructor]
    public AssetModel(
        string name,
        double capital,
        DateTime hiring,
        string broker,
        double remuneration,
        AssetIndex index,
        AssetType type,
        DateTime expiration)
        : this(name, broker, capital, 0, remuneration, type, index, hiring, expiration)
    {
        LastAssetValue = capital;
    }
    public AssetModel(
        string name,
        string broker,
        double capital,
        double lastAssetValue,
        double remuneration,
        AssetType type,
        AssetIndex index,
        DateTime hiring,
        DateTime expiration)
    {
        Name = name;
        Broker = broker;
        Capital = capital;
        LastAssetValue = lastAssetValue;
        Remuneration = remuneration;
        Type = type;
        Index = index;
        Hiring = hiring;
        Expiration = expiration;
        _calculator = index == AssetIndex.FIXED
            ? new FixedCalculator()
            : new FloatingCalculator();
    }

    public double GetDailyFloatingRateRemuneration(double indexerValue)
    {
        return _calculator.GetDailyRate(Remuneration, indexerValue);
    }

    public double GetDailyFixedRateRemuneration()
    {
        return _calculator.GetDailyRate(Remuneration, 1d);
    }

    public void UpdateAssetsProjections(
        RateModel rate,
        DateTime referenceDate,
        List<DateTime> holidays)
    {
        if (Index == AssetIndex.INFLATION_LINKED)
        {
            Console.WriteLine("break;");
        }
        if (Index == AssetIndex.FIXED)
        {
            UpdateFixedProjection(referenceDate, rate, holidays!);
        }
        else
        {
            UpdateFloatingProjection(referenceDate, rate, holidays!);
        }
        NetAssetValueAtExpiration = CurrentAssetValue * (1 - Tax);
        UpdatedAt = referenceDate;
    }
    public void UpdateFixedProjection(
        DateTime referenceDate,
        RateModel rate,
        List<DateTime> holidays)
    {
        if (rate == null)
        {
            return;
        }
        CurrentAssetValue = GetFutureValue(
            Capital,
            Hiring,
            referenceDate,
            holidays,
            rate,
            AssetIndex.FIXED);
        AssetValueAtExpiration = GetFutureValue(
            Capital,
            Hiring,
            Expiration,
            holidays,
            rate,
            AssetIndex.FIXED);
    }
    public void UpdateFloatingProjection(
        DateTime referenceDate,
        RateModel rate,
        List<DateTime> holidays)
    {
        if (rate == null)
        {
            return;
        }

        CurrentAssetValue = GetFutureValue(
            LastAssetValue,
            UpdatedAt,
            referenceDate,
            holidays,
            rate,
            AssetIndex.FLOATING);
        AssetValueAtExpiration = GetFutureValue(
            LastAssetValue,
            UpdatedAt,
            Expiration,
            holidays,
            rate,
            AssetIndex.FLOATING);
    }
    public double GetFutureValue(
        double initialValue,
        DateTime begin,
        DateTime end,
        List<DateTime> holidays,
        RateModel rate,
        AssetIndex index)
    {
        double assetRate = index == AssetIndex.FIXED
            ? GetDailyFixedRateRemuneration()
            : GetDailyFloatingRateRemuneration(rate.Rate);
        int workingDays = GetWorkingDaysBetween(
            begin,
            end,
            holidays);
        return initialValue *
            Math.Pow(1 + assetRate, workingDays);
    }
    internal int GetWorkingDaysBetween(
        DateTime begin,
        DateTime end,
        List<DateTime> holidays)
    {
        HashSet<DateTime> holidaysSet = [.. holidays];
        var firstWorkingDay = AdjustWorkingDay(begin, holidaysSet);

        if (firstWorkingDay > end)
        {
            return 0;
        }

        int days = (end - firstWorkingDay).Days + 1;
        int weeks = days / 7;
        int leftoverDays = days % 7;
        int workingDays = weeks * 5;
        int leftOverBegin = (int)firstWorkingDay.DayOfWeek;
        for (int i = 0; i < leftoverDays; ++i)
        {
            int currentDay = (leftOverBegin + i) % 7;
            if (currentDay != 0 && currentDay != 6)
            {
                ++workingDays;
            }
        }

        int holidayCount = holidaysSet.Count(item =>
            item >= firstWorkingDay &&
            item < end &&
            item.DayOfWeek != DayOfWeek.Saturday &&
            item.DayOfWeek != DayOfWeek.Sunday);

        return workingDays - holidayCount;
    }

    private DateTime AdjustWorkingDay(DateTime begin, HashSet<DateTime> holidaysSet)
    {
        while (begin.DayOfWeek == DayOfWeek.Saturday
            || begin.DayOfWeek == DayOfWeek.Sunday
            || holidaysSet.Contains(begin))
        {
            begin = begin.AddDays(1);
        }
        return begin;
    }
}
