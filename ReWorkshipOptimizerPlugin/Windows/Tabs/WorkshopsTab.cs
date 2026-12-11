using Dalamud.Bindings.ImGui;
using System;
using System.Linq;
using ReWorkshipOptimizerPlugin.Data;
using ReWorkshipOptimizerPlugin.Optimizer;
using ReWorkshipOptimizerPlugin.Windows.Utils;

namespace ReWorkshipOptimizerPlugin.Windows.Tabs;

internal class WorkshopsTab : ITab, IUIDataSourceListener
{
    private readonly UIDataSource uiDataSource;
    private readonly CommonInterfaceElements ifData;
    private readonly IItemSetsCache[] itemSetsCaches;
    private readonly Optimizer.Optimizer?[,] optimizers;

    public WorkshopsTab(UIDataSource uiDataSource, CommonInterfaceElements ifData, IItemSetsCache[] itemSetsCaches)
    {
        this.uiDataSource = uiDataSource;
        this.ifData = ifData;
        this.itemSetsCaches = itemSetsCaches;
        this.optimizers = new Optimizer.Optimizer?[Constants.MaxSeasons, Constants.MaxCycles];

        uiDataSource.AddListener(this);
    }

    public void OnDataChange(int cycle)
    {
        for (var i = cycle; i < Constants.MaxCycles; i++)
        {
            this.optimizers[Constants.CurrentSeason, i] = null;
        }
    }

    public void OnOptimizationParameterChange()
    {
        OnDataChange(0);
        for (var i = 0; i < Constants.MaxCycles; i++)
        {
            this.optimizers[Constants.PreviousSeason, i] = null;
        }
    }

    public void OnOpen() { }

    public void Draw()
    {
        ifData.DrawBasicControls();
        var cycle = ifData.Cycle;
        var startGroove = ifData.GetStartGroove();
        string formatPattern(Item i)
        {
            var (pattern, some) = i.FindPattern(cycle);
            return some ? pattern?.Name ?? "*" : "?";
        }

        ImGui.SameLine();
        ifData.DrawFilteringControls();
        ImGui.Spacing();

        var itemCache = ifData.IsCurrentSeason() ? uiDataSource.CurrentItemCache : uiDataSource.PreviousItemCache;
        var producedItems = ifData.IsCurrentSeason() ? uiDataSource.DataSource.CurrentProducedItems : uiDataSource.DataSource.PreviousProducedItems;
        var disabled = ifData.IsPreviousSeason();
        var optimizer = optimizers[ifData.Season, cycle];
        if (optimizer == null)
        {
            var options = ifData.CreateOptimizerOptions();
            optimizers[ifData.Season, cycle] = optimizer = new Optimizer.Optimizer(itemCache, cycle, startGroove, options);

        }
        var cWorkshopsItemSets = itemSetsCaches[ifData.Season].CachedWorkshopsItemSets[cycle];
        var progress = 0.0;
        if (cWorkshopsItemSets == null)
        {
            (cWorkshopsItemSets, progress) = optimizer.GenerateAllWorkshops();
            itemSetsCaches[ifData.Season].CachedWorkshopsItemSets[cycle] = cWorkshopsItemSets;
        }
        if (cWorkshopsItemSets == null)
        {
            var adjProgress = Math.Floor(progress * 20) * 5;
            ImGui.Text($"計算中，請稍候... {adjProgress:F0}%%");
        } else if (ImGui.BeginTable("Workshop Combinations", 6, ImGuiTableFlags.ScrollX | ImGuiTableFlags.ScrollY | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.Reorderable | ImGuiTableFlags.Hideable))
        {
            ImGui.TableSetupColumn("物品", ImGuiTableColumnFlags.WidthFixed, 400);
            ImGui.TableSetupColumn("模式", ImGuiTableColumnFlags.WidthFixed, 150);
            ImGui.TableSetupColumn("工時", ImGuiTableColumnFlags.WidthFixed, 100);
            ImGui.TableSetupColumn("總計", ImGuiTableColumnFlags.WidthFixed, 100);
            ImGui.TableSetupColumn("凹槽", ImGuiTableColumnFlags.WidthFixed, 100);
            ImGui.TableSetupColumn("設定", ImGuiTableColumnFlags.WidthFixed, 120);
            ImGui.TableHeadersRow();

            var top = ifData.Top;
            foreach (var workshopsItemSets in cWorkshopsItemSets)
            {
                if (top-- == 0) { break; }

                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                for (var w = 0; w < Constants.MaxWorkshops; w++)
                {
                    ImGui.Text(string.Join("/", workshopsItemSets.ItemSets[w].Items.Select(i => i.Name)));
                }
                ImGui.TableNextColumn();
                for (var w = 0; w < Constants.MaxWorkshops; w++)
                {
                    ImGui.Text(string.Join("/", workshopsItemSets.ItemSets[w].Items.Select(i => formatPattern(i))));
                }
                ImGui.TableNextColumn();
                for (var w = 0; w < Constants.MaxWorkshops; w++)
                {
                    ImGui.Text(string.Join("/", workshopsItemSets.ItemSets[w].Items.Select(i => i.Hours)));
                }
                ImGui.TableNextColumn();
                ImGui.Text("");
                ImGui.Text(string.Format("{0:F2}", workshopsItemSets.EffectiveValue));
                ImGui.TableNextColumn();
                ImGui.Text("");
                ImGui.Text(string.Format("凹槽：{0} -> {1}", startGroove, workshopsItemSets.EndGroove));
                ImGui.TableNextColumn();
                ImGui.Text("");
                if (ifData.RestCycles[cycle])
                {
                    ImGui.Text("休息中");
                }
                else
                {
                    if (disabled) { ImGui.BeginDisabled(); }
                    if (ImGui.Button($"*###WC-*-{top}"))
                    {
                        for (var w = 0; w < Constants.MaxWorkshops; w++)
                        {
                            var itemSet = workshopsItemSets.ItemSets[w];
                            for (var s = 0; s < Constants.MaxSteps; s++)
                            {
                                producedItems[cycle, w, s] = (s < itemSet.Items.Length) ? (int)itemSet.Items[s].Id : -1;
                            }
                        }
                        uiDataSource.DataChanged(cycle + 1);
                    }
                    if (disabled) { ImGui.EndDisabled(); }
                }
            }
            ImGui.EndTable();
        }
    }
}
