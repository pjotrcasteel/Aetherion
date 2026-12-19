using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace Aetherion.Experiments.Generation;

// Actual diagnostic raster of generated voxel surfaces; not game renderer or artwork.
static class Preview
{
    static (int R,int G,int B) Color(byte material)=>material switch
    {
        1=>(79,108,58),2=>(43,91,60),3=>(102,70,53),4=>(166,130,81),5=>(88,83,79),6=>(135,97,62),_=>(25,28,30)
    };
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
