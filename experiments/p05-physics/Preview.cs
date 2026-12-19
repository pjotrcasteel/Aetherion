using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
namespace Aetherion.Experiments.Physics;

static class Preview
{
    // Actual cross-section of authoritative terrain and detached body cells, no cosmetic debris.
    public static void Write(string path,World world)
    {
        const int scale=12,w=36*scale,h=16*scale;
        byte[] raw=new byte[(w*3+1)*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {int i=y*(w*3+1)+1+x*3;raw[i]=29;raw[i+1]=34;raw[i+2]=35;}
        foreach(var (cell,v,body) in world.Occupancy.Where(p=>p.Cell.Y==2))
        {
            if(cell.X<0||cell.X>=36||cell.Z<0||cell.Z>=16)continue;
            (byte R,byte G,byte B) color=body?((byte)207,(byte)148,(byte)72):v.Anchor?((byte)108,(byte)119,(byte)116):v.Material==3?((byte)140,(byte)111,(byte)76):((byte)82,(byte)113,(byte)78);
            for(int y=0;y<scale-1;y++)for(int x=0;x<scale-1;x++)
            {
                int i=((15-cell.Z)*scale+y)*(w*3+1)+1+(cell.X*scale+x)*3;
                raw[i]=color.R;raw[i+1]=color.G;raw[i+2]=color.B;
            }
        }
        using var output=File.Create(path);
        output.Write(new byte[]{137,80,78,71,13,10,26,10});
        byte[] header=new byte[13];BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(0,4),w);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4,4),h);header[8]=8;header[9]=2;
        Chunk(output,"IHDR",header);
        using var compressed=new MemoryStream();
        using(var z=new ZLibStream(compressed,CompressionLevel.Optimal,true))z.Write(raw);
        Chunk(output,"IDAT",compressed.ToArray());Chunk(output,"IEND",[]);
    }
    private static void Chunk(Stream target,string type,byte[] bytes)
    {
        Span<byte> size=stackalloc byte[4];BinaryPrimitives.WriteInt32BigEndian(size,bytes.Length);target.Write(size);
        var name=Encoding.ASCII.GetBytes(type);target.Write(name);target.Write(bytes);
        uint crc=0xFFFFFFFFu;
        void Add(byte b){crc^=b;for(int bit=0;bit<8;bit++)crc=(crc&1)!=0?(crc>>1)^0xEDB88320u:crc>>1;}
        foreach(byte b in name)Add(b);foreach(byte b in bytes)Add(b);
        BinaryPrimitives.WriteUInt32BigEndian(size,~crc);target.Write(size);
    }
}
