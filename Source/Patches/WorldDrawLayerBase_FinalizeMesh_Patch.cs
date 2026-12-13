using HarmonyLib;
using RimWorld.Planet;
using Verse;
using Waylith.Rendering;

namespace FCP.MapVisuals;

[HarmonyPatch(typeof(WorldDrawLayerBase), "FinalizeMesh")]
internal static class WorldDrawLayerBase_FinalizeMesh_Patch
{
    // Both layers create and retain their own materials inside Regenerate's iterator.
    private static void Postfix(WorldDrawLayerBase __instance, List<LayerSubMesh> ___subMeshes)
    {
        if (__instance is not (WorldDrawLayer_Clouds or WorldDrawLayer_Glow) ||
            !((WorldDrawLayer)__instance).planetLayer.IsRootSurface)
            return;

        bool clouds = __instance is WorldDrawLayer_Clouds;
        var vanilla = clouds ? WorldMaterials.Clouds.shader : ShaderDatabase.PlanetGlow;
        var effect = clouds ? FCPMapVisualsDefOf.FCP_Clouds : FCPMapVisualsDefOf.FCP_PlanetGlow;
        if (effect == null || !ShaderRegistry.TryResolve(effect.defName, out _))
        {
            Log.WarningOnce("[FCP Map Visuals] Atmospheric shader unavailable. Keeping vanilla rendering.", 165037423);
            return;
        }

        bool enabled = MapVisualsMod.Settings.atmosphericEffects;
        foreach (var mesh in ___subMeshes)
        {
            var material = mesh.material;
            if (material.shader == (enabled ? vanilla : effect.Shader))
                material.shader = enabled ? effect.Shader : vanilla;
        }
    }
}
