using UnityEngine;

namespace SevenKeys
{
    public static class GemArt
    {
        static readonly Color32[] colors = {
            new Color32(255,79,56,255), new Color32(255,192,33,255),
            new Color32(38,211,123,255), new Color32(49,128,255,255),
            new Color32(168,88,255,255), new Color32(87,233,255,255),
            new Color32(42,36,58,255)
        };
        static readonly Texture2D[] icons = new Texture2D[DragonPuzzle.Count];
        public static Color Tint(Gem gem) => colors[(int)gem];

        public static Texture2D Icon(Gem gem)
        {
            int i = (int)gem;
            if (icons[i]) return icons[i];
            const int size = 96;
            var icon = new Texture2D(size, size, TextureFormat.RGBA32, true);
            icon.hideFlags = HideFlags.HideAndDontSave;
            icon.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + .5f) / 48 - 1, v = (y + .5f) / 48 - 1;
                float radius = Mathf.Sqrt(u*u + v*v);
                float gloss = Mathf.Exp(-16 * ((u+.31f)*(u+.31f) + (v-.45f)*(v-.45f)));
                Color c = Color.Lerp(Tint(gem) * (.88f + .28f*v), Color.white,
                    .85f*gloss + .36f*Mathf.Pow(radius, 8));
                if (Mathf.Abs(u) + Mathf.Abs(v)*.68f < .23f && Mathf.Abs(u)+Mathf.Abs(v)*.68f > .16f)
                    c = new Color(1,.97f,.84f);
                c.a = Mathf.Clamp01((1 - radius) * 48);
                icon.SetPixel(x,y,c);
            }
            icon.Apply(true, true);
            return icons[i] = icon;
        }
    }
}
