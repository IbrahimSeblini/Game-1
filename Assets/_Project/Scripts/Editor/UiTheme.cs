using System;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// One look for the whole interface: the colours and frame shapes <see cref="UiArt"/> draws the kit from, and the
    /// colours every screen builder uses. Interface units: one pixel of a 720 x 1280 screen.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/UI Theme")]
    public class UiTheme : ScriptableObject
    {
        [Serializable]
        public struct Frame
        {
            [Tooltip("Dark line round the outside.")] public int outline;
            [Tooltip("The lit / shaded rim inside it.")] public int bevel;
            [Tooltip("Dark line between the rim and the inner line.")] public int gap;
            [Tooltip("Thin coloured line round the body (0 for none).")] public int line;
        }

        [Serializable]
        public struct ButtonLook
        {
            public Color edgeLit, edge, body, top, bottom, stud;
        }

        [Header("Text colours (the fonts are a separate choice: UiFontSet)")]
        [Tooltip("Headings, titles, the power pips and the progress bar.")]
        public Color accent;
        public Color ink, dim, alarm;

        [Header("Outlines and corners")]
        public Color outline;
        public int panelCut = 14, plateCut = 8, buttonCut = 10, bannerCut = 18, socketCut = 38;

        [Header("Menu panels")]
        public Frame panelFrame;
        [Tooltip("The rim: lit side outer / inner half, shaded side outer / inner half.")]
        public Color rimLight, rim, rimDark;
        public Color lineLit, line;
        [Tooltip("The panel's body (its alpha lets the game show through).")]
        public Color body;
        public bool rivets;
        public Color rivetLight, rivet, rivetDark;
        [Tooltip("Bright marks on the rim at the four cut corners.")]
        public bool cornerMarks;
        public Color cornerMark;

        [Header("Plates (HUD gauges) and cards (hangar)")]
        public Color plateEdgeLit, plateEdge, plateBody, cardBody;

        [Header("Heading banner")]
        public Color bannerTop, banner, bannerBottom;

        [Header("Buttons")]
        public Frame buttonFrame;
        public bool studs;
        public ButtonLook normal, hover, pressed, disabled, current;

        [Header("Gauges")]
        public Color trackEdgeLit, trackEdge, trackBody;
        public Color health, emptyPip, bossFill;

        [Header("Star Lance and Disc Laser sockets")]
        public Color socketLine, socketBody, lanceCharge, lanceGlow, laserCharge, laserGlow;

        [Header("Screens")]
        [Tooltip("Over the game behind a menu.")] public Color menuDim;
        [Tooltip("The sides of a landscape screen.")] public Color backdrop;
    }
}
