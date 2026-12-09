namespace Aetherion.Experiments.Rendering;

// Fixture entity metadata, not implemented collision/physics. Kind selects game artwork,
// radius and height describe separate candidate physical bounds.
internal readonly record struct GroveObject(int X,int Y,int Kind,int Radius,int Height);

public readonly record struct SpriteRegion(int SourceX, int SourceY, int SourceWidth, int SourceHeight,
    int X, int Y, int Width, int Height, int AnchorX, int AnchorY, int SourceAtlas = 0);

public sealed partial class VoxelScene
{
    public const int SpriteAtlasWidth = 256;
    public const int SpriteAtlasHeight = 128;
    public const int TreeVariantCount = 6;
    public const int MageKind = 10;

    // Art-only crops from the V2 live-tree atlas, with root anchors and prepared pixel dimensions.
    // See Browser/wwwroot/art/PROVENANCE.md. Resampling is an asset preparation operation;
    // each resulting artwork pixel still corresponds to one world pixel.
    public static SpriteRegion[] TreeRegions() =>
    [
        new(448, 0, 106, 160, 0, 0, 29, 44, 13, 43),
        new(276, 255, 73, 126, 40, 0, 22, 38, 11, 37),
        new(422, 255, 54, 103, 72, 0, 18, 35, 9, 34),
        new(256, 0, 96, 208, 104, 0, 21, 46, 10, 45),
        new(349, 255, 73, 126, 136, 0, 24, 42, 12, 41),
        new(530, 255, 54, 103, 176, 0, 20, 38, 10, 37),
        // V1 forest kit: bush, flower, foxglove and mushroom. Native or nearest-resampled art.
        new(584, 754, 29, 27, 0, 64, 15, 14, 7, 13, 1),
        new(763, 802, 8, 7, 24, 64, 8, 7, 4, 6, 1),
        new(171, 802, 8, 16, 40, 64, 6, 12, 2, 11, 1),
        new(226, 802, 14, 14, 56, 64, 9, 9, 4, 8, 1)
    ];

    private static readonly SpriteRegion MageRegion = new(0, 0, 0, 0, 80, 64, 16, 16, 8, 16);
    // C# supplies the temporary mage artwork; the browser asset adapter packs existing tree crops.
    public static byte[] SpriteTexture()
    {
        const int stride = SpriteAtlasWidth;
        var pixels = new byte[SpriteAtlasWidth * SpriteAtlasHeight * 4];
        void Put(int x,int y,int color)
        {
            if (x<0 || y<0 || x>=stride || y>=SpriteAtlasHeight) return;
            var i=(y*stride+x)*4;
            pixels[i]=(byte)(color>>16);
            pixels[i+1]=(byte)(color>>8);
            pixels[i+2]=(byte)color;
            pixels[i+3]=255;
        }

        // Hand-authored temporary mage sprite. '.' is transparent.
        string[] mage=
        [
            ".......p........",
            "......ppp.......",
            ".....pPpp.......",
            "....pPPppp......",
            "...ppgggppp.....",
            "..pppppppppp....",
            ".....pssp.......",
            ".....pssp....g..",
            "....ppPPpp...b..",
            "....pPggPp..gb..",
            "...ppPPPPpp..b..",
            "...pPPgPPpp..b..",
            "..ppPPPPPPpp.b..",
            "..pPPPPPPPPp.b..",
            ".ppggggggggppb..",
            "...dd....dd....."
        ];
        foreach(var (row,y) in mage.Select((r,i)=>(r,i)))
        for(var x=0;x<row.Length;x++)
        {
            var color=row[x] switch
            {
                'p'=>0x3D2D60,'P'=>0x7962AC,'g'=>0xE2B75C,'s'=>0xE0B994,
                'b'=>0x8F623D,'d'=>0x332D39,_=>-1
            };
            if(color>=0) Put(MageRegion.X+x,MageRegion.Y+y,color);
        }
        return pixels;
    }

    private void WriteSprites(Camera camera,Span<float> output)
    {
        var index=0;
        var trees = TreeRegions();
        foreach(var entity in objects)
        {
            var sprite = entity.Kind == MageKind ? MageRegion : trees[entity.Kind];
            var (width, height) = (sprite.Width, sprite.Height);
            var anchor=camera.Project(entity.X+.5f,entity.Y+.5f,1);
            // One source-artwork pixel matches the common scale. This camera-facing plane
            // has approximate depth increasing with height, not voxel-volume collision.
            var x0=anchor.X-sprite.AnchorX*camera.Scale;
            var x1=x0+width*camera.Scale;
            var y0=anchor.Y-sprite.AnchorY*camera.Scale;
            var y1=y0+height*camera.Scale;
            var near=anchor.Depth-sprite.AnchorY/camera.DepthRange;
            var far=anchor.Depth+(height-sprite.AnchorY)/camera.DepthRange;
            var u0=sprite.X/(float)SpriteAtlasWidth;var u1=(sprite.X+width)/(float)SpriteAtlasWidth;
            var v0=sprite.Y/(float)SpriteAtlasHeight;var v1=(sprite.Y+height)/(float)SpriteAtlasHeight;
            WriteVertex(output,ref index,x0,y0,near,u0,v0);
            WriteVertex(output,ref index,x1,y0,near,u1,v0);
            WriteVertex(output,ref index,x1,y1,far,u1,v1);
            WriteVertex(output,ref index,x0,y0,near,u0,v0);
            WriteVertex(output,ref index,x1,y1,far,u1,v1);
            WriteVertex(output,ref index,x0,y1,far,u0,v1);
        }
    }

    private static void WriteVertex(Span<float> output,ref int index,float x,float y,float depth,float u,float v)
    {
        output[index++]=x;output[index++]=y;output[index++]=depth;
        output[index++]=255;output[index++]=255;output[index++]=255;
        output[index++]=u;output[index++]=v;
    }
}
