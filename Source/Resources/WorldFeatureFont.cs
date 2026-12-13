using HarmonyLib;
using TMPro;
using UnityEngine;
using Verse;

namespace FCP.MapVisuals.Resources;

internal static class WorldFeatureFont
{
    internal static readonly TMP_FontAsset Anton;

    static WorldFeatureFont()
    {
        try
        {
            // Register on the main thread before Waylith bakes the first world labels.
            var path = Path.Combine(MapVisualsMod.RootDir, "Common", "Fonts", "Anton", "Anton-Regular.ttf");
            var data = File.ReadAllBytes(path);
            var font = new Font("FCP Anton");
            var setFontData = AccessTools.MethodDelegate<Action<Font, byte[], float, int>>(
                AccessTools.Method(typeof(Font), "SetFontData"));
            setFontData(font, data, 32f, 0);

            // CreateFontAsset triggers registration. Indices 0-2 are Waylith's built-in fonts.
            var asset = TMP_FontAsset.CreateFontAsset(font);
            var index = AccessTools.FieldRefAccess<TMP_FontAsset, int>("fontIndex")(asset);
            if (index < 3)
                throw new InvalidOperationException($"Waylith returned font index {index}.");

            Anton = asset;
        }
        catch (Exception ex)
        {
            Log.Warning($"[FCP Map Visuals] Could not load Anton for world features. Keeping the vanilla font. {ex}");
        }
    }
}