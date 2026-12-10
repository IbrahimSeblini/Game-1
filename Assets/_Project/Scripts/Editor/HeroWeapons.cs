using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The hero's extra weapons (owner, 2026-12-10): Crescent Cutters from the side discs, the Disc Laser special
    /// (beams from the discs, with a cooldown) and seeker missiles from the tail pods' black openings.
    /// Balance values are written only when their Data asset is first made.
    /// </summary>
    internal static class HeroWeapons
    {
        const string Art = LevelBuilder.Root + "/Art/Sprites/Hero/";
        // Picture sizes, not balance: the 32 px shots drawn a little larger than the main gun's bullets.
        const float CrescentScale = 1.3f, MissileScale = 1.5f;
        static readonly Vector2 CrescentBox = new(0.6f, 0.3f), MissileBox = new(0.22f, 0.5f);
        // The laser's picture: a little wider than its hit area, long enough to leave the top of the screen.
        const float BeamPictureScale = 1.3f, BeamLength = 30f, BeamTaper = 0.5f;
        static readonly string[] BeamColours = { "#E6FFFF", "#5FE6FF", "#1C6FA8" };

        internal sealed class Kit
        {
            public CrescentCutters cutters;
            public DiscLaser laser;
            public TailGuns tail;
        }

        internal static Kit Add(GameObject player, Pools pools, PlayerWeapon gun, PlayerHealth health,
            EnemySpawner spawner, CameraShake shake)
        {
            CrescentConfig crescent = Crescent();
            Bullet blade = LevelBuilder.BulletPrefab("PlayerCrescent", ProceduralArt.Load(Art + "shot_crescent.png"), false,
                box: CrescentBox / CrescentScale, scale: CrescentScale);
            crescent.bulletPrefab = blade;
            UnityEditor.EditorUtility.SetDirty(crescent);
            var cutters = player.AddComponent<CrescentCutters>();
            LevelBuilder.Set(cutters, ("config", crescent), ("pools", pools), ("weapon", gun));

            TailGunConfig tailConfig = Tail();
            Bullet missile = LevelBuilder.BulletPrefab("PlayerMissile", ProceduralArt.Load(Art + "shot_missile.png"), false,
                box: MissileBox / MissileScale, scale: MissileScale, extra: go => go.AddComponent<SeekerMissile>());
            tailConfig.missilePrefab = missile;
            UnityEditor.EditorUtility.SetDirty(tailConfig);
            var tail = player.AddComponent<TailGuns>();
            LevelBuilder.Set(tail, ("config", tailConfig), ("pools", pools), ("weapon", gun), ("spawner", spawner));

            DiscLaserConfig laserConfig = Laser();
            Sprite[] beamFrames = ProceduralArt.Beam("hero_laser", laserConfig.width * BeamPictureScale, BeamLength, 6,
                BeamTaper, colours: BeamColours);
            Sprite flareArt = ProceduralArt.Glow("glow_cyan", 24, LevelBuilder.Hex("#5FE6FF"));
            var beams = new GameObject[2];
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? 1f : -1f;
                var at = new Vector2(laserConfig.discOffset.x * side, laserConfig.discOffset.y + BeamLength / 2f);
                GameObject beam = LevelBuilder.Child(player, i == 0 ? "LaserRight" : "LaserLeft", at);
                // Beam pictures are drawn with the emitter at the top (enemy beams fire down): turned to fire up.
                beam.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
                LevelBuilder.AddSprite(beam, beamFrames[0], LevelBuilder.EffectOrder - 1);
                LevelBuilder.Set(beam.AddComponent<FrameLoop>(), ("frames", beamFrames));
                GameObject flare = LevelBuilder.Child(beam, "Flare", new Vector2(0f, BeamLength / 2f));
                flare.transform.localScale = Vector3.one * 2f;
                SpriteRenderer glow = LevelBuilder.AddSprite(flare, flareArt, LevelBuilder.EffectOrder);
                LevelBuilder.Set(beam.AddComponent<Flicker>(), ("targets", new[] { glow }));
                beams[i] = beam;
            }
            var laser = player.AddComponent<DiscLaser>();
            LevelBuilder.Set(laser, ("config", laserConfig), ("health", health), ("weapon", gun), ("shake", shake),
                ("beams", beams), ("enemies", (LayerMask)(1 << LevelBuilder.EnemyShip)));

            return new Kit { cutters = cutters, laser = laser, tail = tail };
        }

        // Balance (owner can tune in Data/): the main gun does 7 x 1 a second per bullet stream.
        static CrescentConfig Crescent() => LevelBuilder.Data<CrescentConfig>("HeroCrescent", c =>
        {
            c.prewarm = 24; c.interval = 0.8f; c.damage = 3f; c.speed = 16f;
            c.discOffset = new Vector2(0.98f, 0.45f); c.outwardAngle = 6f;
        });

        static TailGunConfig Tail() => LevelBuilder.Data<TailGunConfig>("HeroTailGuns", c =>
        {
            c.prewarm = 16; c.interval = 1.2f; c.damage = 2f; c.speed = 11f; c.turnRate = 240f;
            c.podOffset = new Vector2(0.81f, -1.31f); c.launchAngle = 35f; c.minAhead = -1f;
            c.chaseArea = new Vector2(7.5f, 13.3f);
        });

        static DiscLaserConfig Laser() => LevelBuilder.Data<DiscLaserConfig>("HeroDiscLaser", c =>
        {
            c.duration = 3f; c.cooldown = 12f; c.tickInterval = 0.1f; c.damagePerTick = 1.5f; c.width = 0.6f;
            c.discOffset = new Vector2(0.98f, 0.21f); c.shake = 0.12f;
        });
    }
}
