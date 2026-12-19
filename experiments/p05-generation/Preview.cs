using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace Aetherion.Experiments.Generation;

// Actual diagnostic raster of generated voxel surfaces; not game renderer or artwork.
static class Preview
{
    static (int R,int G,int B) Color(byte material)
    {
        if(material>=16)
        {
            int band=(material-16)/2,moisture=(material-16)%2;
            return (55+band*4-moisture*9,108-band*3+moisture*5,59-band+moisture*4);
        }
        return material switch
    {
        1=>(79,108,58),2=>(43,91,60),3=>(102,70,53),4=>(166,130,81),5=>(88,83,79),6=>(135,97,62),_=>(25,28,30)
        };
    }
    public static void Write(string path,Recipe recipe,Volume volume)
    {
        const int scale=5;
        int w=volume.Width*scale,h=volume.Height*scale;
        byte[] raw=new byte[(w*3+1)*h];
        // North/goal at the top, entrance at the bottom.
        for(int py=0;py<h;py++)
        for(int px=0;px<w;px++)
        {
            var p=new Point(px/scale,volume.Height-1-py/scale);
            int top=volume.Top(p);
            var (r,g,b)=Color(top<0?(byte)0:volume.At(p,top));
            int left=volume.Top(new(Math.Max(0,p.X-1),p.Y));
            int north=volume.Top(new(p.X,Math.Min(volume.Height-1,p.Y+1)));
            int shade=Math.Clamp((top-left)*11+(top-north)*7,-32,32)+top*2-18;
            if(top%5==0)shade-=8;
            int destination=py*(w*3+1)+1+px*3;
            raw[destination]=(byte)Math.Clamp(r+shade,0,255);
            raw[destination+1]=(byte)Math.Clamp(g+shade,0,255);
            raw[destination+2]=(byte)Math.Clamp(b+shade,0,255);
        }
        foreach(var n in recipe.Nodes)
        {
            int cx=n.Position.X*scale+scale/2,cy=(volume.Height-1-n.Position.Y)*scale+scale/2;
            for(int y=cy-4;y<=cy+4;y++)
            for(int x=cx-4;x<=cx+4;x++)
                if((x-cx)*(x-cx)+(y-cy)*(y-cy)<=16)
                {
                    int i=y*(w*3+1)+1+x*3;
                    raw[i]=230;raw[i+1]=(byte)(recipe.Required.Contains(n.Id)?134:213);raw[i+2]=92;
                }
        }
        Save(path,w,h,raw);
    }

    public static void WriteIso(string path,Volume volume)
    {
        int w=(volume.Width+volume.Height)*2+20,h=volume.Width+volume.Height+Plan.Depth*2+20;
        byte[] raw=new byte[(w*3+1)*h];
        for(int y=0;y<h;y++)
        for(int x=0;x<w;x++)
        {
            int i=y*(w*3+1)+1+x*3;raw[i]=29;raw[i+1]=34;raw[i+2]=35;
        }
        Point Project(int x,int y,int z)=>new((x-y)*2+volume.Height*2+10,x+y-z*2+Plan.Depth*2+10);
        void Paint(Point[] polygon,byte material,int shade)
        {
            var (r,g,b)=Color(material);
            for(int y=polygon.Min(p=>p.Y);y<=polygon.Max(p=>p.Y);y++)
            for(int x=polygon.Min(p=>p.X);x<=polygon.Max(p=>p.X);x++)
            {
                if(x<0||y<0||x>=w||y>=h)continue;
                bool pos=false,neg=false;
                for(int i=0;i<polygon.Length;i++)
                {
                    var a=polygon[i];var c=polygon[(i+1)%polygon.Length];
                    int cross=(c.X-a.X)*(y-a.Y)-(c.Y-a.Y)*(x-a.X);
                    pos|=cross>0;neg|=cross<0;
                }
                if(pos&&neg)continue;
                int index=y*(w*3+1)+1+x*3;
                raw[index]=(byte)Math.Clamp(r+shade,0,255);raw[index+1]=(byte)Math.Clamp(g+shade,0,255);raw[index+2]=(byte)Math.Clamp(b+shade,0,255);
            }
        }
        // Painter order for positive-axis visible surface faces; same material occupancy as diagnostics.
        for(int sum=0;sum<volume.Width+volume.Height-1;sum++)
        for(int x=Math.Max(0,sum-volume.Height+1);x<=Math.Min(volume.Width-1,sum);x++)
        {
            int y=sum-x;var p=new Point(x,y);
            for(int z=0;z<Plan.Depth;z++)
            {
                byte m=volume.At(p,z);if(m==0)continue;
                if(x==volume.Width-1||volume.At(new(x+1,y),z)==0)
                    Paint([Project(x+1,y,z),Project(x+1,y+1,z),Project(x+1,y+1,z+1),Project(x+1,y,z+1)],m,-27);
                if(y==volume.Height-1||volume.At(new(x,y+1),z)==0)
                    Paint([Project(x,y+1,z),Project(x+1,y+1,z),Project(x+1,y+1,z+1),Project(x,y+1,z+1)],m,-12);
                if(z==Plan.Depth-1||volume.At(p,z+1)==0)
                    Paint([Project(x,y,z+1),Project(x+1,y,z+1),Project(x+1,y+1,z+1),Project(x,y+1,z+1)],m,z/2-4);
            }
        }
        Save(path,w,h,raw);
    }
    private static void Save(string path,int w,int h,byte[] raw)
    {
        using var output=File.Create(path);
        output.Write(new byte[]{137,80,78,71,13,10,26,10});
        byte[] header=new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0,4),w);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4,4),h);
        header[8]=8;header[9]=2;
        Chunk(output,"IHDR",header);
        using var compressed=new MemoryStream();
        using(var z=new ZLibStream(compressed,CompressionLevel.Optimal,true))z.Write(raw);
        Chunk(output,"IDAT",compressed.ToArray());
        Chunk(output,"IEND",[]);
    }
    private static void Chunk(Stream target,string type,byte[] bytes)
    {
        Span<byte> size=stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(size,bytes.Length);
        target.Write(size);
        var name=Encoding.ASCII.GetBytes(type);
        target.Write(name);target.Write(bytes);
        uint crc=0xFFFFFFFFu;
        void Add(byte b)
        {
            crc^=b;
            for(int bit=0;bit<8;bit++)crc=(crc&1)!=0?(crc>>1)^0xEDB88320u:crc>>1;
        }
        foreach(byte b in name)Add(b);
        foreach(byte b in bytes)Add(b);
        BinaryPrimitives.WriteUInt32BigEndian(size,~crc);
        target.Write(size);
    }
}
