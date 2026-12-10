using Android.Content.Res;
using Android.Graphics;
using Aetherion.Experiments.Rendering;

namespace Aetherion.Experiments.AndroidGraphics;

// Asset adapter only: region, anchors and target dimensions originate in the shared scene.
internal static class NativeAtlas
{
    public static byte[] Prepare(AssetManager assets)
    {
        using var treeStream=assets.Open("live-trees.png");
        using var forestStream=assets.Open("forest-kit.png");
        using var options=new BitmapFactory.Options { InScaled=false,InPremultiplied=false };
        using var trees=BitmapFactory.DecodeStream(treeStream,null,options) ?? throw new InvalidOperationException("Tree atlas unavailable");
        using var forest=BitmapFactory.DecodeStream(forestStream,null,options) ?? throw new InvalidOperationException("Forest atlas unavailable");
        var result=VoxelScene.SpriteTexture();
        foreach(var region in VoxelScene.TreeRegions())
        {
            var source=region.SourceAtlas==0 ? trees : forest;
            if(region.SourceX+region.SourceWidth>source.Width || region.SourceY+region.SourceHeight>source.Height)
                throw new InvalidOperationException("Sprite crop exceeds source");
            for(var y=0;y<region.Height;y++)
            for(var x=0;x<region.Width;x++)
            {
                // Nearest sampling at destination pixel centers, no interpolated artwork.
                var sx=region.SourceX+(2*x+1)*region.SourceWidth/(2*region.Width);
                var sy=region.SourceY+(2*y+1)*region.SourceHeight/(2*region.Height);
                var argb=unchecked((uint)source.GetPixel(sx,sy).ToArgb());
                var i=((region.Y+y)*VoxelScene.SpriteAtlasWidth+region.X+x)*4;
                result[i]=(byte)(argb>>16);result[i+1]=(byte)(argb>>8);
                result[i+2]=(byte)argb;result[i+3]=(byte)(argb>>24);
            }
        }
        return result;
    }
}
