using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

sealed partial class City
{
    RenderTarget2D picture = null!, glow = null!;
    readonly BlendState highlight = new()
    {
        ColorBlendFunction=BlendFunction.ReverseSubtract,
        ColorSourceBlend=Blend.One, ColorDestinationBlend=Blend.One,
        AlphaSourceBlend=Blend.Zero, AlphaDestinationBlend=Blend.One
    };
    int crt = 1, planTick;
    static readonly string[] DisplayModes = ["Aus", "Sanft", "Stark"];
    static readonly Color[] Prints = [
        new(230,66,93), new(60,164,242), new(31,196,150), new(157,99,236),
        new(244,172,45), new(245,115,64), new(43,186,208), new(122,123,231),
        new(231,96,165), new(218,155,63), new(131,191,73), new(205,74,69)];

    void CityPlan()
    {
        // A seamless diagonal pan on the same atlas as the board.
        int step = planTick / 5;
        for (int y = -(step / 2 % 480); y < 720; y += 480)
            for (int x = -(step % 640); x < 1200; x += 640)
            {
                Sprite(0,2388,320,240,x,y,2);
                for (int lane=0;lane<3;lane++)
                {
                    int u=(step*2+lane*173)%640;
                    int v=(960-u)%480;
                    // Travel along the plan's diagonal avenues.
                    Box(x+u,y+v/3+lane*160,4,2,(lane==1 ? mint : gold)*.56f);
                }
            }
    }

    void FinishFrame()
    {
        batch.End();
        if (crt == 0) return;
        GraphicsDevice.SetRenderTarget(glow);
        batch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp);
        batch.Draw(picture, glow.Bounds, Color.White);
        batch.End();
        // Threshold the quarter-size bloom buffer before linear upsampling.
        batch.Begin(blendState: highlight);
        Box(0,0,glow.Width,glow.Height,new Color(158,158,158));
        batch.End();
#if GALLERY
        GraphicsDevice.SetRenderTarget(galleryOutput);
#else
        GraphicsDevice.SetRenderTarget(null);
#endif
        GraphicsDevice.Clear(Color.Black);
        var viewport = GraphicsDevice.Viewport;
        float scale = Math.Min(viewport.Width / 1200f, viewport.Height / 720f);
        var transform = Matrix.CreateScale(scale,scale,1);
        batch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, transformMatrix: transform);
        // Keep channel fringes faint so one-pixel glyphs retain their stems.
        int fringe = 28 * crt;
        var center = new Color(255-fringe,255,255-fringe);
        var red = new Color(fringe,0,0);
        var cyan = new Color(0,0,fringe);
        for (int y = 0; y < 720; y += 4)
        {
            float v = (y-358)/360f;
            int inset = (int)Math.Round(v*v*4*crt);
            var dst = new Rectangle(inset,y,1200-2*inset,4);
            var src = new Rectangle(0,y,1200,4);
            batch.Draw(picture,dst,src,center);
            dst.X -= crt;
            batch.Draw(picture,dst,src,red);
            dst.X += 2*crt;
            batch.Draw(picture,dst,src,cyan);
        }
        batch.End();
        batch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, transformMatrix: transform);
        batch.Draw(glow,picture.Bounds,new Color(255,255,255,46*crt));
        batch.End();
        batch.Begin(samplerState: SamplerState.PointClamp,transformMatrix: transform);
        batch.Draw(harbor,picture.Bounds,new Rectangle(980,0,1,720),Color.White * (.5f*crt));
        batch.End();
    }

}
