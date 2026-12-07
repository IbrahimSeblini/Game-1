using UnityEngine;

namespace Game
{
    /// <summary>Shows something (the Lander's pad of light) only while the enemy holds still.</summary>
    public class ShowWhileHolding : MonoBehaviour
    {
        [SerializeField] GameObject shown;

        IHoldsStill _hold;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        void OnEnable() => shown.SetActive(false);

        void Update()
        {
            if (shown.activeSelf != _hold.IsHolding) shown.SetActive(_hold.IsHolding);
        }
    }
}
