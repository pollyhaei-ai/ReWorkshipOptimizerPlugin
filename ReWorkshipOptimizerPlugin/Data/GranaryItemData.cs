namespace ReWorkshipOptimizerPlugin.Data;

internal class GranaryItemData
{
    public readonly uint Id;
    public readonly string Component;
    public readonly string Mission;

    /// <summary>
    /// Granary material name, resolved through the Material table so it uses
    /// the game's own Item sheet (client language) instead of the hardcoded
    /// English component string. Falls back to the English string.
    /// </summary>
    public string DisplayComponent => Material.FindByFallbackName(Component)?.Name ?? Component;

    // Mission names (Meandering Meadows, Fatal Falls, ...) are expedition
    // area names, not items, so they cannot be looked up by Item ID. No
    // reliable Traditional Chinese source was found for them, so they stay
    // in English for now rather than being guessed.
    public static readonly GranaryItemData[] Items = new GranaryItemData[]
    {
        new GranaryItemData(20 /* Growth Formula */, "Alyssum", "Meandering Meadows"),
        new GranaryItemData(21 /* Garnet Rapier */, "Raw Garnet", "Fatal Falls"),
        new GranaryItemData(22 /* Spruce Round Shield */, "Spruce Log", "Wild Woods"),
        new GranaryItemData(23 /* Shark Oil */, "Hammerhead", "Bending Beaches"),
        new GranaryItemData(24 /* Silver Ear Cuffs */, "Silver Ore", "Mossy Mountains"),
        new GranaryItemData(64 /* Bouillabaisse */, "Cave Shrimp", "Crumbling Caverns"),
    };

    private GranaryItemData(uint id, string component, string mission)
    {
        Id = id;
        Component = component;
        Mission = mission;
    }
}
