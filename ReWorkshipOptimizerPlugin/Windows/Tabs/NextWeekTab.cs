using Dalamud.Bindings.ImGui;
using System;
using System.Collections.Generic;
using System.Linq;
using ReWorkshipOptimizerPlugin.Data;
using ReWorkshipOptimizerPlugin.Optimizer;
using ReWorkshipOptimizerPlugin.Windows.Utils;

namespace ReWorkshipOptimizerPlugin.Windows.Tabs;

internal class NextWeekTab : ITab
{
    private readonly UIDataSource data;

    public NextWeekTab(UIDataSource uiDataSource)
    {
        this.data = uiDataSource;
    }

    public void OnOpen() { }

    public void Draw()
    {
        ImGui.Spacing();
        if (ImGui.BeginTable("Next Week's Items", 4, ImGuiTableFlags.ScrollX | ImGuiTableFlags.ScrollY | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.Reorderable | ImGuiTableFlags.Hideable))
        {
            ImGui.TableSetupColumn("物品");
            ImGui.TableSetupColumn("下週人氣");
            ImGui.TableSetupColumn("穀倉物品");
            ImGui.TableSetupColumn("穀倉任務");
            ImGui.TableHeadersRow();

            var gItems = new List<Tuple<GranaryItemData, Item>>();
            foreach (var gItem in GranaryItemData.Items)
            {
                gItems.Add(new Tuple<GranaryItemData, Item>(gItem, data.CurrentItemCache[ItemStaticData.Get(gItem.Id)]));
            }

            foreach (var i in gItems.OrderBy(o => o.Item2.NextPopularity))
            {
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.Text(i.Item2.Name);
                ImGui.TableNextColumn();
                ImGui.Text(PopularityUtils.ToDisplayString(i.Item2.NextPopularity));
                ImGui.TableNextColumn();
                ImGui.Text(i.Item1.DisplayComponent);
                ImGui.TableNextColumn();
                ImGui.Text(i.Item1.Mission);
            }
            ImGui.EndTable();
        }
    }

}
