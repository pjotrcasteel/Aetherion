using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Aetherion.Experiments.Rendering;

public readonly record struct FireFrame(float X, float Y, float Depth, float Radius, float Pulse, float SparkX, float SparkY);

public sealed partial class VoxelScene
{
    // Fixed handcrafted-style fixture; every occupied coordinate is one source-artwork voxel.
    public static VoxelScene Clearing()
    {
        const int size = 128;
        var occupied = new Dictionary<Cell, int>(size * size * 2);
        static uint Noise(int x, int y, int z = 0) => unchecked((uint)(x * 73856093 ^ y * 19349663 ^ z * 83492791));
        int Pick(int[] colors, int x, int y, int z = 0) => colors[Noise(x,y,z) % (uint)colors.Length];
        int[] grass = [0x386C4B, 0x3E7953, 0x467F53, 0x4B875B, 0x39734E, 0x588C57];
        int[] path = [0x9E8657, 0xB49A67, 0xA89161, 0x8D7955, 0xC0A772];
        int[] bark = [0x634435, 0x735139, 0x896142, 0x503E32];
        int[] leaves = [0x23704F, 0x338C59, 0x3B9963, 0x3E8966, 0x5EAF67, 0x7FC578, 0x316C59];
        int[] stone = [0x758986, 0x8F9D91, 0x617675, 0xA5AB96, 0x556A69];

        for (var x = 0; x < size; x++)
        for (var y = 0; y < size; y++)
        {
            var distance = Math.Abs(x - y - 4 * Math.Sin((x + y) * 0.075));
            var isPath = distance < 5.8;
            occupied[new(x,y,0)] = isPath ? Pick(path,x,y) : Pick(grass,x,y);
            if (!isPath && Noise(x,y) % 31 == 0)
            {
                occupied[new(x,y,1)] = Pick([0x69A966,0x88BC72,0x387B58],x,y);
            }
            if (!isPath && Noise(x,y) % 173 == 0)
            {
                occupied[new(x,y,1)] = Pick([0xD6B95C,0xD6A3CA,0xA1CBE0],x,y);
            }
        }

        // Hand-placed tree groupings flank the path rather than obscuring the entire clearing.
        (int X,int Y,int H,int R)[] trees =
        [
            (24,39,20,7),(39,22,22,8),(37,55,18,7),(54,33,24,8),
            (48,70,23,8),(70,48,21,7),(64,83,17,6),(83,62,20,7),
            (76,99,23,8),(99,77,24,8),(91,110,18,7),(110,90,20,7),
            (21,68,24,8),(68,21,23,8),(53,92,21,8),(92,53,21,8),
            (101,122,18,6),(122,101,19,6)
        ];
        foreach (var (cx,cy,height,radius) in trees)
        {
            for (var z=1; z<=height; z++)
            {
                var trunk = z < 5 ? 2 : 1;
                for (var dx=-trunk; dx<=trunk; dx++)
                for (var dy=-trunk; dy<=trunk; dy++)
                {
                    if (Math.Abs(dx)+Math.Abs(dy)>trunk+1) continue;
                    occupied[new(cx+dx,cy+dy,z)] = Pick(bark,cx+dx,cy+dy,z);
                }
            }
            // Irregular layered canopy composed of actual individual voxels.
            for (var layer=0; layer<3; layer++)
            {
                var cr = radius - layer*2;
                var cz = height - 3 + layer*3;
                for (var dx=-cr;dx<=cr;dx++)
                for (var dy=-cr;dy<=cr;dy++)
                for (var dz=-3;dz<=3;dz++)
                {
                    var boundary = (dx*dx+dy*dy)/(float)(cr*cr) + dz*dz/12f;
                    if (boundary > 1.04f || (boundary > .78f && Noise(cx+dx,cy+dy,cz+dz)%5==0)) continue;
                    var color = Pick(leaves,cx+dx,cy+dy,cz+dz);
                    if (dz>=2 && Noise(cx+dx,cy+dy,cz+dz)%3==0) color=0x8DBF71;
                    occupied[new(cx+dx,cy+dy,cz+dz)] = color;
                }
            }
        }

        foreach (var (cx,cy,radius) in new (int,int,int)[] {(50,58,4),(73,83,3),(81,73,4),(44,35,3)})
        {
            for (var dx=-radius;dx<=radius;dx++)
            for (var dy=-radius;dy<=radius;dy++)
            for (var z=1;z<=radius;z++)
                if (dx*dx+dy*dy+z*z <= radius*radius+2)
                    occupied[new(cx+dx,cy+dy,z)] = Pick(stone,cx+dx,cy+dy,z);
        }

        // Broken stone gateway: volumetric pillars and stepped arch, not billboard art.
        for (var y=65;y<=67;y++)
        for (var x=75;x<=90;x++)
        for (var z=1;z<=12;z++)
        {
            var edge = Math.Min(x-75,90-x);
            var keep = edge<3 && z<=11 || z>=10 && edge>=2 && edge<=5 || z==12 && edge>=5;
            if (keep && !(x>=88 && z>8))
                occupied[new(x,y,z)] = Pick(stone,x,y,z);
        }
        // Small mage: robe, belt, face, pointed hood and staff; all fixture occupancy.
        for (var z=1;z<=8;z++)
        {
            var r=z<=2?2:z<=5?1:z<=7?1:0;
            for (var dx=-r;dx<=r;dx++)
            for (var dy=-r;dy<=r;dy++)
            {
                var color=z<=3?0x55417A:z==4?0xD2A85D:z==6?0xE2B98C:0x7964A8;
                if(z==6 && dy<1) color=0x4F3B78;
                occupied[new(64+dx,64+dy,z)] = color;
            }
        }
        for(var z=1;z<=7;z++) occupied[new(67,64,z)] = 0x9F7947;
        occupied[new(67,64,8)] = 0xE6B76A;
        return new(size,occupied);
    }

    public Camera VisualCamera(float width,float height)
    {
        var scale=Math.Max(0.1f,Math.Max(width/84,height/115));
        return new(width/2,height*.58f-64*scale,scale,3*Size+96);
    }

    // One texel per source voxel face: UV addresses texel center, no sub-voxel geometry.
    public static byte[] MaterialTexture()
    {
        byte[] tones=[255,225,245,210, 235,255,215,242, 220,245,255,232, 248,214,238,255];
        return tones.SelectMany(v=>new byte[]{v,v,v,255}).ToArray();
    }

    public Geometry BuildVisual(Camera camera)
    {
        var watch=Stopwatch.StartNew();
        var original=Build(camera);
        var source=MemoryMarshal.Cast<byte,float>(original.Bytes.AsSpan());
        var values=new float[faces.Length*48];
        for(var i=0;i<faces.Length;i++)
        {
            var f=faces[i];
            var (x,y,z)=f.Cell;
            var u=((x+z+f.Axis)&3)+.5f;
            var v=((y+z)&3)+.5f;
            for(var k=0;k<6;k++)
            {
                var index=i*48+k*8;
                source.Slice(i*36+k*6,6).CopyTo(values.AsSpan(index,6));
                values[index+6]=u/4;
                values[index+7]=v/4;
            }
        }
        var bytes=MemoryMarshal.AsBytes(values.AsSpan()).ToArray();
        return new(bytes,faces.Length,cells.Count,digest,
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),watch.Elapsed.TotalMilliseconds);
    }

    public static FireFrame[] FireFrames(Camera camera)
    {
        var result=new FireFrame[8];
        for(var i=0;i<result.Length;i++)
        {
            var angle=i*MathF.PI/4;
            var point=camera.Project(69,64,6+MathF.Sin(angle)*.7f);
            result[i]=new(point.X,point.Y,point.Depth,Math.Max(2,camera.Scale*2.7f),
                .8f+.2f*MathF.Cos(angle),point.X+MathF.Sin(angle)*camera.Scale*2,point.Y-camera.Scale*(3+i%3));
        }
        return result;
    }
}
