using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Makes the pieces a picture breaks into (bosses in the levels, the throne world in the ending).</summary>
    internal static class ShatterKit
    {
        /// <summary>How every felled boss breaks apart (owner, 12e: all the bosses).</summary>
        internal static ShatterConfig BossConfig() => LevelBuilder.Data<ShatterConfig>("BossShatter", c =>
        {
            c.piecesPerArea = 1.1f; c.minPieces = 3; c.maxPieces = 42; c.minPixels = 20;
            c.holdTime = 1.4f; c.crackOpen = 0.12f; c.shake = 0.08f;
            c.minSpeed = 2.5f; c.maxSpeed = 8f; c.drag = 0.7f; c.maxSpin = 300f; c.flyTime = 2.6f; c.fadeFrom = 0.55f;
            c.heatSize = 1.1f; c.popShare = 0.3f; c.popScale = 1.3f; c.prewarm = 260;
        });

        /// <summary>A sprite material that adds light (Game/Sprite-Additive): glows, cracks, shock rings.</summary>
        internal static Material Additive()
        {
            const string path = LevelBuilder.Root + "/Materials/SpriteAdditive.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Game/Sprite-Additive")) { name = "SpriteAdditive" };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        /// <summary>One piece: its bit of picture, of outline, and a fire glow behind them.</summary>
        internal static ShatterPiece PiecePrefab()
        {
            var go = new GameObject("ShatterPiece");
            SpriteRenderer body = LevelBuilder.AddSprite(go, null, 0);
            SpriteRenderer outline = LevelBuilder.AddSprite(LevelBuilder.Child(go, "Outline"), null, 0);
            // A soft round glow: the stepped pixel glow showed as hard orange discs behind big pieces.
            Sprite fire = ProceduralArt.SoftGlow("glow_heat", LevelBuilder.Hex("#FF5A1E"));
            SpriteRenderer heat = LevelBuilder.AddSprite(LevelBuilder.Child(go, "Heat"), fire, 0);
            // Added light: the cracks between the pieces shine.
            heat.sharedMaterial = Additive();
            var piece = go.AddComponent<ShatterPiece>();
            LevelBuilder.Set(piece, ("body", body), ("outline", outline), ("heat", heat));
            return LevelBuilder.SavePrefab(go, "ShatterPiece").GetComponent<ShatterPiece>();
        }

        internal static Shatter Make(ShatterConfig config, Pools pools, SpriteAnimation pop)
        {
            var shatter = new GameObject("Shatter").AddComponent<Shatter>();
            LevelBuilder.Set(shatter, ("config", config), ("piecePrefab", PiecePrefab()), ("pools", pools), ("pop", pop));
            return shatter;
        }
    }
}
