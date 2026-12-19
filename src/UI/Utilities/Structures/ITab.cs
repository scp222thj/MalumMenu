using UnityEngine;

namespace MalumMenu.UI.Utilities.Structures;

public interface ITab
{
    string name { get; }
    Texture2D icon { get; }
    void Draw();
}
