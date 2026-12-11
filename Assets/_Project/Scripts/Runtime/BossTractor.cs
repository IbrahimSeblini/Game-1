using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A boss's tractor beam (Admiral Blaki): a cone under it flickers as a warning, then drags the ship up towards it
    /// while the boss keeps firing. The cone does no harm, and the ship is always faster than the pull.
    /// </summary>
    public class BossTractor : MonoBehaviour
    {
        [SerializeField] TractorConfig config;
        [SerializeField] SpriteRenderer cone;
        [Tooltip("Where the cone starts, from the boss centre.")]
        [SerializeField] Vector2 emitter;

        public TractorConfig Config => config;
        public bool Pulling { get; private set; }
        Vector2 Emitter => (Vector2)transform.position + emitter;

        // Calls out the moment the pull starts, for its sound (the brain calls out the rest).
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        void OnDisable()
        {
            cone.enabled = false;
            Pulling = false;
        }

        public bool Catches(Vector2 point) => config.Catches(Emitter, point);

        public IEnumerator Pull(Transform target, float warn, float duration)
        {
            var ship = target.GetComponent<PlayerMovement>();
            cone.enabled = true;
            for (float t = 0f; t < warn; t += Time.deltaTime)
            {
                SetAlpha(config.warnAlpha * (Mathf.Sin(t * config.warnFlicker) > 0f ? 1f : 0.5f));
                yield return null;
            }
            SetAlpha(1f);
            Pulling = true;
            Brain.Cue(BossAttackKind.Tractor, BossCue.Fire);
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                if (ship != null && target.gameObject.activeSelf && Catches(target.position))
                {
                    Vector2 towards = Emitter - (Vector2)target.position;
                    ship.Drag(towards.normalized * (config.pullSpeed * Time.deltaTime));
                }
                yield return null;
            }
            Pulling = false;
            cone.enabled = false;
        }

        void SetAlpha(float alpha)
        {
            Color c = cone.color;
            c.a = alpha;
            cone.color = c;
        }
    }
}
