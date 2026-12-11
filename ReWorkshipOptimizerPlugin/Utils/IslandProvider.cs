using FFXIVClientStructs.FFXIV.Client.Game.MJI;

namespace ReWorkshipOptimizerPlugin.Utils;

internal class IslandProvider
{
    public static unsafe int GetIslandRank()
    {
        return MJIManager.Instance()->IslandState.CurrentRank;
    }
}
