using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A boss that hides among ghost copies of itself (Queen Mireth). On a Shuffle it vanishes in mist and comes back at
    /// another hanging spot, with a copy at each of the others. The copies show its warnings and fire its echoed
    /// attacks, but shots pass through them; they are see-through, pale and flicker, while the real one is solid and
    /// casts a shadow. While the mist is up its weak point is sealed.
    /// </summary>
    [RequireComponent(typeof(BossBrain))]
    public class BossDecoys : MonoBehaviour, IEnemyPart, ISealsCore
    {
        [SerializeField] DecoyConfig config;
        [Tooltip("The copies (children): picture, outline, a glow over the weak point, warnings; no collider.")]
        [SerializeField] Transform[] copies = System.Array.Empty<Transform>();
        [SerializeField] SpriteRenderer[] copyPictures = System.Array.Empty<SpriteRenderer>();
        [SerializeField] GameObject[] copyWarnings = System.Array.Empty<GameObject>();
        [SerializeField] GameObject[] copyCores = System.Array.Empty<GameObject>();
        [Tooltip("The boss's own attack warning and weak-point glow, shown on the copies too.")]
        [SerializeField] GameObject warning;
        [SerializeField] GameObject coreMarker;
        [Tooltip("Mist over the boss and over each copy, while it moves.")]
        [SerializeField] GameObject[] mists = System.Array.Empty<GameObject>();

        BossBrain _brain;
        // Each copy's outline (a child of its picture) fades with it.
        SpriteRenderer[] _outlines;
        float _seed;
        int _spot;
        bool _hidden;

        public DecoyConfig Config => config;
        public bool Sealed => _hidden;
        public Transform[] Copies => copies;

        public bool Shown(int copy) => copies[copy].gameObject.activeSelf;

        void Awake()
        {
            _brain = GetComponent<BossBrain>();
            _outlines = new SpriteRenderer[copyPictures.Length];
            for (int i = 0; i < copyPictures.Length; i++)
            {
                Transform outline = copyPictures[i].transform.Find("Outline");
                if (outline != null) _outlines[i] = outline.GetComponent<SpriteRenderer>();
            }
        }

        public void Arm(in EnemyContext context)
        {
            _seed = Random.value * 100f;
            _spot = config.spots.Length / 2;
            _brain.AnchorX = config.spots[_spot];
            _hidden = false;
            Dismiss();
            ShowMists(false);
        }

        /// <summary>Into the mist for <paramref name="hidden"/> seconds, then back at another spot among its copies.</summary>
        public IEnumerator Shuffle(float hidden)
        {
            _hidden = true;
            ShowMists(true);
            for (float t = 0f; t < hidden; t += Time.deltaTime) yield return null;

            int spot = Random.Range(0, config.spots.Length - 1);
            if (spot >= _spot) spot++;
            _spot = spot;
            _brain.AnchorX = config.spots[spot];
            for (int s = 0, c = 0; s < config.spots.Length && c < copies.Length; s++)
            {
                if (s == spot) continue;
                copies[c].localPosition = new Vector3(config.spots[s] - config.spots[spot], 0f, 0f);
                copies[c++].gameObject.SetActive(true);
            }
            for (float t = 0f; t < config.mistLinger; t += Time.deltaTime) yield return null;
            ShowMists(false);
            _hidden = false;
        }

        /// <summary>The copies fade away (before it drops, or when it dies).</summary>
        public void Dismiss()
        {
            foreach (Transform copy in copies) copy.gameObject.SetActive(false);
        }

        void ShowMists(bool show)
        {
            for (int i = 0; i < mists.Length; i++)
                mists[i].SetActive(show && (i == 0 || Shown(i - 1)));
        }

        void OnDisable() => _hidden = false;

        void LateUpdate()
        {
            bool warned = warning.activeSelf, core = coreMarker.activeSelf;
            float t = Time.time * config.flickerSpeed;
            for (int i = 0; i < copies.Length; i++)
            {
                if (!Shown(i)) continue;
                if (copyWarnings[i].activeSelf != warned) copyWarnings[i].SetActive(warned);
                // The copies' weak points glow when the real one's does, so they give nothing away.
                if (copyCores[i].activeSelf != core) copyCores[i].SetActive(core);
                Color c = config.copyTint;
                c.a = config.copyAlpha * (1f - config.flicker * Mathf.PerlinNoise(t, _seed + i * 5.1f));
                copyPictures[i].color = c;
                if (_outlines[i] == null) continue;
                Color edge = _outlines[i].color;
                edge.a = c.a;
                _outlines[i].color = edge;
            }
        }
    }
}
