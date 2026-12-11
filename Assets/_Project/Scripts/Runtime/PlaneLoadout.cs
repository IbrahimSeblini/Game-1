using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Puts the chosen plane (Fleet screen, saved in the profile) on the player ship as a level starts: its pictures,
    /// main gun, handling, and its own parts (special, extra guns); every other plane's parts are switched off.
    /// Runs before every other part of the ship, so they start with the plane's values.
    /// </summary>
    [DefaultExecutionOrder(-60)]
    public class PlaneLoadout : MonoBehaviour
    {
        [Serializable]
        public struct Kit
        {
            public PlaneDefinition plane;
            [Tooltip("Switched on only when this plane is flown.")]
            public Behaviour[] parts;
            [Tooltip("Shown only when this plane is flown (its engine glows...).")]
            public GameObject[] objects;
            [Tooltip("The part that is its special (an ISpecialAbility).")]
            public MonoBehaviour special;
        }

        [SerializeField] PlaneCatalog catalog;
        [SerializeField] HeroFrames frames;
        [SerializeField] OutlineFrames outline;
        [SerializeField] PlayerWeapon gun;
        [SerializeField] PowerLevel power;
        [SerializeField] PlayerHealth health;
        [SerializeField] Kit[] kits = Array.Empty<Kit>();

        PlaneDefinition _plane;
        ISpecialAbility _special;

        /// <summary>The plane flown this level.</summary>
        public PlaneDefinition Plane { get { Apply(); return _plane; } }
        /// <summary>Its special (null if it has none).</summary>
        public ISpecialAbility Special { get { Apply(); return _special; } }

        void Awake() => Apply();

        /// <summary>Done once, on Awake or when another part asks first.</summary>
        void Apply()
        {
            if (_plane != null) return;
            _plane = catalog.Find(Profile.SelectedPlane);
            if (_plane.allFrames != null && _plane.allFrames.Length > 0)
            {
                frames.Use(_plane.level, _plane.halfLeft, _plane.fullLeft, _plane.halfRight, _plane.fullRight);
                outline.Use(_plane.allFrames, _plane.outlines);
            }
            if (_plane.gun != null)
            {
                gun.Use(_plane.gun);
                power.Use(_plane.gun);
            }
            health.PlaneHealth = _plane.health;
            health.HitRadiusScale = _plane.hitboxScale;
            foreach (Kit kit in kits)
            {
                bool flown = kit.plane == _plane;
                foreach (Behaviour part in kit.parts) part.enabled = flown;
                foreach (GameObject shown in kit.objects) shown.SetActive(flown);
                if (flown) _special = kit.special as ISpecialAbility;
            }
        }
    }
}
