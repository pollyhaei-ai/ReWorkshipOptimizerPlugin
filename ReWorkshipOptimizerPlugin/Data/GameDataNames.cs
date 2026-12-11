using System;
using System.Collections.Generic;
using System.Linq;

namespace ReWorkshipOptimizerPlugin.Data;

/// <summary>
/// Resolves display names from the game's own data (Lumina Excel sheets) via
/// Dalamud's IDataManager, so names follow the client language (e.g. Traditional
/// Chinese on the TC client) instead of the hardcoded English names.
///
/// How it works:
/// - Workshop handicrafts: the game sheet MJICraftworksObject is indexed by the
///   same internal craftwork index this plugin already uses (0-81). Its Item
///   column points at the real Item row, whose Name is in the client language.
///   A candidate row is only accepted when LevelReq / CraftingTime / Value and
///   the full material list (item IDs + amounts, ignoring the sheet's empty
///   unused material slots) all match this plugin's
///   hardcoded data, so an off-by-one row (the sheet may be 0- or 1-based)
///   cannot silently give the wrong name. Candidates tried: index, index-1,
///   index+1.
/// - Materials: Materials.cs already stores the real FFXIV Item ID, so the
///   Item sheet is looked up directly by that ID.
///
/// Resolution is lazy (first use) and cached, because Plugin.DataManager is
/// not guaranteed to be ready during static construction. Any failure
/// (DataManager not ready, sheet missing, row not found / not verified,
/// empty name, exception) falls back to the hardcoded English name and never
/// crashes. A fallback caused by DataManager not being ready is NOT cached,
/// so a later call retries; a verified "no match" IS cached.
/// </summary>
internal static class GameDataNames
{
    private static readonly Dictionary<uint, string> CraftworkNameCache = new();
    private static readonly Dictionary<uint, string> ItemNameCache = new();
    private static readonly object CacheLock = new();

    public static string GetCraftworkName(uint workshopIndex, int minLevel, int hours, int baseValue, Materials[] materials, string fallbackEnglish)
    {
        if (workshopIndex == 0)
            return fallbackEnglish;

        lock (CacheLock)
        {
            if (CraftworkNameCache.TryGetValue(workshopIndex, out var cached))
                return cached;
        }

        string? resolved = null;
        bool dataManagerReady = false;
        try
        {
            var dataManager = Plugin.DataManager;
            if (dataManager != null)
            {
                dataManagerReady = true;
                var sheet = dataManager.GetExcelSheet<Lumina.Excel.Sheets.MJICraftworksObject>();
                if (sheet != null)
                {
                    uint[] candidates = workshopIndex == 0
                        ? new uint[] { 0 }
                        : new uint[] { workshopIndex, workshopIndex - 1, workshopIndex + 1 };
                    foreach (var rowId in candidates)
                    {
                        var row = sheet.GetRowOrDefault(rowId);
                        if (row == null) continue;
                        if (!RowMatches(row.Value, minLevel, hours, baseValue, materials)) continue;
                        var item = row.Value.Item.ValueNullable;
                        if (item == null) continue;
                        var name = item.Value.Name.ExtractText();
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            resolved = name.Trim();
                            break;
                        }
                    }
                }
            }
        }
        catch
        {
            // Any game-data failure falls through to the English fallback.
            resolved = null;
        }

        if (resolved != null)
        {
            lock (CacheLock) { CraftworkNameCache[workshopIndex] = resolved; }
            return resolved;
        }

        if (dataManagerReady)
        {
            lock (CacheLock) { CraftworkNameCache[workshopIndex] = fallbackEnglish; }
        }
        return fallbackEnglish;
    }

    public static string GetItemName(uint itemId, string fallbackEnglish)
    {
        if (itemId == 0)
            return fallbackEnglish;

        lock (CacheLock)
        {
            if (ItemNameCache.TryGetValue(itemId, out var cached))
                return cached;
        }

        string? resolved = null;
        bool dataManagerReady = false;
        try
        {
            var dataManager = Plugin.DataManager;
            if (dataManager != null)
            {
                dataManagerReady = true;
                var sheet = dataManager.GetExcelSheet<Lumina.Excel.Sheets.Item>();
                var row = sheet?.GetRowOrDefault(itemId);
                if (row != null)
                {
                    var name = row.Value.Name.ExtractText();
                    if (!string.IsNullOrWhiteSpace(name))
                        resolved = name.Trim();
                }
            }
        }
        catch
        {
            resolved = null;
        }

        if (resolved != null)
        {
            lock (CacheLock) { ItemNameCache[itemId] = resolved; }
            return resolved;
        }

        if (dataManagerReady)
        {
            lock (CacheLock) { ItemNameCache[itemId] = fallbackEnglish; }
        }
        return fallbackEnglish;
    }

    private static bool RowMatches(Lumina.Excel.Sheets.MJICraftworksObject row, int minLevel, int hours, int baseValue, Materials[] expectedMaterials)
    {
        if (row.LevelReq != minLevel) return false;
        if (row.CraftingTime != hours) return false;
        if (row.Value != baseValue) return false;

        // Full material fingerprint: same items with same amounts (order-free,
        // so a different column order in the sheet cannot cause a mismatch).
        //
        // Verified against the API 13 Lumina.Excel.dll: MJICraftworksObject
        // .Material is a fixed-length Collection<RowRef<MJIItemPouch>> (4
        // slots) with a parallel Collection<ushort> Amount. Unused slots are
        // empty refs (ValueNullable == null / Item RowId 0) with Amount 0.
        // They must be SKIPPED, not counted: the old code added every slot
        // to `actual` and then required actual.Count == expected count, so
        // every 2- or 3-material craftwork failed verification and fell back
        // to English, while only 4-material ones resolved (exactly what the
        // in-game screenshots showed).
        var actual = new List<(uint ItemId, ushort Amount)>();
        int index = 0;
        foreach (var materialRef in row.Material)
        {
            ushort amount = index < row.Amount.Count ? row.Amount[index] : (ushort)0;
            index++;
            var pouch = materialRef.ValueNullable;
            if (pouch == null) continue;                    // empty slot
            if (pouch.Value.Item.RowId == 0) continue;      // empty slot
            if (amount == 0) continue;                      // empty slot
            actual.Add((pouch.Value.Item.RowId, amount));
        }
        if (actual.Count != expectedMaterials.Length) return false;

        var expected = expectedMaterials
            .Select(m => ((uint)m.Material.Id, (ushort)m.Count))
            .OrderBy(x => x.Item1)
            .ThenBy(x => x.Item2)
            .ToList();
        actual.Sort();
        return actual.SequenceEqual(expected);
    }
}
