using UnityEngine;

namespace Game
{
    /// <summary>The gold chime whenever gold is spent on this screen (Hangar, Fleet).</summary>
    public class PurchaseSound : MonoBehaviour
    {
        [SerializeField] SoundBank bank;
        [SerializeField] AudioSource source;

        void OnEnable() => Profile.Spent += OnSpent;
        void OnDisable() => Profile.Spent -= OnSpent;

        void OnSpent(int amount)
        {
            if (amount > 0 && bank.gold.clip != null) source.PlayOneShot(bank.gold.clip, bank.gold.volume * GameSettings.Sounds);
        }
    }
}
