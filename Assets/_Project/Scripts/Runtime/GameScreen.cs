using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// Draws the game camera into a texture of exactly the play-area shape (sharp pixels at a whole multiple),
    /// shows it in the middle of the screen and sizes the interface to match. Works for landscape PC and portrait phone.
    /// </summary>
    public class GameScreen : MonoBehaviour
    {
        [SerializeField] DisplayConfig config;
        [SerializeField] Camera gameCamera;
        [SerializeField] RawImage view;
        [SerializeField] CanvasScaler scaler;

        RenderTexture _texture;
        Vector2Int _screen;

        /// <summary>Screen pixels per interface unit; the play area is referenceWidth x referenceHeight units.</summary>
        public float Fit { get; private set; } = 1f;

        void Awake()
        {
            gameCamera.orthographic = true;
            gameCamera.orthographicSize = config.WorldHeight / 2f;
            Apply();
        }

        void Update()
        {
            if (Screen.width != _screen.x || Screen.height != _screen.y) Apply();
        }

        void Apply()
        {
            _screen = new Vector2Int(Screen.width, Screen.height);
            Fit = Mathf.Max(0.01f, Mathf.Min(_screen.x / (float)config.referenceWidth,
                _screen.y / (float)config.referenceHeight));
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = Fit;

            int multiple = Mathf.Clamp(Mathf.CeilToInt(Fit - 0.01f), 1, config.maxSupersample);
            int width = config.referenceWidth * multiple, height = config.referenceHeight * multiple;
            if (_texture != null && _texture.width == width && _texture.height == height) return;

            Release();
            _texture = new RenderTexture(width, height, 16, RenderTextureFormat.ARGB32)
            {
                name = "GameView",
                filterMode = FilterMode.Bilinear,
                useMipMap = false
            };
            _texture.Create();
            gameCamera.targetTexture = _texture;
            view.texture = _texture;
        }

        /// <summary>Converts a pointer movement in screen pixels to world units.</summary>
        public Vector2 ScreenDeltaToWorld(Vector2 delta) => delta / (Fit * config.pixelsPerUnit);

        void Release()
        {
            if (_texture == null) return;
            // When the level unloads, the camera may already be gone.
            if (gameCamera != null) gameCamera.targetTexture = null;
            _texture.Release();
            Destroy(_texture);
            _texture = null;
        }

        void OnDestroy() => Release();
    }
}
