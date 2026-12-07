using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A homing rocket: flies nose first after the ship; once close (or when its fuse runs out) it stops, marks a ring
    /// and blows up in it. Shooting it down before then stops the blast.
    /// </summary>
    [RequireComponent(typeof(Enemy), typeof(HomingMovement), typeof(DangerCircle))]
    public class RocketFuse : MonoBehaviour, IEnemyPart
    {
        enum Phase { Fly, Arm, Blast }

        [SerializeField] RocketConfig config;
        [Tooltip("The rocket's picture, turned to point where it flies.")]
        [SerializeField] Transform body;
        [Tooltip("The blast: hurts while it shows.")]
        [SerializeField] GameObject blast;

        Enemy _enemy;
        HomingMovement _homing;
        DangerCircle _mark;
        Transform _target;
        Action _fired;
        Phase _phase;
        float _timer;

        public RocketConfig Config => config;
        public bool Armed => _phase != Phase.Fly;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _homing = GetComponent<HomingMovement>();
            _mark = GetComponent<DangerCircle>();
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _fired = context.ShotFired;
            _phase = Phase.Fly;
            _timer = config.fuseTime;
            _homing.enabled = true;
            body.gameObject.SetActive(true);
            blast.SetActive(false);
            Point();
        }

        // Shot down while armed: the ring goes with it.
        void OnDisable() => _mark.Hide();

        void Update()
        {
            _timer -= Time.deltaTime;
            switch (_phase)
            {
                case Phase.Fly:
                    Point();
                    bool near = _target != null && _target.gameObject.activeSelf &&
                                Vector2.Distance(transform.position, _target.position) <= config.triggerDistance;
                    if (!near && _timer > 0f) break;
                    _homing.enabled = false;
                    _mark.Show(transform.position, config.radius);
                    _phase = Phase.Arm;
                    _timer = config.armTime;
                    break;
                case Phase.Arm:
                    _mark.Fill(1f - _timer / config.armTime);
                    if (_timer > 0f) break;
                    _mark.Hide();
                    body.gameObject.SetActive(false);
                    blast.SetActive(true);
                    _fired?.Invoke();
                    _phase = Phase.Blast;
                    _timer = config.blastTime;
                    break;
                default:
                    if (_timer <= 0f) _enemy.Despawn();
                    break;
            }
        }

        // Pictures are drawn nose up.
        void Point() => body.rotation = Quaternion.FromToRotation(Vector3.up, _homing.Heading);
    }
}
