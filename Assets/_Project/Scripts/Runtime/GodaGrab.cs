using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Goda Goda's grab (owner): a hand marks a lane at the ship and flies down it on its arm. A caught ship loses 1
    /// health, is squeezed and thrown towards the bottom, out of control, then let go blinking. Knocking the hand out
    /// lets the ship go at once.
    /// </summary>
    public class GodaGrab : MonoBehaviour, IEnemyPart, IBossAttack
    {
        [SerializeField] GodaGrabConfig config;

        GodaArms _arms;
        Transform _target;
        PlayerHealth _health;
        PlayerMovement _ship;
        GodaLimb _holder;
        int _running;

        public GodaGrabConfig Config => config;
        /// <summary>A hand has the ship.</summary>
        public bool Holding => _holder != null;

        void Awake() => _arms = GetComponent<GodaArms>();

        public void Arm(in EnemyContext context)
        {
            Release();
            StopAllCoroutines();
            _running = 0;
            _target = context.Target;
            _health = _target != null ? _target.GetComponent<PlayerHealth>() : null;
            _ship = _target != null ? _target.GetComponent<PlayerMovement>() : null;
        }

        void OnDisable() => Release();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Grab;

        /// <summary>As many hands as the attack's count, one after another.</summary>
        public IEnumerator Perform(BossConfig.Attack attack)
        {
            for (int i = 0; i < attack.count && ShipAlive; i++)
            {
                GodaLimb hand = _arms.ReadyHand(_target.position);
                if (hand == null) break;
                StartCoroutine(Counted(GrabWith(hand, attack.telegraph)));
                if (i + 1 < attack.count) yield return Wait(config.stagger);
            }
            while (_running > 0) yield return null;
        }

        IEnumerator Counted(IEnumerator move)
        {
            _running++;
            yield return move;
            _running--;
        }

        IEnumerator GrabWith(GodaLimb hand, float warn)
        {
            hand.Send();
            yield return hand.TakeAim(_target, warn, config.lockTime, config.pullBack);
            Vector2 from = hand.Position, way = hand.Aim;
            bool caught = false;
            float flown = 0f;
            for (float gone = 0f; gone < config.reach && hand.IsOut;)
            {
                gone += config.shootSpeed * hand.Launch(flown) * Time.deltaTime;
                flown += Time.deltaTime;
                Vector2 at = from + way * gone;
                if (Mathf.Abs(at.x) > config.bounds.x || Mathf.Abs(at.y) > config.bounds.y) break;
                hand.MoveTo(at);
                if (CanCatch && Vector2.Distance(hand.Position, _target.position) <= config.catchRadius)
                {
                    caught = true;
                    break;
                }
                yield return null;
            }
            if (caught) yield return Hold(hand);
            yield return hand.Return(config.reelSpeed);
        }

        bool ShipAlive => _target != null && _target.gameObject.activeSelf;

        // A blinking ship slips through, and one hand at a time holds it.
        bool CanCatch => ShipAlive && _health.CanBeHurt && !_ship.Held;

        IEnumerator Hold(GodaLimb hand)
        {
            _holder = hand;
            _ship.Held = true;
            _health.TakeDamage(config.damage);
            hand.Squeeze(true);
            Vector2 at = hand.Position;
            for (float t = 0f; t < config.squeezeTime; t += Time.deltaTime)
            {
                if (!hand.IsOut || !ShipAlive)
                {
                    Release();
                    yield break;
                }
                Vector2 lifted = at + Vector2.up * (config.lift * t / config.squeezeTime);
                hand.MoveTo(lifted + Random.insideUnitCircle * config.shake);
                _ship.Drag(lifted - (Vector2)_target.position);
                yield return null;
            }
            // Thrown towards the bottom; the hand opens and stays where it was.
            hand.Squeeze(false);
            Vector2 start = _target.position, end = start + Vector2.down * config.throwDistance;
            for (float t = 0f; t < config.throwTime && ShipAlive; t += Time.deltaTime)
            {
                float u = 1f - Mathf.Pow(1f - t / config.throwTime, 2f);
                _ship.Drag(Vector2.Lerp(start, end, u) - (Vector2)_target.position);
                yield return null;
            }
            Release();
        }

        /// <summary>Lets the ship go, blinking as after any hit.</summary>
        void Release()
        {
            if (_holder == null) return;
            _holder = null;
            if (_ship != null) _ship.Held = false;
            if (_health != null) _health.Recover();
        }

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
        }
    }
}
