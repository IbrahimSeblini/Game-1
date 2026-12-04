using UnityEngine;

namespace Game
{
    public class MuzzleFlash : MonoBehaviour
    {
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] GameObject flash;
        [SerializeField] float duration = 0.045f;

        float _timer;

        void Awake() => flash.SetActive(false);

        void OnEnable() => weapon.Fired += Show;

        void OnDisable() => weapon.Fired -= Show;

        void Show()
        {
            _timer = duration;
            flash.SetActive(true);
        }

        void Update()
        {
            if (_timer <= 0f) return;
            _timer -= Time.deltaTime;
            if (_timer <= 0f) flash.SetActive(false);
        }
    }
}
