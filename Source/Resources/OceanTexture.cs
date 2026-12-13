using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using ShaderRegistry = Waylith.Rendering.ShaderRegistry;

namespace FCP.MapVisuals;

[StaticConstructorOnStartup]
internal static class OceanTexture
{
    private static readonly Texture2D Murky = ContentFinder<Texture2D>.Get("FCPMapVisuals/MurkyOcean");
    private static readonly int SoftOcean = Shader.PropertyToID("_FCPSoftOcean");
    private static OceanStyle applied = OceanStyle.Disabled;
    private static Texture original;
    private static Shader originalOcean;
    private static Shader originalBackground;

    static OceanTexture()
    {
        Apply();
    }

    internal static void Apply()
    {
        OceanStyle style = MapVisualsMod.Settings.oceanStyle;
        if (style == OceanStyle.Soft && (!WorldRendererUtility.WorldSelected || PlanetLayer.Selected?.IsRootSurface != true))
            style = OceanStyle.Disabled;
        if (style == applied)
            return;

        var ocean = BiomeDefOf.Ocean.DrawMaterial;
        var background = WorldMaterials.UngeneratedPlanetParts;
        if (style == OceanStyle.Disabled)
        {
            if (ocean.shader == FCPMapVisualsDefOf.FCP_MurkyOcean.Shader)
                ocean.shader = originalOcean;
            if (ocean.mainTexture == Murky)
                ocean.mainTexture = original;
            if (background.shader == FCPMapVisualsDefOf.FCP_DeepOcean.Shader)
                background.shader = originalBackground;
            applied = style;
            return;
        }

        if (applied == OceanStyle.Disabled)
        {
            if (Murky == null || !ShaderRegistry.TryResolve("FCP_MurkyOcean", out _) ||
                !ShaderRegistry.TryResolve("FCP_DeepOcean", out _))
            {
                Log.WarningOnce("[FCP Map Visuals] Ocean assets unavailable. Keeping vanilla water.", 165037422);
                return;
            }

            original = ocean.mainTexture;
            originalOcean = ocean.shader;
            originalBackground = background.shader;
            ocean.shader = FCPMapVisualsDefOf.FCP_MurkyOcean.Shader;
            background.shader = FCPMapVisualsDefOf.FCP_DeepOcean.Shader;
        }

        ocean.mainTexture = style == OceanStyle.Murky ? Murky : original;
        float soft = style == OceanStyle.Soft ? 1f : 0f;
        ocean.SetFloat(SoftOcean, soft);
        background.SetFloat(SoftOcean, soft);
        applied = style;
    }
}

// The surface is still drawn from orbit. Switch its materials before the layers draw.
[HarmonyPatch(typeof(WorldRendererUtility), nameof(WorldRendererUtility.UpdateGlobalShadersParams))]
internal static class WorldRendererUtility_UpdateGlobalShadersParams_Patch
{
    private static void Postfix()
    {
        if (MapVisualsMod.Settings.oceanStyle == OceanStyle.Soft)
            OceanTexture.Apply();
    }
}
