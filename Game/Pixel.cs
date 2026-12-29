using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// Five columns per glyph, least significant bit at the top.
static class Pixel
{
    const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789+-$%/.:[]!? ,Ø·±↔()ÄÖÜ";
    const string Columns =
        "7E0909097E 7F49494936 3E41414122 7F4141221C 7F49494941 7F09090901 " +
        "3E41495172 7F0808087F 00417F4100 204040403F 7F08142241 7F40404040 " +
        "7F020C027F 7F0408107F 3E4141413E 7F09090906 3E4151215E 7F09192946 " +
        "2649494932 01017F0101 3F4040403F 1F2040201F 7F2018207F 6314081463 " +
        "0304780403 6151494543 3E5149453E 00427F4000 6251494946 2241494936 " +
        "1814127F10 2745454539 3E49494932 0161190503 3649494936 264949493E " +
        "08083E0808 0808080808 244A7F5224 2313086462 6010080403 0060600000 " +
        "0036360000 007F414100 0041417F00 00005F0000 0201590906 0000000000 " +
        "0040301000 7E6151493F 0008080800 44445F4444 081C081C08 001C224100 0041221C00 " +
        "7815141578 3845444538 3C4140413C";

    // Use the free strip between HUD icons and cards so every sprite can share one batch.
    const int GlyphRow = 910;
    public static readonly Rectangle Solid = new(319, GlyphRow, 1, 1);

    public static SpriteFont Create(Texture2D atlas)
    {
        var bytes = Convert.FromHexString(Columns.Replace(" ", ""));
        var pixels = new Color[atlas.Width * 7];
        var bounds = new List<Rectangle>();
        var crops = new List<Rectangle>();
        var kern = new List<Vector3>();
        var chars = Alphabet.Order().ToList();
        foreach (char ch in chars)
        {
            int index = Alphabet.IndexOf(ch) * 5;
            for (int i = 0; i < 5; i++)
                for (int y = 0; y < 7; y++)
                    if ((bytes[index + i] & (1 << y)) != 0) pixels[index + i + y * atlas.Width] = Color.White;
            bounds.Add(new(index, GlyphRow, 5, 7));
            crops.Add(new(0, 0, 5, 7));
            kern.Add(new(0, 5, 1));
        }
        pixels[Solid.X] = Color.White;
        atlas.SetData(0, new Rectangle(0, GlyphRow, atlas.Width, 7), pixels, 0, pixels.Length);
        return new SpriteFont(atlas, bounds, crops, chars, 9, 0, kern, '?');
    }
}
