using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The wingman squads (owner, 2026-12-11): their data (the catalog, each squad and its settings) and their craft in
    /// the level. Prices and balance are written only when an asset is first made; names, texts and pictures are
    /// refreshed on every build.
    /// </summary>
    internal static class SquadKits
    {
        const string ArtFolder = LevelBuilder.Root + "/Art/Sprites/Wingmen";
        static readonly Color ShellCore = new(1f, 0.96f, 0.8f), ShellBody = new(1f, 0.68f, 0.22f),
            ShellRim = new(0.42f, 0.16f, 0.04f);

        internal sealed class Set
        {
            public SquadCatalog catalog;
            public SquadDefinition escort, gunship, shield, bomber;
            public GunshipConfig gunshipConfig;
            public ShieldDroneConfig shieldConfig;
            public BomberConfig bomberConfig;
        }

        /// <summary>What the level gives the squads.</summary>
        internal sealed class Level
        {
            public GameObject player;
            public Pools pools;
            public PlayerHealth health;
            public EnemySpawner spawner;
            public SpriteAnimation explosion;
            public WingmanConfig escortConfig;
        }

        static T Data<T>(string name, System.Action<T> init) where T : ScriptableObject
        {
            if (!AssetDatabase.IsValidFolder(LevelBuilder.Root + "/Data/Wingmen"))
                AssetDatabase.CreateFolder(LevelBuilder.Root + "/Data", "Wingmen");
            return LevelBuilder.Data("Wingmen/" + name, init);
        }

        static SquadDefinition Squad(string name, string id, int price, string title, string description, Sprite picture,
            string callout)
        {
            SquadDefinition squad = Data<SquadDefinition>(name, s => s.price = price);
            squad.id = id;
            squad.title = title;
            squad.description = description;
            squad.picture = picture;
            squad.callout = callout;
            EditorUtility.SetDirty(squad);
            return squad;
        }

        internal static Set Build()
        {
            var set = new Set
            {
                escort = Squad("Escort", "escort", 0, "Escort pair",
                    "Two light fighters that fire with you.", ProceduralArt.Load($"{LevelBuilder.Root}/Art/Sprites/wingman.png"), "WINGMEN!"),
                gunship = Squad("Gunships", "gunships", 8000, "Gunships",
                    "Slow, heavy shells that burst on impact.", ProceduralArt.Load($"{ArtFolder}/wingman_gunship.png"),
                    "GUNSHIPS!"),
                shield = Squad("ShieldDrones", "shields", 10000, "Shield drones",
                    "No guns: arcs on each side block shots.",
                    ProceduralArt.Load($"{ArtFolder}/wingman_shield.png"), "SHIELDS UP!"),
                bomber = Squad("Bombers", "bombers", 12000, "Bombers",
                    "Dive into the toughest foe and explode.",
                    ProceduralArt.Load($"{ArtFolder}/wingman_bomber.png"), "BOMBERS!"),
                gunshipConfig = Data<GunshipConfig>("Gunship", _ => { }),
                shieldConfig = Data<ShieldDroneConfig>("ShieldDrone", _ => { }),
                bomberConfig = Data<BomberConfig>("Bomber", _ => { }),
            };
            set.catalog = Data<SquadCatalog>("SquadCatalog", _ => { });
            set.catalog.squads = new[] { set.escort, set.gunship, set.shield, set.bomber };
            EditorUtility.SetDirty(set.catalog);
            return set;
        }

        // ---------------------------------------------------------------- the level

        /// <summary>Every squad's craft, hidden, and the Wingmen on the player that calls in the chosen one.</summary>
        internal static Wingmen Add(Set set, Level level)
        {
            var blast = level.player.AddComponent<AreaBlast>();
            LevelBuilder.Set(blast, ("pools", level.pools), ("explosion", level.explosion),
                ("enemies", (LayerMask)(1 << LevelBuilder.EnemyShip)));

            // The escort: fires straight ahead with the ship.
            Sprite escortArt = set.escort.picture;
            var escort = new WingmanCraft[level.escortConfig.offsets.Length];
            for (int i = 0; i < escort.Length; i++)
            {
                var w = Craft<Wingman>($"Wingman{i + 1}", escortArt, out _, out _);
                LevelBuilder.Set(w, ("config", level.escortConfig), ("pools", level.pools));
                escort[i] = w;
            }

            // Gunships: heavy shells that burst.
            HeavyShell shell = ShellPrefab();
            set.gunshipConfig.shellPrefab = shell;
            EditorUtility.SetDirty(set.gunshipConfig);
            var gunships = new WingmanCraft[set.gunshipConfig.offsets.Length];
            for (int i = 0; i < gunships.Length; i++)
            {
                var g = Craft<GunshipWingman>($"Gunship{i + 1}", set.gunship.picture, out _, out _);
                LevelBuilder.Set(g, ("config", set.gunshipConfig), ("pools", level.pools), ("blast", blast));
                gunships[i] = g;
            }

            // Shield drones: the arc is its own picture, so it can fade, flash and break.
            (Sprite droneBody, Sprite droneArc) = ShieldArt(set.shield.picture);
            var shields = new WingmanCraft[set.shieldConfig.offsets.Length];
            for (int i = 0; i < shields.Length; i++)
            {
                var s = Craft<ShieldWingman>($"ShieldDrone{i + 1}", droneBody, out SpriteRenderer body, out _);
                SpriteRenderer arc = LevelBuilder.AddSprite(LevelBuilder.Child(body.gameObject, "Arc"), droneArc,
                    LevelBuilder.PlayerOrder - 2);
                LevelBuilder.Set(s, ("config", set.shieldConfig), ("visual", body.transform), ("arc", arc));
                shields[i] = s;
            }

            // Bombers: dive, explode, and a new one flies in.
            var bombers = new WingmanCraft[set.bomberConfig.offsets.Length];
            for (int i = 0; i < bombers.Length; i++)
            {
                var b = Craft<BomberWingman>($"Bomber{i + 1}", set.bomber.picture, out _, out GameObject hideable);
                LevelBuilder.Set(b, ("config", set.bomberConfig), ("spawner", level.spawner), ("blast", blast),
                    ("visual", hideable));
                bombers[i] = b;
            }

            var wingmen = level.player.AddComponent<Wingmen>();
            LevelBuilder.Set(wingmen, ("health", level.health));
            var serialized = new SerializedObject(wingmen);
            SerializedProperty list = serialized.FindProperty("squads");
            (SquadDefinition squad, WingmanCraft[] craft, Vector2[] offsets)[] squads =
            {
                (set.escort, escort, level.escortConfig.offsets),
                (set.gunship, gunships, set.gunshipConfig.offsets),
                (set.shield, shields, set.shieldConfig.offsets),
                (set.bomber, bombers, set.bomberConfig.offsets),
            };
            list.arraySize = squads.Length;
            for (int i = 0; i < squads.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("definition").objectReferenceValue = squads[i].squad;
                SerializedProperty craft = entry.FindPropertyRelative("craft");
                craft.arraySize = squads[i].craft.Length;
                for (int c = 0; c < squads[i].craft.Length; c++)
                    craft.GetArrayElementAtIndex(c).objectReferenceValue = squads[i].craft[c];
                SerializedProperty offsets = entry.FindPropertyRelative("offsets");
                offsets.arraySize = squads[i].offsets.Length;
                for (int c = 0; c < squads[i].offsets.Length; c++)
                    offsets.GetArrayElementAtIndex(c).vector2Value = squads[i].offsets[c];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return wingmen;
        }

        /// <summary>
        /// A craft: a hideable Body (picture with its outline, and its shadow on the ground) under the object that flies.
        /// </summary>
        static T Craft<T>(string name, Sprite art, out SpriteRenderer picture, out GameObject hideable) where T : WingmanCraft
        {
            var go = new GameObject(name);
            hideable = LevelBuilder.Child(go, "Body");
            picture = LevelBuilder.AddSprite(LevelBuilder.Child(hideable, "Visual"), art, LevelBuilder.PlayerOrder - 3);
            LevelBuilder.Outline(picture, LevelBuilder.PlayerOrder - 4, LevelBuilder.HeroOutline);
            SpriteRenderer shadow = LevelBuilder.Shadow(hideable, picture);
            LevelBuilder.Set(hideable.AddComponent<DropShadow>(), ("source", picture), ("shadow", shadow));
            var craft = go.AddComponent<T>();
            go.SetActive(false);
            return craft;
        }

        // ---------------------------------------------------------------- art

        /// <summary>A gunship's shell: a glowing amber slug, hotter at the nose.</summary>
        static HeavyShell ShellPrefab()
        {
            Sprite art = ProceduralArt.Paint("shell_gunship", 14, 22, (x, y) =>
            {
                // An egg shape: round nose at the top, tapered tail.
                float halfWidth = 6.2f * Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow((y - 2f) / 9f, 2f)));
                float dx = Mathf.Abs(x);
                if (dx > halfWidth) return Color.clear;
                if (dx > halfWidth - 1.3f) return ShellRim;
                float heat = Mathf.Clamp01((y + 6f) / 14f);
                Color c = Color.Lerp(ShellBody, ShellCore, heat * (1f - dx / Mathf.Max(1f, halfWidth)));
                if (y < -7f) c.a = Mathf.Clamp01((y + 11f) / 4f);
                return c;
            }, "Sprites/Wingmen");
            var go = new GameObject("GunshipShell");
            LevelBuilder.AddSprite(go, art, LevelBuilder.PlayerShotOrder);
            var shell = go.AddComponent<HeavyShell>();
            LevelBuilder.Set(shell, ("enemies", (LayerMask)(1 << LevelBuilder.EnemyShip)));
            return LevelBuilder.SavePrefab(go, "GunshipShell").GetComponent<HeavyShell>();
        }

        /// <summary>
        /// The shield drone's picture split in two: the drone, and the energy arc on its right (outer) side, so the arc
        /// can be faded, flashed and hidden on its own.
        /// </summary>
        static (Sprite body, Sprite arc) ShieldArt(Sprite drone)
        {
            string source = AssetDatabase.GetAssetPath(drone);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(File.ReadAllBytes(source));
            int w = texture.width, h = texture.height;
            Color32[] pixels = texture.GetPixels32();
            var body = new Color32[pixels.Length];
            var arc = new Color32[pixels.Length];
            // Measured on the 48-pixel picture: the arc is the outer rim of its right side.
            const float cx = 23f, cy = 23f, rim = 14.8f;
            const int arcFrom = 30;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    // Rows counted from the top, as the picture was drawn.
                    float row = h - 1 - y;
                    float distance = Mathf.Sqrt((x - cx) * (x - cx) + (row - cy) * (row - cy));
                    bool isArc = x >= arcFrom && distance >= rim;
                    (isArc ? arc : body)[i] = pixels[i];
                }
            Object.DestroyImmediate(texture);
            return (Write("wingman_shield_body", w, h, body), Write("wingman_shield_arc", w, h, arc));
        }

        static Sprite Write(string name, int w, int h, Color32[] pixels)
        {
            string path = $"{ArtFolder}/{name}.png";
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            return ProceduralArt.Load(path);
        }
    }
}
