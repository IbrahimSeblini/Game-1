using System;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// One of Al-Sahn Goda Goda's limbs: a hand on an armoured arm that slides out of his shoulder, or his drill, which
    /// flies free (owner). It rests by his body until an attack sends it out, and can be shot only while out. Shot
    /// enough, it is knocked limp: it tumbles back to his body, shrunken and dark, and regrows a few seconds later. It
    /// is destroyed only with him.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    [DefaultExecutionOrder(60)] // after the boss and the attacks have moved this frame
    public class GodaLimb : MonoBehaviour, IKnockOut
    {
        public enum State { Home, Out, Limp, Regrowing }

        [SerializeField] GodaLimbConfig config;
        [Tooltip("The hand's picture root: turned to point where it reaches.")]
        [SerializeField] Transform hand;
        [SerializeField] SpriteRenderer picture;
        [Tooltip("Shown instead of the open hand while it squeezes. Optional.")]
        [SerializeField] Sprite closed;
        [Tooltip("The hand's red glow, and the glow shown with the closed hand (so it wraps the fist). Optional.")]
        [SerializeField] SpriteRenderer outline;
        [SerializeField] Sprite closedOutline;
        [Tooltip("The arm, laid from the hand back to his shoulder. None: it flies free (the drill).")]
        [SerializeField] Transform arm;
        [Tooltip("The arm's tiled segments, pivot at the hand end; their length is set to reach the shoulder.")]
        [SerializeField] SpriteRenderer armSegments;
        [Tooltip("His shoulder joint, kept where the arm leaves him. Optional.")]
        [SerializeField] Transform shoulderJoint;
        [SerializeField] GameObject glow;
        [Tooltip("Shown while it is out (the drill's jet). Optional.")]
        [SerializeField] GameObject trail;
        [Tooltip("The way the hand points in its picture, in degrees (0: right, 90: up).")]
        [SerializeField] float pictureAngle;

        Enemy _enemy, _boss;
        // His body picture, which bobs and breathes: the limb's rest place and shoulder ride on it (owner: attached).
        Transform _anchor;
        Vector3 _homeLocal, _shoulderLocal;
        Collider2D _body;
        ColumnWarning _column;
        Sprite _open, _openOutline;
        Vector2 _home, _aim = Vector2.down;
        float _restAngle, _timer, _age, _swayPhase;

        public GodaLimbConfig Config => config;
        public State Current { get; private set; }
        /// <summary>At rest by his body: an attack may take it.</summary>
        public bool Ready => Current == State.Home && _boss != null;
        public bool IsOut => Current == State.Out;
        public bool HasArm => arm != null;
        public ColumnWarning Column => _column;
        public Enemy Enemy => _enemy;
        public Vector2 Position => transform.position;
        /// <summary>Where its last aim pointed.</summary>
        public Vector2 Aim => _aim;
        public Vector2 HomeOffset => _home;
        public float HandScale => hand.localScale.x;
        /// <summary>Length of its arm now, from the shoulder to the hand (0 without an arm).</summary>
        public float ArmLength => arm != null ? armSegments.size.y * armSegments.transform.localScale.y : 0f;
        Vector2 Origin => _boss.transform.position;

        /// <summary>Its place on his body, moving as his body picture bobs (plus any idle sway).</summary>
        public Vector2 HomePosition => OnBody(_homeLocal) + config.idleSway * new Vector2(
            Mathf.Sin(_age * config.idleSpeed + _swayPhase), Mathf.Cos(_age * config.idleSpeed * 0.8f + _swayPhase));

        /// <summary>Where its arm leaves his body.</summary>
        public Vector2 Shoulder => OnBody(_shoulderLocal);

        Vector2 OnBody(Vector3 local) => _anchor != null ? (Vector2)_anchor.TransformPoint(local) : Origin + (Vector2)local;

        /// <summary>His body picture's breathing, which a resting limb follows.</summary>
        float BodyScale => _anchor != null ? _anchor.localScale.x : 1f;

        public event Action KnockedOut;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _body = GetComponent<Collider2D>();
            _column = GetComponent<ColumnWarning>();
            _open = picture.sprite;
            if (outline != null) _openOutline = outline.sprite;
        }

        /// <param name="anchor">His body picture (it bobs and breathes); the limb rests on it. Optional.</param>
        /// <param name="shoulder">Where the arm leaves him, and <paramref name="home"/> where the limb rests, both from
        /// his centre with his body picture at rest.</param>
        /// <param name="restAngle">The way the hand points at rest, in degrees.</param>
        public void Attach(Enemy boss, Transform anchor, Vector2 shoulder, Vector2 home, float restAngle)
        {
            _boss = boss;
            _anchor = anchor;
            _home = home;
            // In the space the picture bobs in (its parent), which is its own space when it is at rest.
            Transform still = anchor != null ? anchor.parent : boss.transform;
            Vector2 centre = boss.transform.position;
            _homeLocal = anchor != null ? still.InverseTransformPoint(centre + home) : (Vector3)home;
            _shoulderLocal = anchor != null ? still.InverseTransformPoint(centre + shoulder) : (Vector3)shoulder;
            _restAngle = restAngle;
            _swayPhase = UnityEngine.Random.value * Mathf.PI * 2f;
            Settle();
            MoveTo(HomePosition);
            LayArm();
        }

        void Settle()
        {
            Current = State.Home;
            _body.enabled = false;
            Glow(false);
            Trail(false);
            _column.Show(false);
            Squeeze(false);
            picture.color = Color.white;
            hand.localScale = Vector3.one;
            transform.rotation = Quaternion.identity;
            hand.rotation = RestPose;
        }

        Quaternion RestPose => Quaternion.Euler(0f, 0f, _restAngle - pictureAngle);

        /// <summary>An attack takes it out; it can be shot from now until it is back.</summary>
        public void Send()
        {
            Current = State.Out;
            _body.enabled = true;
            Trail(true);
        }

        public void Glow(bool on)
        {
            if (glow != null && glow.activeSelf != on) glow.SetActive(on);
        }

        void Trail(bool on)
        {
            if (trail != null && trail.activeSelf != on) trail.SetActive(on);
        }

        public void Squeeze(bool on)
        {
            bool shut = on && closed != null;
            picture.sprite = shut ? closed : _open;
            if (outline != null && closedOutline != null) outline.sprite = shut ? closedOutline : _openOutline;
        }

        public void MoveTo(Vector2 position) => transform.position = position;

        /// <summary>
        /// How much of its full speed a launch has after <paramref name="seconds"/>: it eases in over the config's
        /// launch time instead of jumping to full speed.
        /// </summary>
        public float Launch(float seconds) =>
            config.launchTime <= 0f ? 1f : Mathf.Lerp(config.launchStart, 1f, Mathf.SmoothStep(0f, 1f, seconds / config.launchTime));

        /// <summary>Points the hand, and its warning lane, along the direction.</summary>
        public void Point(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.000001f) return;
            _aim = direction.normalized;
            transform.rotation = Quaternion.FromToRotation(Vector3.down, _aim);
            hand.rotation = Quaternion.Euler(0f, 0f, Angle(_aim) - pictureAngle);
        }

        /// <summary>
        /// Shows its lane and follows the target with it, drawing back a little as it winds up; the aim holds still for
        /// the last <paramref name="lockTime"/>. Ends early if it is knocked out.
        /// </summary>
        public IEnumerator TakeAim(Transform target, float warn, float lockTime, float pullBack)
        {
            Glow(true);
            _column.Show(true);
            // Its start moves with the boss.
            Vector2 start = Position - Origin;
            for (float t = 0f; t < warn && IsOut; t += Time.deltaTime)
            {
                if (t < warn - lockTime && target != null && target.gameObject.activeSelf)
                    Point((Vector2)target.position - Position);
                float wind = Mathf.SmoothStep(0f, 1f, t / warn);
                MoveTo(Origin + start - _aim * (pullBack * wind));
                yield return null;
            }
            Glow(false);
            _column.Show(false);
        }

        /// <summary>
        /// Reels back to its place by the body, slowing as it arrives and turning to its resting pose; then it rests.
        /// </summary>
        public IEnumerator Return(float speed)
        {
            if (!IsOut) yield break;
            Glow(false);
            _column.Show(false);
            Squeeze(false);
            transform.rotation = Quaternion.identity;
            while (IsOut)
            {
                Vector2 home = HomePosition;
                float left = Vector2.Distance(Position, home);
                float step = Mathf.Min(speed, Mathf.Max(config.settleSpeed, left * config.settleRate));
                MoveTo(Vector2.MoveTowards(Position, home, step * Time.deltaTime));
                hand.rotation = Quaternion.RotateTowards(hand.rotation, RestPose, config.turnHome * Time.deltaTime);
                if ((Position - home).sqrMagnitude < 0.0004f)
                {
                    Settle();
                    yield break;
                }
                yield return null;
            }
        }

        /// <summary>
        /// Flies home on its own, nose first, on a curve that swings out to the side (the drill, owner); it turns to its
        /// resting pose as it docks. Still harmful on the way.
        /// </summary>
        /// <param name="bend">How far the curve swings out, as a share of the distance home.</param>
        /// <param name="widest">The curve stays within this distance of the middle, on screen.</param>
        public IEnumerator FlyHome(float speed, float bend, float widest)
        {
            if (!IsOut) yield break;
            Glow(false);
            _column.Show(false);
            Vector2 start = Position, home = HomePosition, way = home - start;
            float distance = way.magnitude;
            // Swing out towards the nearer edge of the screen, away from the middle.
            Vector2 side = new Vector2(-way.y, way.x).normalized;
            if (Mathf.Sign(side.x) != (start.x >= 0f ? 1f : -1f)) side = -side;
            Vector2 bow = start + way * 0.5f + side * (distance * bend);
            // The curve's widest point is a quarter of each end plus half the bow.
            float ends = 0.25f * (start.x + home.x);
            bow.x = Mathf.Clamp(bow.x, (-widest - ends) * 2f, (widest - ends) * 2f);
            float time = distance * (1f + bend) / speed, dock = config.dockShare;
            Vector2 last = start;
            for (float t = 0f; t < time && IsOut; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / time);
                home = HomePosition;
                Vector2 at = Bezier(start, bow, home, u);
                MoveTo(at);
                if (u < 1f - dock) Point(at - last);
                else hand.rotation = Quaternion.RotateTowards(hand.rotation, RestPose, config.turnHome * 2f * Time.deltaTime);
                last = at;
                yield return null;
            }
            if (IsOut) Settle();
        }

        static Vector2 Bezier(Vector2 a, Vector2 b, Vector2 c, float u) =>
            (1f - u) * (1f - u) * a + 2f * (1f - u) * u * b + u * u * c;

        bool IKnockOut.KnockOut()
        {
            // It falls with him.
            if (_boss == null || _boss.Defeated || !_boss.gameObject.activeSelf) return false;
            Current = State.Limp;
            _body.enabled = false;
            Glow(false);
            Trail(false);
            _column.Show(false);
            Squeeze(false);
            transform.rotation = Quaternion.identity;
            KnockedOut?.Invoke();
            return true;
        }

        void LateUpdate()
        {
            if (_boss == null) return;
            float dt = Time.deltaTime;
            _age += dt;
            switch (Current)
            {
                case State.Home:
                    MoveTo(HomePosition);
                    hand.localScale = Vector3.one * BodyScale;
                    break;
                case State.Limp:
                    picture.color = config.limpTint;
                    MoveTo(Vector2.MoveTowards(Position, HomePosition, config.limpSpeed * dt));
                    hand.Rotate(0f, 0f, config.limpSpin * dt);
                    hand.localScale = Vector3.one * Mathf.MoveTowards(hand.localScale.x, config.stunnedScale, dt);
                    if ((Position - HomePosition).sqrMagnitude < 0.01f)
                    {
                        Current = State.Regrowing;
                        _timer = 0f;
                        hand.rotation = RestPose;
                    }
                    break;
                case State.Regrowing:
                    MoveTo(HomePosition);
                    _timer += dt;
                    float grow = Mathf.Clamp01((_timer - config.stunTime) / config.regrowTime);
                    hand.localScale = Vector3.one * Mathf.Lerp(config.stunnedScale, 1f, grow);
                    picture.color = Color.Lerp(config.limpTint, Color.white, grow);
                    if (grow >= 1f) Settle();
                    break;
            }
            LayArm();
        }

        /// <summary>
        /// Lays the arm from the hand back to the shoulder. Its segments are tiled from the hand end, so they travel
        /// with the hand and new ones slide out of the shoulder, instead of one picture stretching.
        /// </summary>
        void LayArm()
        {
            Vector2 from = Shoulder;
            if (shoulderJoint != null) shoulderJoint.position = from;
            if (arm == null) return;
            Vector2 back = from - Position;
            arm.position = Position;
            arm.rotation = Quaternion.FromToRotation(Vector3.up, back.sqrMagnitude > 0.000001f ? back : Vector2.up);
            float length = Mathf.Max(0.01f, back.magnitude) / armSegments.transform.localScale.y;
            armSegments.size = new Vector2(armSegments.size.x, length);
        }

        static float Angle(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
    }
}
