using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's storm halo: his porthole glows, then a ring of orbs appears round the ship with a gap in it and
    /// hangs still; then every orb closes in on the middle and flies on through it. Slip out through the gap. Several
    /// rings in a row, each placed round the ship anew.
    /// </summary>
    public class EmperorHalo : MonoBehaviour, IEnemyPart, IBossAttack, IFiresBullets, IMarksDanger
    {
        [SerializeField] HaloConfig config;
        [SerializeField] GameObject glow;

        readonly List<Bullet> _orbs = new();
        readonly List<int> _serials = new();
        Transform _target;
        Pool<Bullet> _pool;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        Vector2 _centre;

        public Bullet BulletPrefab => config.orb;
        public HaloConfig Config => config;
        /// <summary>A ring hangs round <see cref="Centre"/>, about to close.</summary>
        public bool Holding { get; private set; }
        public Vector2 Centre => _centre;
        public int OrbsHanging => _orbs.Count;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _pool = context.Pools.For(config.orb);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            StopAllCoroutines();
            Holding = false;
            _orbs.Clear();
            _serials.Clear();
            glow.SetActive(false);
        }

        void OnDisable()
        {
            // Destroyed with a ring hanging: it still closes, rather than staying in the air for ever.
            if (Holding) Close();
            Holding = false;
            if (glow != null) glow.SetActive(false);
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.StormHalo;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            for (int ring = 0; ring < attack.volleys; ring++)
            {
                glow.SetActive(true);
                Brain.Cue(BossAttackKind.StormHalo, BossCue.Charge, attack.telegraph);
                for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;
                glow.SetActive(false);
                if (_target == null || !_target.gameObject.activeSelf) yield break;
                Place(_target.position);
                Brain.Cue(BossAttackKind.StormHalo, BossCue.Fire);
                Holding = true;
                for (float t = 0f; t < config.holdTime; t += Time.deltaTime) yield return null;
                Close();
                Holding = false;
                if (ring + 1 < attack.volleys)
                    for (float t = 0f; t < attack.volleyGap; t += Time.deltaTime) yield return null;
            }
        }

        /// <summary>Hangs the ring round <paramref name="centre"/>, its gap turned at random.</summary>
        void Place(Vector2 centre)
        {
            _centre = centre;
            _orbs.Clear();
            _serials.Clear();
            int skip = UnityEngine.Random.Range(0, config.places);
            for (int i = 0; i < config.places; i++)
            {
                if ((i - skip + config.places) % config.places < config.gap) continue;
                float a = i * Mathf.PI * 2f / config.places;
                Bullet orb = _pool.Get(centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * config.radius);
                orb.Launch(Vector2.zero, config.damage, _pool.ReleaseAction);
                _orbs.Add(orb);
                _serials.Add(orb.Serial);
            }
            _fired?.Invoke();
        }

        void Close()
        {
            float speed = config.closeSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < _orbs.Count; i++)
            {
                if (!_orbs[i].gameObject.activeSelf || _orbs[i].Serial != _serials[i]) continue;
                Vector2 to = _centre - (Vector2)_orbs[i].transform.position;
                _orbs[i].Steer((to.sqrMagnitude > 0.0001f ? to.normalized : Vector2.down) * speed);
            }
            _orbs.Clear();
            _serials.Clear();
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (Holding)
                into.Add(new DangerSpot { Position = _centre, Radius = config.radius, Soft = true, Area = true });
        }
    }
}
