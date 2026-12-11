using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the scene of the story films between sectors (owner, 2026-12-11): one scene, seven chapters, the
    /// chapter picked by the level about to start. See <see cref="InterludeDirector"/>. Staged like the ending film
    /// (<see cref="EndingBuilder"/>): the game camera into the portrait play area, with bloom.
    /// </summary>
    internal static class InterludeBuilder
    {
        public const string ScenePath = LevelBuilder.Root + "/Scenes/Interlude.unity";
        const string Sfx = LevelBuilder.Root + "/Audio/SFX";

        // Drawing order, back to front.
        const int OldWorldOrder = -120, NewWorldOrder = -110, BossOrder = 60;

        // Sizes on screen (world units across; the screen is 15 wide): the old world large and low, half off the
        // bottom, the boss as big as in its fight, the next world a little smaller, ahead.
        const float BossWidth = 8.5f, OldWorldWidth = 12f, NewWorldWidth = 9f;

        public static void Build(SpriteAnimation pop)
        {
            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var display = TitleBuilder.Data<DisplayConfig>("Display");
            var ui = new UiFactory(UiArt.Build());
            Material additive = ShatterKit.Additive();
            InterludeConfig config = Config();

            (Camera camera, CameraShake shake, Pools pools) = EndingBuilder.Stage(display);
            StarStream stars = EndingBuilder.Stars(display, additive);

            // The pictures change with the chapter: the director sets them.
            SpriteRenderer oldWorld = Picture("OldWorld", OldWorldOrder);
            SpriteRenderer newWorld = Picture("NewWorld", NewWorldOrder);
            // Alone on its object: the blast cuts every picture under it.
            SpriteRenderer boss = Picture("FallenBoss", BossOrder);
            GameObject hero = EndingBuilder.Hero(additive);

            ShatterConfig bossBreak = ShatterKit.BossConfig();
            Shatter shatter = ShatterKit.Make(bossBreak, pools, pop);
            SpriteAnimation blast = EndingBuilder.HugeBlast();

            var sound = new GameObject("Sound").AddComponent<AudioSource>();
            sound.playOnAwake = false;
            var blastSound = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Sfx}/boss_explosion.wav");
            var burnSound = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Sfx}/Blasts/blast_small_1.wav");

            (CinematicCaptions captions, ScreenFade fade, RectTransform _) = EndingBuilder.Screen(ui, display, camera);

            var director = new GameObject("InterludeDirector").AddComponent<InterludeDirector>();
            LevelBuilder.Set(director, ("config", config), ("boss", boss), ("oldWorld", oldWorld),
                ("newWorld", newWorld), ("hero", hero.transform), ("stars", stars), ("shake", shake),
                ("shatter", shatter), ("bossBreak", bossBreak), ("pools", pools), ("blast", blast), ("sound", sound),
                ("blastSound", blastSound), ("burnSound", burnSound), ("captions", captions), ("fade", fade));
            LevelBuilder.Set(director.gameObject.AddComponent<FilmSkip>(), ("film", director));
            AudioKits.AddFilmMusic(director, FilmMusic.Score.Interlude);

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        static SpriteRenderer Picture(string name, int order)
        {
            var go = new GameObject(name);
            return LevelBuilder.AddSprite(go, null, order);
        }

        /// <summary>The film's timing is kept once made; its chapters (pictures and words) are written on every build.</summary>
        static InterludeConfig Config()
        {
            InterludeConfig config = LevelBuilder.Data<InterludeConfig>("Interlude", _ => { });
            config.chapters = new[]
            {
                Chapter(5, "boss_grax_horn_giant", "moon", "asteroid_1",
                    "CAPTAIN GRAX HAS FALLEN",
                    "Earth is safe for now. But Grax was only the scout.",
                    "His last signal points the way: the asteroid belt of Pallas.",
                    "larva2000 leaves the Moon behind...",
                    "SECTOR 2: PALLAS",
                    "Skarvo the Twin-Horn mines these rocks to feed Planet Vega's war machine."),
                Chapter(10, "boss_skarvo", "asteroid_1", "ruby_planet",
                    "SKARVO THE TWIN-HORN IS CRUSHED",
                    "The mines of Pallas fall silent. No more ore for the empire.",
                    "Among the wrecks, a call for help: Ruby, Planet Fleed's old ally.",
                    "Its crystal fields lie under the empire's boot.",
                    "SECTOR 3: RUBY",
                    "Commander Ruvane rules Ruby with crystal blades. Set it free."),
                Chapter(15, "boss_ruvane", "ruby_planet", "ghost_planet",
                    "COMMANDER RUVANE IS BROKEN",
                    "Ruby's crystals shine again. Its people remember the prince of Fleed.",
                    "They warn him: the road to Planet Vega runs through a dead world,",
                    "a red planet lost in mist, where ghosts are said to fly.",
                    "SECTOR 4: RED GHOST",
                    "Queen Mireth waits in the fog. Trust nothing you see."),
                Chapter(20, "boss_mireth", "ghost_planet", "frontier_gate",
                    "QUEEN MIRETH IS GONE",
                    "The mist lifts, and her illusions fade with her.",
                    "Beyond Red Ghost burn cold blue-violet stars: the empire itself.",
                    "Far away, a violet-gold world gleams: Planet Vega, the throne world.",
                    "SECTOR 5: PLANET VEGA'S FRONTIER",
                    "Admiral Blaki and his saucer fleet guard the gate. Break through."),
                Chapter(25, "boss_blaki", "frontier_gate", "dark_moon",
                    "ADMIRAL BLAKI IS DOWN",
                    "His saucer fleet scatters. The frontier lies open.",
                    "The throne world draws closer... and before it hangs a black moon,",
                    "the empire's forward fortress, bristling with launch tubes.",
                    "SECTOR 6: THE DARK MOON",
                    "Al-Sahn Goda Goda, master of a hundred tools, holds the fortress."),
                Chapter(30, "boss_goda_body", "dark_moon", "planet_ringed",
                    "AL-SAHN GODA GODA IS SCRAP",
                    "The Dark Moon goes dark. Its fortress guns fall silent.",
                    "Ahead, colossal rings circle the throne world: the empire's shipyards.",
                    "Every warship Planet Vega has ever sent was born there.",
                    "SECTOR 7: THE OUTER RINGS",
                    "Admiral Minos guards the last gate. Beyond it lies the throne."),
                Chapter(35, "boss_minos_body", "planet_ringed", "planet_vega",
                    "ADMIRAL MINOS IS DEFEATED",
                    "The last gate is open. Nothing stands between him and the throne.",
                    "Planet Vega fills the sky under its dying blue star.",
                    "From here, the order was given to burn Planet Fleed.",
                    "SECTOR 8: PLANET VEGA",
                    "Vega waits on his throne. End this, once and for all.")
            };
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssetIfDirty(config);
            return config;
        }

        // Captions, each chapter alike: the boss's fall, two lines of story, the journey, the next sector and its boss.
        static readonly (float time, float duration)[] Beats =
            { (0.9f, 3.2f), (4.6f, 4.2f), (9.0f, 4.0f), (13.2f, 3.8f), (17.8f, 3.4f), (20.8f, 4.4f) };

        static InterludeConfig.Chapter Chapter(int level, string boss, string oldWorld, string newWorld,
            string fallen, string story, string onward, string journey, string sector, string tease)
        {
            Sprite bossSprite = EndingBuilder.Load($"Sprites/{boss}.png");
            Sprite oldSprite = EndingBuilder.Load($"Backgrounds/{oldWorld}.png");
            Sprite newSprite = EndingBuilder.Load($"Backgrounds/{newWorld}.png");
            string[] texts = { fallen, story, onward, journey, sector, tease };
            bool[] headings = { true, false, false, false, true, false };
            var captions = new EndingConfig.Caption[texts.Length];
            for (int i = 0; i < texts.Length; i++)
                captions[i] = EndingBuilder.Caption(Beats[i].time, Beats[i].duration, texts[i], headings[i]);
            return new InterludeConfig.Chapter
            {
                level = level,
                boss = bossSprite, bossScale = Fit(bossSprite, BossWidth),
                oldWorld = oldSprite, oldWorldScale = Fit(oldSprite, OldWorldWidth),
                newWorld = newSprite, newWorldScale = Fit(newSprite, NewWorldWidth),
                captions = captions
            };
        }

        static float Fit(Sprite sprite, float width) => sprite != null ? width / sprite.bounds.size.x : 1f;
    }
}
