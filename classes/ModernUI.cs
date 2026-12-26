using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CinnamonMenu.Classes
{
    public class MenuTheme
    {
        public string Name;
        public Color PanelTop, PanelBottom;
        public Color SurfaceTop, SurfaceBottom;
        public Color AccentTop, AccentBottom;
        public Color TextPrimary, TextMuted, TextOnAccent;
        public Color Danger;
        public bool Light;

        public Color Accent => Color.Lerp(AccentTop, AccentBottom, 0.35f);

        public Color PanelBorderTop => Light ? new Color(0f, 0f, 0f, 0.18f) : new Color(1f, 1f, 1f, 0.17f);
        public Color PanelBorderBottom => Light ? new Color(0f, 0f, 0f, 0.07f) : new Color(1f, 1f, 1f, 0.055f);
        public Color SurfaceBorderTop => Light ? new Color(0f, 0f, 0f, 0.12f) : new Color(1f, 1f, 1f, 0.11f);
        public Color SurfaceBorderBottom => Light ? new Color(0f, 0f, 0f, 0.055f) : new Color(1f, 1f, 1f, 0.045f);
        public Color Glow => new Color(Accent.r, Accent.g, Accent.b, Light ? 0.11f : 0.17f);
        public Color Shadow => new Color(0f, 0f, 0f, Light ? 0.28f : 0.55f);
        public Color ActiveBorderTop => new Color(1f, 1f, 1f, 0.42f);
        public Color ActiveBorderBottom => new Color(1f, 1f, 1f, 0.16f);
        public Color DangerFillTop => Color.Lerp(SurfaceTop, Danger, 0.14f);
        public Color DangerFillBottom => Color.Lerp(SurfaceBottom, Danger, 0.10f);
        public Color DangerBorderTop => new Color(Danger.r, Danger.g, Danger.b, 0.40f);
        public Color DangerBorderBottom => new Color(Danger.r, Danger.g, Danger.b, 0.16f);
        public Color KnobTrackOn => new Color(TextOnAccent.r, TextOnAccent.g, TextOnAccent.b, 0.28f);
        public Color KnobTrackOff => new Color(TextPrimary.r, TextPrimary.g, TextPrimary.b, 0.12f);

        public MenuTheme(string name, uint panelTop, uint panelBottom, uint surfaceTop, uint surfaceBottom,
            uint accentTop, uint accentBottom, uint textPrimary, uint textMuted, uint textOnAccent, uint danger, bool light)
        {
            Name = name;
            Light = light;

            PanelTop = Hex(panelTop);
            PanelBottom = Hex(panelBottom);
            SurfaceTop = Hex(surfaceTop);
            SurfaceBottom = Hex(surfaceBottom);
            AccentTop = Hex(accentTop);
            AccentBottom = Hex(accentBottom);
            TextPrimary = Hex(textPrimary);
            TextMuted = Hex(textMuted);
            TextOnAccent = Hex(textOnAccent);
            Danger = Hex(danger);

            PanelTop.a = 0.97f;
            PanelBottom.a = 0.965f;
            SurfaceTop.a = 0.95f;
            SurfaceBottom.a = 0.95f;
        }

        private static Color Hex(uint rgb)
        {
            return new Color(
                ((rgb >> 16) & 0xFF) / 255f,
                ((rgb >> 8) & 0xFF) / 255f,
                (rgb & 0xFF) / 255f,
                1f);
        }
    }

    public class ThemeSprites
    {
        public Sprite Panel;
        public Sprite Surface;
        public Sprite SurfaceSmall;
        public Sprite Active;
        public Sprite Danger;
        public Sprite Pill;
    }

    public static class ModernUI
    {
        public const float UnitScale = 0.001f;

        public static readonly MenuTheme[] Themes = new MenuTheme[]
        {
            new MenuTheme("Cinnamon",      0x3A140E, 0x1C0906, 0x5C2016, 0x45160F, 0xF2D2A4, 0xE4AB78, 0xFFF4E4, 0xD0A88C, 0x3A120C, 0xFF7A63, false),
            new MenuTheme("Midnight",      0x0E1626, 0x060A12, 0x17233A, 0x0F182B, 0x6AA8FF, 0x2F6BFF, 0xF2F6FF, 0x8FA3C4, 0x061021, 0xFF5A6E, false),
            new MenuTheme("Neon Grape",    0x1A1026, 0x0B0612, 0x261838, 0x180F26, 0xC084FC, 0x8B3DFF, 0xF8F3FF, 0xA999C4, 0x12061F, 0xFF5C8A, false),
            new MenuTheme("Cyber Lime",    0x10150A, 0x070A05, 0x1A2410, 0x10180A, 0xD4FF4D, 0x9BE600, 0xF4FFE6, 0x9DAF88, 0x0A1003, 0xFF625C, false),
            new MenuTheme("Crimson",       0x1E0D10, 0x0B0506, 0x2C1418, 0x1B0C0F, 0xFF6B78, 0xE11D3C, 0xFFF3F4, 0xC29AA0, 0x1B0508, 0xFFB020, false),
            new MenuTheme("Oceanic",       0x071A22, 0x030B10, 0x0E2A36, 0x081C25, 0x5CE1E6, 0x1CA7B8, 0xECFEFF, 0x86B6BF, 0x032026, 0xFF6B6B, false),
            new MenuTheme("Sunset",        0x24121B, 0x10070D, 0x341C28, 0x22121C, 0xFFB25C, 0xFF5E7E, 0xFFF5EF, 0xC7A6AF, 0x210812, 0xFF4D6D, false),
            new MenuTheme("Glacier",       0x14202B, 0x080E14, 0x1E2E3D, 0x131F2B, 0xBFE6FF, 0x6CB8FF, 0xF4FAFF, 0x9BB3C6, 0x08141F, 0xFF6F7D, false),
            new MenuTheme("Royal Gold",    0x1A1408, 0x0B0803, 0x2A2110, 0x1A1409, 0xFFE08A, 0xE5A91E, 0xFFF9E8, 0xC2B18B, 0x1A1203, 0xFF5B5B, false),
            new MenuTheme("Emerald",       0x0B1B14, 0x040C08, 0x122C20, 0x0B1D15, 0x6EF7B0, 0x10B981, 0xF0FFF7, 0x8EB8A3, 0x03170F, 0xFF6B6B, false),
            new MenuTheme("Cotton Candy",  0x22122B, 0x100A17, 0x321B3D, 0x21132A, 0xFFA6E0, 0xFF6EC7, 0xFFF3FB, 0xC9A9C7, 0x230B1C, 0xFF5C7A, false),
            new MenuTheme("Monochrome",    0x18181A, 0x09090A, 0x28282C, 0x19191C, 0xFFFFFF, 0xBDBDC4, 0xFAFAFC, 0x9A9AA2, 0x0A0A0B, 0xFF5C5C, false),
            new MenuTheme("Vaporwave",     0x1D1030, 0x0A0517, 0x2C1A48, 0x1B0F2E, 0x4DE8FF, 0xFF5CD6, 0xFDF2FF, 0xB59BC9, 0x12061F, 0xFF6FAE, false),
            new MenuTheme("Amber",         0x1E1408, 0x0C0803, 0x2F1F0D, 0x1E1408, 0xFFD166, 0xFF9E2C, 0xFFF8EC, 0xC7AB86, 0x1C1002, 0xFF6A5A, false),
            new MenuTheme("Blood Moon",    0x210A0D, 0x0C0305, 0x331116, 0x200A0E, 0xFF7B8A, 0xD7263D, 0xFFF0F1, 0xC59CA1, 0x1E0508, 0xFFB84D, false),
            new MenuTheme("Arctic",        0xFFFFFF, 0xE8EEF7, 0xF7FAFF, 0xE9F0FA, 0x5CA8FF, 0x2563EB, 0x0F172A, 0x64748B, 0x061426, 0xFF3B4E, true),
            new MenuTheme("Paper",         0xFFFBF2, 0xF2EBDD, 0xFFF8EC, 0xEFE5D2, 0xFF8A4C, 0xE85D2A, 0x1B1712, 0x7A6E60, 0x1B1208, 0xD6453A, true),
            new MenuTheme("Toxic",         0x13170A, 0x070A03, 0x1E240F, 0x12170A, 0xF2FF5C, 0xC6E600, 0xF8FFE8, 0xA8B77A, 0x0E1202, 0xFF5A5A, false),
            new MenuTheme("Cobalt",        0x0D1526, 0x050A14, 0x15233F, 0x0D172B, 0x7DB7FF, 0x2D6CFF, 0xEEF5FF, 0x8CA2C4, 0x061224, 0xFF5F6D, false),
            new MenuTheme("Aurora",        0x0B1A1E, 0x070A14, 0x122A30, 0x0C1722, 0x6BFFC2, 0x7C6BFF, 0xF2FFFB, 0x93B6BC, 0x041414, 0xFF5F7A, false),
        };

        private static readonly Dictionary<int, ThemeSprites> themeSpriteCache = new Dictionary<int, ThemeSprites>();
        private static TMP_FontAsset regularFont;
        private static TMP_FontAsset boldFont;
        private static bool fontsLoaded;

        public static TMP_FontAsset RegularFont { get { EnsureFonts(); return regularFont; } }
        public static TMP_FontAsset BoldFont { get { EnsureFonts(); return boldFont; } }

        private static Sprite logoSprite;

        public const float LogoAspect = 2.1695f;

        public static Sprite LogoSprite
        {
            get
            {
                if (logoSprite == null)
                    logoSprite = LoadLogo();
                return logoSprite;
            }
        }

        private static Sprite LoadLogo()
        {
            using (System.IO.Stream stream = typeof(ModernUI).Assembly.GetManifestResourceStream("CinnamonMenu.cinnamon_logo.png"))
            using (System.IO.MemoryStream buffer = new System.IO.MemoryStream())
            {
                stream.CopyTo(buffer);
                Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                texture.LoadImage(buffer.ToArray());
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.filterMode = FilterMode.Trilinear;
                texture.hideFlags = HideFlags.HideAndDontSave;
                return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            }
        }

        public static Color Alpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        public static ThemeSprites GetSprites()
        {
            return GetSprites(Settings.currentThemeIndex, Settings.CurrentTheme);
        }

        public static ThemeSprites GetSprites(MenuTheme theme)
        {
            int index = Array.IndexOf(Themes, theme);
            return GetSprites(index >= 0 ? index : Settings.currentThemeIndex, theme);
        }

        private static ThemeSprites GetSprites(int themeIndex, MenuTheme theme)
        {
            int key = Mathf.Clamp(themeIndex, 0, Themes.Length - 1);
            if (themeSpriteCache.TryGetValue(key, out ThemeSprites cached))
                return cached;

            ThemeSprites sprites = new ThemeSprites
            {
                Panel = FlatSprite(theme.PanelTop),
                Surface = FlatSprite(theme.SurfaceTop),
                SurfaceSmall = FlatSprite(theme.SurfaceTop),
                Active = FlatSprite(theme.AccentTop),
                Danger = FlatSprite(theme.DangerFillTop),
                Pill = FlatSprite(theme.SurfaceBottom),
            };

            themeSpriteCache[key] = sprites;
            return sprites;
        }

        public static Image CreateImage(Transform parent, string name, Sprite sprite, Color color,
            float x, float y, float width, float height, bool sliced)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);

            Image image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            image.raycastTarget = false;
            return image;
        }

        public static TextMeshProUGUI CreateText(Transform parent, string name, string text,
            float x, float y, float width, float height, float fontSize, Color color,
            TextAlignmentOptions alignment, bool bold)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            TMP_FontAsset font = bold ? BoldFont : RegularFont;
            if (font != null)
                tmp.font = font;
            tmp.text = text ?? string.Empty;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.richText = true;
            tmp.fontStyle = FontStyles.Italic;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            tmp.extraPadding = true;
            return tmp;
        }

        private static void EnsureFonts()
        {
            if (fontsLoaded)
                return;
            fontsLoaded = true;

            boldFont = TryCreateFont("Arial", "Bold") ?? TryCreateFont("Segoe UI", "Bold");
            regularFont = TryCreateFont("Arial", "Regular") ?? TryCreateFont("Segoe UI", "Regular");

            if (boldFont == null)
                boldFont = regularFont;
            if (regularFont == null)
                regularFont = boldFont;
        }

        private static TMP_FontAsset TryCreateFont(string familyName, string styleName)
        {
            try
            {
                TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(familyName, styleName, 90);
                if (asset != null)
                {
                    asset.isMultiAtlasTexturesEnabled = true;
                    return asset;
                }
            }
            catch (Exception)
            {
            }
            return null;
        }

        private static Sprite FlatSprite(Color color)
        {
            Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            texture.hideFlags = HideFlags.HideAndDontSave;

            Color[] pixels = new Color[16];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color(color.r, color.g, color.b, 1f);

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
        }
    }
}
