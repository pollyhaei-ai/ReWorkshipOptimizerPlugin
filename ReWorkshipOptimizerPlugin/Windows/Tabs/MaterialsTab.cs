using Dalamud.Bindings.ImGui;
using ReWorkshipOptimizerPlugin.Data;
using ReWorkshipOptimizerPlugin.Utils;

namespace ReWorkshipOptimizerPlugin.Windows.Tabs;

internal class MaterialsTab : ITab
{
    public void OnOpen() { }

    public void Draw()
    {
        if (ImGui.BeginTable("Materials", 2, ImGuiTableFlags.ScrollX | ImGuiTableFlags.RowBg | ImGuiTableFlags.ScrollY | ImGuiTableFlags.Resizable | ImGuiTableFlags.Reorderable | ImGuiTableFlags.Hideable))
        {
            ImGui.TableSetupColumn("編號");
            ImGui.TableSetupColumn("數量");
            ImGui.TableHeadersRow();

            for (var i = 0; i < Material.MaxMaterials; i++)
            {
                var material = Material.GetMaterialByIndex(i);
                if (material == null) continue;

                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.Text($"{material.Name}");
                ImGui.TableNextColumn();
                ImGui.Text($"{InventoryProvider.GetItemCount(material)}");
            }
            ImGui.EndTable();
        }
    }
}
