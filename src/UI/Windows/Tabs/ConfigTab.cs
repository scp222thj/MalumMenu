using MalumMenu.UI.Elements;
using MalumMenu.UI.Utilities.Structures;
using UnityEngine;

using static MalumMenu.Utilities.Assets;

namespace MalumMenu.UI.Windows.Tabs;

public class ConfigTab : ITab
{
    public string name => "Config";
    public Texture2D icon => TabIcons.Config;

    public void Draw()
    {
        GUILayout.BeginVertical(GUILayout.Width(MenuUI.windowWidth * 0.425f));

        DrawGeneral();

        GUILayout.EndVertical();
    }

    private void DrawGeneral()
    {
        CheatToggles.openConfig = GUILayout.Toggle(CheatToggles.openConfig, " Open Config");

        CheatToggles.reloadConfig = GUILayout.Toggle(CheatToggles.reloadConfig, " Reload Config");

        CheatToggles.saveProfile = GUILayout.Toggle(CheatToggles.saveProfile, " Save to Profile");

        CheatToggles.loadProfile = GUILayout.Toggle(CheatToggles.loadProfile, " Load from Profile");
    }
}
