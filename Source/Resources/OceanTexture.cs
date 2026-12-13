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
    private static Texture original;
    private static Shader originalOcean;
    private static Shader originalBackground;

    static OceanTexture()
    {
        Apply();
    }

    internal static void Apply()
    {
        if (Murky == null)
            return;

        var ocean = BiomeDefOf.Ocean.DrawMaterial;
        var background = WorldMaterials.UngeneratedPlanetParts;
        if (MapVisualsMod.Settings.murkyOceans)
        {
            if (originalOcean != null)
                return;

            if (!ShaderRegistry.TryResolve("FCP_MurkyOcean", out _) ||
                !ShaderRegistry.TryResolve("FCP_DeepOcean", out _))
            {
                Log.WarningOnce("[FCP Map Visuals] Ocean shaders unavailable. Keeping vanilla water.", 165037422);
                return;
            }

            original = ocean.mainTexture;
            originalOcean = ocean.shader;
            originalBackground = background.shader;
            ocean.shader = FCPMapVisualsDefOf.FCP_MurkyOcean.Shader;
            ocean.mainTexture = Murky;
            background.shader = FCPMapVisualsDefOf.FCP_DeepOcean.Shader;
        }
        else if (originalOcean != null)
        {
            if (ocean.shader == FCPMapVisualsDefOf.FCP_MurkyOcean.Shader)
                ocean.shader = originalOcean;
            if (ocean.mainTexture == Murky)
                ocean.mainTexture = original;
            if (background.shader == FCPMapVisualsDefOf.FCP_DeepOcean.Shader)
                background.shader = originalBackground;
            originalOcean = null;
        }
    }
}
