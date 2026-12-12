using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The outro after the end card (owner 2026-12-12): art of the universe the game never showed, one picture at a
    /// time with a line of credits under it, over the interlude music.
    /// </summary>
    public class CreditsRoll : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] Image picture;
        [SerializeField] TMP_Text caption;
        [SerializeField] Sprite[] slides;
        [SerializeField] string[] lines;
        [SerializeField] AudioSource music;
        [Min(0.5f)] [SerializeField] float slideTime = 3f;
        [Min(0)] [SerializeField] float fadeTime = 0.4f;

        public IEnumerator Play()
        {
            gameObject.SetActive(true);
            if (music != null && music.clip != null)
            {
                music.volume = GameSettings.Music;
                music.Play();
            }
            for (int i = 0; i < lines.Length; i++)
            {
                picture.sprite = slides.Length > 0 ? slides[i % slides.Length] : null;
                picture.enabled = picture.sprite != null;
                caption.text = lines[i];
                yield return Tween.Run(fadeTime, k => group.alpha = k);
                yield return new WaitForSeconds(Mathf.Max(0f, slideTime - 2f * fadeTime));
                yield return Tween.Run(fadeTime, k => group.alpha = 1f - k);
            }
            if (music != null) music.Stop();
        }
    }
}
