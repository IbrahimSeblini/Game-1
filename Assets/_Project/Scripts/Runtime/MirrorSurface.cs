using System;
using UnityEngine;

namespace Game
{
    /// <summary>The face of a mirror: reports the player's shots that strike it (it has its own body, so they do not hit the enemy).</summary>
    public class MirrorSurface : MonoBehaviour
    {
        public event Action<Bullet> Struck;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Bullet bullet) && !bullet.Hostile && bullet.gameObject.activeSelf)
                Struck?.Invoke(bullet);
        }
    }
}
