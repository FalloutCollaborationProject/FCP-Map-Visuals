using FCP.MapVisuals.Resources;
using HarmonyLib;
using RimWorld.Planet;
using TMPro;
using Verse;
using Waylith.Rendering;
using Material = UnityEngine.Material;

namespace FCP.MapVisuals.Patches;

[HarmonyPatch(typeof(WorldFeatureTextMesh_TextMeshPro))]
internal static class WorldFeatureTextMesh_Init_Patch
{
    // LegacyFolderName strips the native display name, e.g. "French (Français)".
    private static bool SupportsAnton => LanguageDatabase.activeLanguage?.LegacyFolderName is
            "Catalan" or "Czech" or "Danish" or "Dutch" or "English" or "Estonian" or
            "Finnish" or "French" or "German" or "Hungarian" or "Italian" or "Norwegian" or
            "Polish" or "Portuguese" or "PortugueseBrazilian" or "Romanian" or "Slovak" or
            "Spanish" or "SpanishLatin" or "Swedish" or "Turkish" or "Vietnamese";

    [HarmonyPostfix]
    [HarmonyPatch(nameof(WorldFeatureTextMesh_TextMeshPro.Init))]
    private static void ApplyFont(TextMeshPro ___textMesh)
    {
        if (MapVisualsMod.Settings.style != WorldLabelStyle.Disabled && SupportsAnton && WorldFeatureFont.Anton != null)
            ___textMesh.font = WorldFeatureFont.Anton;
    }

    // Waylith creates the instance material during the first ForceMeshUpdate.
    [HarmonyPostfix]
    [HarmonyPatch(nameof(WorldFeatureTextMesh_TextMeshPro.WrapAroundPlanetSurface))]
    private static void ApplyOutline(TextMeshPro ___textMesh)
    {
        if (MapVisualsMod.Settings.style != WorldLabelStyle.Outlined || !SupportsAnton ||
            WorldFeatureFont.Anton == null || ___textMesh.font != WorldFeatureFont.Anton)
            return;

        const string name = nameof(FCPMapVisualsDefOf.FCP_OutlinedWorldText);
        Material material = ___textMesh.fontMaterial;
        if (material == null || material.shader?.name == name)
            return;
        
        if (FCPMapVisualsDefOf.FCP_OutlinedWorldText == null || !ShaderRegistry.TryResolve(name, out _))
        {
            Log.WarningOnce("[FCP Map Visuals] Outline shader unavailable. Using classic lettering.", 165037421);
            return;
        }

        material.shader = FCPMapVisualsDefOf.FCP_OutlinedWorldText.Shader;
    }
}
