using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A strand of ghost web from where the Weaver came in to where it is (or was). The ship touching it is slowed. Once
    /// cut loose it stays a while, then fades away.
    /// </summary>
    public class WebStrand : MonoBehaviour
    {
        [SerializeField] SpriteRenderer picture;

        WebConfig _config;
        ShipSlow _ship;
        Action<WebStrand> _release;
        Vector2 _from, _to;
        float _baseAlpha = -1f, _timer;
        bool _loose;

        public Vector2 From => _from;
        public Vector2 To => _to;
        public bool IsFading => _loose && _timer <= _config.fadeTime;

        public void Spin(Vector2 from, WebConfig config, ShipSlow ship, Action<WebStrand> release)
        {
            if (_baseAlpha < 0f) _baseAlpha = picture.color.a;
            _config = config;
            _ship = ship;
            _release = release;
            _from = _to = from;
            _loose = false;
            SetAlpha(1f);
            Draw();
        }

        /// <summary>Stretches the strand to the Weaver's new position.</summary>
        public void Pull(Vector2 to)
        {
            if (_loose) return;
            _to = to;
            Draw();
        }

        /// <summary>The Weaver is gone: the strand stays where it is, then fades.</summary>
        public void CutLoose()
        {
            if (_loose) return;
            _loose = true;
            _timer = _config.lingerTime + _config.fadeTime;
        }

        void Update()
        {
            if (_loose)
            {
                _timer -= Time.deltaTime;
                SetAlpha(Mathf.Clamp01(_timer / _config.fadeTime));
                if (_timer <= 0f)
                {
                    _release?.Invoke(this);
                    return;
                }
            }
            // A fading strand no longer holds the ship.
            if (_ship != null && !IsFading && Touches(_ship.transform.position))
                _ship.Slow(_config.slowFactor, _config.slowTime);
        }

        /// <summary>The point is within the strand's catching width.</summary>
        public bool Touches(Vector2 point)
        {
            Vector2 line = _to - _from;
            float t = line.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(point - _from, line) / line.sqrMagnitude) : 0f;
            return (point - (_from + line * t)).sqrMagnitude <= _config.halfWidth * _config.halfWidth;
        }

        void Draw()
        {
            Vector2 line = _to - _from;
            transform.SetPositionAndRotation((_from + _to) / 2f,
                Quaternion.Euler(0f, 0f, Mathf.Atan2(line.y, line.x) * Mathf.Rad2Deg));
            picture.size = new Vector2(Mathf.Max(0.01f, line.magnitude), picture.size.y);
        }

        void SetAlpha(float share)
        {
            Color c = picture.color;
            c.a = _baseAlpha * share;
            picture.color = c;
        }
    }
}
