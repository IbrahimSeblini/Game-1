using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The hero's pictures (the owner's own ship, seen from above): its engine loop, and its half and fully banked loops.
    /// The left bank is drawn; the right bank is that art mirrored here (the ship is symmetrical). Also adds the
    /// components that animate it and keep its outline on the current frame.
    /// </summary>
    internal static class HeroArt
    {
        internal const string Folder = "Assets/_Project/Art/Sprites/Hero";
        const string OutlineFolder = "Sprites/Hero";
        // The frames are 160 px with the tail wing below the hull: the pivot is the hull's centre (80, 90 from the
        // bottom left), so the hitbox, guns and glows stay where they were before the tail was added.
        static readonly Vector2 Pivot = new(0.5f, 0.5625f);

        internal sealed class Frames
        {
            public Sprite[] level, halfLeft, fullLeft, halfRight, fullRight;
            public Sprite Still => level[0];
            public Sprite[] All => level.Concat(halfLeft).Concat(fullLeft).Concat(halfRight).Concat(fullRight).ToArray();
        }

        internal static string StillPath => $"{Folder}/hero_level_00.png";

        internal static Frames Load() => new()
        {
            level = Loop("hero_level"),
            halfLeft = Loop("hero_half_left"),
            fullLeft = Loop("hero_full_left"),
            halfRight = Mirrored("hero_half_left", "hero_half_right"),
            fullRight = Mirrored("hero_full_left", "hero_full_right"),
        };

        internal static HeroAnimationConfig Config() => LevelBuilder.Data<HeroAnimationConfig>("HeroAnimation", c =>
        {
            c.framesPerSecond = 12f; c.halfBankAt = 0.25f; c.fullBankAt = 0.7f;
        });

        /// <summary>
        /// Animates <paramref name="body"/> with the hero's loops and gives it an outline that follows the frame shown.
        /// Banking needs <paramref name="bank"/>; without it only the level loop plays.
        /// </summary>
        internal static SpriteRenderer Animate(GameObject owner, SpriteRenderer body, Frames frames, ShipBank bank,
            int outlineOrder, Color outlineColor)
        {
            Sprite[] all = frames.All;
            Sprite[] outlines = all.Select(s => ProceduralArt.Outline(s, folder: OutlineFolder)).ToArray();
            SpriteRenderer outline = LevelBuilder.AddSprite(LevelBuilder.Child(body.gameObject, "Outline"), outlines[0],
                outlineOrder);
            outline.color = outlineColor;
            LevelBuilder.Set(outline.gameObject.AddComponent<OutlineFrames>(), ("source", body), ("frames", all),
                ("outlines", outlines));
            LevelBuilder.Set(owner.AddComponent<HeroFrames>(), ("config", Config()), ("bank", bank), ("body", body),
                ("level", frames.level), ("halfLeft", frames.halfLeft), ("fullLeft", frames.fullLeft),
                ("halfRight", frames.halfRight), ("fullRight", frames.fullRight));
            return outline;
        }

        /// <summary>Plays the engine loop on a menu picture of the hero.</summary>
        internal static void AnimateUi(UnityEngine.UI.Image picture) =>
            LevelBuilder.Set(picture.gameObject.AddComponent<UiFrameLoop>(), ("config", Config()),
                ("frames", Loop("hero_level")));

        static Sprite[] Loop(string name)
        {
            string[] paths = Directory.GetFiles(Folder, name + "_??.png").Select(p => p.Replace('\\', '/'))
                .OrderBy(p => p).ToArray();
            if (paths.Length == 0) throw new FileNotFoundException("Missing hero frames: " + name);
            return paths.Select(p => ProceduralArt.Load(p, pivot: Pivot)).ToArray();
        }

        /// <summary>Writes each frame of <paramref name="from"/> flipped left to right as <paramref name="to"/>.</summary>
        static Sprite[] Mirrored(string from, string to)
        {
            Sprite[] source = Loop(from);
            var result = new Sprite[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                var texture = new Texture2D(2, 2);
                texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(source[i])));
                int w = texture.width, h = texture.height;
                Color32[] pixels = texture.GetPixels32(), flipped = new Color32[pixels.Length];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        flipped[y * w + (w - 1 - x)] = pixels[y * w + x];
                texture.Reinitialize(w, h, TextureFormat.RGBA32, false);
                texture.SetPixels32(flipped);
                string path = $"{Folder}/{to}_{i:00}.png";
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                result[i] = ProceduralArt.Load(path, pivot: Pivot);
            }
            return result;
        }
    }
}
