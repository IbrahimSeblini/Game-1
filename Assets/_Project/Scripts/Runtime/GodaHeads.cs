using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Goda Goda's rocket heads (owner): rockets light under his two heads, the heads fly off as homing rockets that
    /// blow up near the ship (they can be shot down), and his body grows two new heads a few seconds later.
    /// </summary>
    public class GodaHeads : MonoBehaviour, IEnemyPart, IBossAttack, IBringsEnemies
    {
        [SerializeField] GodaHeadsConfig config;
        [SerializeField] Transform[] heads;
        [Tooltip("The rocket flame under each head, lit before it leaves.")]
        [SerializeField] GameObject[] flames;

        EnemySpawner _spawner;
        Vector3[] _size, _place;

        public GodaHeadsConfig Config => config;
        public Enemy[] Brought => new[] { config.rocket };
        public int HeadCount => heads.Length;

        /// <summary>Full-grown heads on his body now.</summary>
        public int HeadsOn
        {
            get
            {
                int on = 0;
                for (int i = 0; i < heads.Length; i++)
                    if (heads[i].gameObject.activeSelf && heads[i].localScale.x >= _size[i].x * 0.99f) on++;
                return on;
            }
        }

        void Awake()
        {
            _size = new Vector3[heads.Length];
            _place = new Vector3[heads.Length];
            for (int i = 0; i < heads.Length; i++)
            {
                _size[i] = heads[i].localScale;
                _place[i] = heads[i].localPosition;
            }
        }

        public void Arm(in EnemyContext context)
        {
            StopAllCoroutines();
            _spawner = context.Spawner;
            for (int i = 0; i < heads.Length; i++)
            {
                heads[i].gameObject.SetActive(true);
                heads[i].localScale = _size[i];
                heads[i].localPosition = _place[i];
                flames[i].SetActive(false);
            }
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.HeadRockets;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            // Still growing new ones.
            if (HeadsOn < heads.Length) yield break;
            foreach (GameObject flame in flames) flame.SetActive(true);
            Brain.Cue(BossAttackKind.HeadRockets, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime)
            {
                for (int i = 0; i < heads.Length; i++)
                    heads[i].localPosition = _place[i] + (Vector3)(Random.insideUnitCircle * config.shake);
                yield return null;
            }
            Brain.Cue(BossAttackKind.HeadRockets, BossCue.Fire);
            for (int i = 0; i < heads.Length; i++)
            {
                heads[i].localPosition = _place[i];
                _spawner.Spawn(config.rocket, heads[i].position);
                heads[i].gameObject.SetActive(false);
                flames[i].SetActive(false);
                if (i + 1 < heads.Length) yield return Wait(config.launchGap);
            }
            StartCoroutine(Regrow());
        }

        IEnumerator Regrow()
        {
            yield return Wait(config.regrowDelay);
            for (int i = 0; i < heads.Length; i++)
            {
                heads[i].localScale = Vector3.zero;
                heads[i].gameObject.SetActive(true);
            }
            for (float t = 0f; t < config.regrowTime; t += Time.deltaTime)
            {
                // Swells a little past full size, then settles.
                float u = t / config.regrowTime;
                float s = u < 0.75f ? Mathf.SmoothStep(0f, 1.15f, u / 0.75f) : Mathf.Lerp(1.15f, 1f, (u - 0.75f) / 0.25f);
                for (int i = 0; i < heads.Length; i++) heads[i].localScale = _size[i] * s;
                yield return null;
            }
            for (int i = 0; i < heads.Length; i++) heads[i].localScale = _size[i];
        }

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
        }
    }
}
