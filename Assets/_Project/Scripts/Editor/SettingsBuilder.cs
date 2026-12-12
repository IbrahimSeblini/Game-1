using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// The Settings window (owner 2026-12-12: everything a phone needs), on the title and in the pause menu: one big
    /// button per setting, each press moving it to its next choice, then Back.
    /// </summary>
    static class SettingsBuilder
    {
        static readonly Vector2 Middle = new(0.5f, 0.5f);
        static readonly Vector2 RowSize = new(500, 76);
        const float FirstRowY = 260f, RowStep = 92f;

        static readonly (SettingButton.Kind kind, string name)[] Rows =
        {
            (SettingButton.Kind.Music, "Music"), (SettingButton.Kind.Sounds, "Sounds"),
            (SettingButton.Kind.Vibration, "Vibration"), (SettingButton.Kind.ScreenShake, "ScreenShake"),
            (SettingButton.Kind.FrameRate, "FrameRate"), (SettingButton.Kind.Difficulty, "Difficulty")
        };

        /// <param name="owner">The menu it opens from, which closes it too (the pause menu); null on the title.</param>
        public static void Window(UiFactory ui, RectTransform area, GameObject host, Button open, GameObject owner)
        {
            GameObject window = LevelUiBuilder.Menu(ui, area, "SettingsPanel", new Vector2(0, 0), new Vector2(640, 900),
                "SETTINGS", new Vector2(0, 390));
            for (int i = 0; i < Rows.Length; i++)
                Row(ui, window.transform, Rows[i].kind, Rows[i].name, new Vector2(0, FirstRowY - RowStep * i));
            Button back = ui.Button(window.transform, "Back", Middle, new Vector2(0, -340), new Vector2(300, 80), 30);
            LevelBuilder.Set(host.AddComponent<SettingsPanel>(), ("panel", window), ("openButton", open),
                ("backButton", back), ("owner", owner));
        }

        /// <summary>One setting's button; also used alone on the title for the difficulty.</summary>
        public static Button Row(UiFactory ui, Transform parent, SettingButton.Kind kind, string name, Vector2 position,
            Vector2? size = null, int fontSize = 26)
        {
            Button button = ui.Button(parent, name, Middle, position, size ?? RowSize, fontSize);
            LevelBuilder.Set(button.gameObject.AddComponent<SettingButton>(), ("kind", (int)kind), ("button", button),
                ("label", button.GetComponentInChildren<TMP_Text>()));
            return button;
        }
    }
}
