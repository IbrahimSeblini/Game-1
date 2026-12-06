using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// One of a disk's bomblets: it skids from the burst to its spot, which is marked from the start (a ring that fills),
    /// blinks, then blows up; the blast hurts the ship while it shows. Pooled. The test bot reads the mark too.
    /// </summary>
    public class Bomblet : MonoBehaviour
    {
        enum Phase { Skid, Fuse, Blast }

        [Tooltip("The bomb picture, moved from the burst to this object's spot.")]
        [SerializeField] Transform bomb;
        [SerializeField] SpriteRenderer bombPicture;
        [Tooltip("A ring and a disc, both one unit wide at scale 1.")]
        [SerializeField] Transform ring;
        [SerializeField] Transform fill;
        [Tooltip("One unit wide at scale 1, with a Hazard and a trigger collider.")]
        [SerializeField] Transform blast;

        DiskConfig _config;
        Action<Bomblet> _release;
        Phase _phase;
        float _timer, _marked;
        Vector2 _start;

        /// <summary>Its spot is marked and has not blown up yet.</summary>
        public bool Marked => isActiveAndEnabled && _phase != Phase.Blast;
        public bool Blasting => isActiveAndEnabled && _phase == Phase.Blast;
        public Vector2 Centre => transform.position;
        public float Radius => _config != null ? _config.blastRadius : 0f;

        /// <summary>Starts at <paramref name="from"/>; the pool has already put it on its spot.</summary>
        public void Launch(Vector2 from, DiskConfig config, Action<Bomblet> release)
        {
            _config = config;
            _release = release;
            _start = from - (Vector2)transform.position;
            _phase = Phase.Skid;
            _timer = 0f;
            _marked = config.skidTime + config.fuseTime;
            float width = config.blastRadius * 2f;
            ring.localScale = blast.localScale = new Vector3(width, width, 1f);
            fill.localScale = Vector3.zero;
            ring.gameObject.SetActive(true);
            fill.gameObject.SetActive(true);
            bomb.gameObject.SetActive(true);
            bombPicture.enabled = true;
            blast.gameObject.SetActive(false);
            bomb.localPosition = _start;
        }

        void Update()
        {
            if (_config == null) return;
            _timer += Time.deltaTime;
            switch (_phase)
            {
                case Phase.Skid:
                    // Fast out, easing to a stop.
                    float t = Mathf.Clamp01(_timer / _config.skidTime);
                    bomb.localPosition = _start * ((1f - t) * (1f - t));
                    if (t >= 1f) _phase = Phase.Fuse;
                    Fill();
                    break;
                case Phase.Fuse:
                    bombPicture.enabled = Mathf.Repeat((_timer - _config.skidTime) * _config.blinksPerSecond, 1f) < 0.6f;
                    Fill();
                    if (_timer >= _marked) Blow();
                    break;
                default:
                    if (_timer >= _marked + _config.blastTime) _release?.Invoke(this);
                    break;
            }
        }

        void Fill()
        {
            float width = _config.blastRadius * 2f * Mathf.Clamp01(_timer / _marked);
            fill.localScale = new Vector3(width, width, 1f);
        }

        void Blow()
        {
            _phase = Phase.Blast;
            bomb.gameObject.SetActive(false);
            ring.gameObject.SetActive(false);
            fill.gameObject.SetActive(false);
            blast.gameObject.SetActive(true);
        }
    }
}
