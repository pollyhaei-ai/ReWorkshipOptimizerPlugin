using FFXIVClientStructs.FFXIV.Client.Game.MJI;

namespace ReWorkshipOptimizerPlugin.Data;

internal enum Supply
{
    Unknown = 0,
    Nonexistent = 1,
    Insufficient = 2,
    Sufficient = 3,
    Surplus = 4,
    Overflowing = 5,
}

internal static class SupplyUtils
{
    public static double Multiplier(Supply s, int produced = 0)
    {
        for (; produced >= SupplyAdjustmentBucket; produced -= SupplyAdjustmentBucket)
        {
            s = NextSupply[(int)s];
        }
        var ns = NextSupply[(int)s];
        return ((Multipliers[(int)s] * (SupplyAdjustmentBucket - produced)) + (Multipliers[(int)ns] * produced)) / SupplyAdjustmentBucket;
    }

    public static string ToDisplayString(Supply s) => s switch
    {
        Supply.Nonexistent => "沒有",
        Supply.Insufficient => "不足",
        Supply.Sufficient => "充足",
        Supply.Surplus => "過剩",
        Supply.Overflowing => "大量過剩",
        _ => "未知",
    };

    public static Supply FromFFXIV(CraftworkSupply s)
    {
        return s switch
        {
            CraftworkSupply.Nonexistent => Supply.Nonexistent,
            CraftworkSupply.Insufficient => Supply.Insufficient,
            CraftworkSupply.Sufficient => Supply.Sufficient,
            CraftworkSupply.Surplus => Supply.Surplus,
            CraftworkSupply.Overflowing => Supply.Overflowing,
            _ => Supply.Unknown,
        };
    }

    public static bool Within(Supply s, Supply min, Supply max)
    {
        return (((int)s) >= ((int)min)) && (((int)s) <= ((int)max));
    }

    private const int SupplyAdjustmentBucket = 8;
    private static readonly double[] Multipliers = { 0, 1.6, 1.3, 1, 0.8, 0.6 };
    private static readonly Supply[] NextSupply = {
        Supply.Unknown,
        Supply.Insufficient,
        Supply.Sufficient,
        Supply.Surplus,
        Supply.Overflowing,
        Supply.Overflowing,
    };
}
