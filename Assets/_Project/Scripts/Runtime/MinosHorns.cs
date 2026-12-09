using UnityEngine;

namespace Game
{
    /// <summary>
    /// Lightning crackles between Admiral Minos's horns while his eye beam is marked and while it fires: the beam's
    /// warning, seen from anywhere on screen.
    /// </summary>
    [RequireComponent(typeof(ColumnWarning))]
    public class MinosHorns : MonoBehaviour
    {
        [SerializeField] GameObject lightning;
        [Tooltip("Lit while the beam is only marked (his eye charging).")]
        [SerializeField] GameObject eyeGlow;

        ColumnWarning _beam;

        void Awake() => _beam = GetComponent<ColumnWarning>();

        void OnDisable()
        {
            lightning.SetActive(false);
            eyeGlow.SetActive(false);
        }

        void LateUpdate()
        {
            bool marked = _beam.Active, firing = _beam.Firing;
            if (lightning.activeSelf != (marked || firing)) lightning.SetActive(marked || firing);
            if (eyeGlow.activeSelf != marked) eyeGlow.SetActive(marked);
        }
    }
}
