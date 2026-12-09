namespace Aetherion.Experiments.Rendering;

// Fixture entity metadata, not implemented collision/physics. Kind selects game artwork,
// radius and height describe separate candidate physical bounds.
internal readonly record struct GroveObject(int X,int Y,int Kind,int Radius,int Height);

public sealed partial class VoxelScene
{
    // Original, deliberately small diagnostic pixel sprites. No scene image or AI illustration.
    // 2 trees (32x32) and 1 mage (16x16), transparent pixels remain transparent.
    public static byte[] SpriteTexture()
    {
        const int stride=64;
        var pixels=new byte[stride*stride*4];
        void Put(int x,int y,int color)
        {
            if (x<0 || y<0 || x>=stride || y>=stride) return;
            var i=(y*stride+x)*4;
            pixels[i]=(byte)(color>>16);
            pixels[i+1]=(byte)(color>>8);
            pixels[i+2]=(byte)color;
            pixels[i+3]=255;
        }

        void Ellipse(int ox,int cx,int cy,int rx,int ry,int color)
        {
            for(var y=Math.Max(0,cy-ry);y<=Math.Min(31,cy+ry);y++)
            for(var x=Math.Max(0,cx-rx);x<=Math.Min(31,cx+rx);x++)
                if((x-cx)*(x-cx)*ry*ry+(y-cy)*(y-cy)*rx*rx<=rx*rx*ry*ry)
                    Put(ox+x,y,color);
        }

        void Stroke(int ox,int x0,int y0,int x1,int y1,int radius,int color)
        {
            var n=Math.Max(Math.Abs(x1-x0),Math.Abs(y1-y0));
            for(var i=0;i<=n;i++)
            {
                var x=n==0?x0:x0+(x1-x0)*i/n;
                var y=n==0?y0:y0+(y1-y0)*i/n;
                Ellipse(ox,x,y,radius,radius,color);
            }
        }

        for(var kind=0;kind<2;kind++)
        {
            var ox=kind*32;
            var dark=kind==0?0x194C3B:0x16483F;
            var mid=kind==0?0x357F4C:0x287D61;
            var light=kind==0?0x6EAB55:0x5FAE78;
            var gold=kind==0?0xA6CB71:0x88CBA0;
            // Gnarled roots, tapering trunk and branches.
            Stroke(ox,16,30,11,30,1,0x44332F);
            Stroke(ox,16,29,22,30,1,0x44332F);
            Stroke(ox,16,30,15,20,2,0x51392C);
            Stroke(ox,15,20,17,13,1,0x62422F);
            Stroke(ox,15,22,8,16,1,0x60412F);
            Stroke(ox,16,20,23,14,1,0x63442F);
            Stroke(ox,15,29,14,23,1,0x93633F);
            Stroke(ox,16,29,16,24,1,0x795139);
            // Overlapping irregular canopy clusters, dark silhouette first.
            (int X,int Y,int R,int H)[] clusters=
            [(8,13,7,5),(21,13,8,6),(15,8,9,7),(8,7,5,4),(24,7,5,5),(16,16,8,4)];
            foreach(var (x,y,r,h) in clusters) Ellipse(ox,x,y,r,h,dark);
            foreach(var (x,y,r,h) in clusters)
            {
                Ellipse(ox,x-1,y-2,Math.Max(2,r-2),Math.Max(2,h-1),mid);
                Ellipse(ox,x-2,y-3,Math.Max(1,r-4),Math.Max(1,h-3),light);
                Ellipse(ox,x-3,y-3,1,1,gold);
            }
            // Small leaf clusters break round silhouettes without independent voxel volumes.
            for(var i=0;i<24;i++)
            {
                var x=4+(i*11+kind*3)%24;
                var y=4+(i*7+kind*5)%14;
                var at=((y*stride)+(ox+x))*4;
                if(pixels[at+3]!=255) continue;
                Put(ox+x,y,i%3==0?gold:light);
                if(x<30 && pixels[at+7]==255) Put(ox+x+1,y,mid);
            }
        }

        // Hand-authored 16x16 mage pixels, top at atlas y=40. '.' is transparent.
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
            if(color>=0) Put(x,40+y,color);
        }
        return pixels;
    }

    private void WriteSprites(Camera camera,Span<float> output)
    {
        var index=0;
        foreach(var entity in objects)
        {
            var mage=entity.Kind==2;
            var width=mage?16:32;
            var height=width;
            var left=mage?0:entity.Kind*32;
            var top=mage?40:0;
            var anchor=camera.Project(entity.X+.5f,entity.Y+.5f,1);
            // One source-artwork pixel matches the common scale. This camera-facing plane
            // has approximate depth increasing with height, not voxel-volume collision.
            var x0=anchor.X-width*camera.Scale/2;
            var x1=x0+width*camera.Scale;
            var y0=anchor.Y-height*camera.Scale;
            var y1=anchor.Y;
            var near=anchor.Depth-height/camera.DepthRange;
            var far=anchor.Depth;
            var u0=left/64f;var u1=(left+width)/64f;
            var v0=top/64f;var v1=(top+height)/64f;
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
