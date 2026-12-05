using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Game.EditorTools
{
    /// <summary>
    /// The interface fonts as sharp text (signed distance field font assets): smooth edges at any size and a soft dark
    /// edge drawn outside the letters, so text reads over the action without thinning. Made once from the .ttf files;
    /// the edge is set again on every build.
    /// </summary>
    internal static class UiFonts
    {
        const string Folder = "Assets/_Project/Art/Fonts";
        // Every character the game writes: printable ASCII (checked in the scripts and data).
        const string Characters = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~";
        const int SamplingSize = 90, Padding = 10, AtlasSize = 1024;

        // The soft edge: a dark shadow grown out of each letter, nudged down-right.
        static readonly Color EdgeColor = new(0f, 0f, 0.02f, 0.8f);
        const float EdgeGrowth = 0.35f, EdgeSoftness = 0.35f, EdgeOffset = 0.45f;

        public static TMP_FontAsset Load(string fontName)
        {
            string path = $"{Folder}/{fontName} SDF.asset";
            var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path) ?? Create(fontName, path);
            SetEdge(asset.material);
            EditorUtility.SetDirty(asset.material);
            return asset;
        }

        static TMP_FontAsset Create(string fontName, string path)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>($"{Folder}/{fontName}.ttf");
            if (font == null) throw new FileNotFoundException("Missing font: " + fontName);

            TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(font, SamplingSize, Padding, GlyphRenderMode.SDFAA,
                AtlasSize, AtlasSize, AtlasPopulationMode.Dynamic, enableMultiAtlasSupport: false);
            if (!asset.TryAddCharacters(Characters, out string missing))
                throw new IOException($"{fontName}: characters missing from the atlas: {missing}");
            // Every character is in: the atlas never changes again, in the Editor or the game.
            asset.atlasPopulationMode = AtlasPopulationMode.Static;
            asset.name = $"{fontName} SDF";

            AssetDatabase.CreateAsset(asset, path);
            Texture2D atlas = asset.atlasTexture;
            atlas.name = $"{fontName} SDF Atlas";
            AssetDatabase.AddObjectToAsset(atlas, asset);
            asset.material.name = $"{fontName} SDF Material";
            AssetDatabase.AddObjectToAsset(asset.material, asset);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        }

        static void SetEdge(Material material)
        {
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor("_UnderlayColor", EdgeColor);
            material.SetFloat("_UnderlayOffsetX", EdgeOffset);
            material.SetFloat("_UnderlayOffsetY", -EdgeOffset);
            material.SetFloat("_UnderlayDilate", EdgeGrowth);
            material.SetFloat("_UnderlaySoftness", EdgeSoftness);
        }
    }
}
