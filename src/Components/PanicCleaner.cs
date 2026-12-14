using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MalumMenu;

public class PanicCleaner : MonoBehaviour
{
    // Creates a PanicCleaner to unpatch Harmony
    public static void Create()
    {
        ClassInjector.RegisterTypeInIl2Cpp<PanicCleaner>();
        var go = new GameObject("MalumMenu_PanicCleaner");
        go.hideFlags = HideFlags.HideAndDontSave;
        go.AddComponent<PanicCleaner>();
    }

    // Unpatching Harmony in handled in the next frame after creation
    // This allows some patches to run for a last time and finish properly
    private void LateUpdate()
    {
        try { Harmony.UnpatchID(MalumMenu.Id); } catch { }
        Destroy(gameObject);
    }
}
