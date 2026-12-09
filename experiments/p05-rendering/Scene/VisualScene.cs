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
        int[] grass = [0x345A3C, 0x3B6644, 0x426D48, 0x4B754D, 0x365F40, 0x507D50];
        int[] path = [0x8F7953, 0x9C855D, 0xA38C61, 0x927D57, 0xA9946B];
        int[] stone = [0x758986, 0x8F9D91, 0x617675, 0xA5AB96, 0x556A69];

        for (var x = 0; x < size; x++)
        for (var y = 0; y < size; y++)
        {
            var along = x + y;
            var distance = Math.Abs(x - y - 5 * Math.Sin(along * 0.052) - 2 * Math.Sin(along * 0.12));
            var pathWidth = 5.4 + 1.6 * Math.Sin(along * 0.035);
            var isPath = distance < pathWidth;
            // Coherent patches plus sparse grain rather than uniformly noisy checkerboard ground.
            var edge = distance < pathWidth + 2 && Noise(x,y) % 3 == 0;
            var detail = Noise(x,y) % 7 == 0;
            var colors = isPath || edge ? path : grass;
            occupied[new(x,y,0)] = detail ? Pick(colors,x,y) : Pick(colors,x/5,y/5);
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
            (21,42,20,7),(36,19,22,8),(35,52,18,7),(55,29,24,8),
            (45,72,23,8),(70,46,21,7),(61,85,17,6),(87,58,20,7),
            (75,99,23,8),(99,79,24,8),(92,111,18,7),(113,93,20,7),
            (17,69,24,8),(69,22,23,8),(50,94,21,8),(94,48,21,8),
            (101,123,18,6),(123,99,19,6)
        ];
        // Objects have explicit independent fixture descriptors, not baked tree canopy terrain voxels.
        var entities = trees.Select((t,i) => new GroveObject(t.X,t.Y,(i*5+i/3)%6,2,t.H)).ToList();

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
        // Mage is a sprite-backed entity as well. Radius/height are illustrative physical descriptors;
        // this isolated presentation experiment does not implement collision or felling.
        entities.Add(new GroveObject(64,64,MageKind,1,8));
        return new(size,occupied,entities.ToArray());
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
        var values=new float[(faces.Length+objects.Length)*48];
        for(var i=0;i<faces.Length;i++)
        {
            var f=faces[i];
            var (x,y,z)=f.Cell;
            var u=((x+z+f.Axis)&3)+.5f;
            var v=((y+z)&3)+.5f;
            // Keep the canonical material probes unchanged; reduce high-frequency ground contrast in the grove.
            if (objects.Length > 0 && z == 0 && (x+y)%5 != 0)
            {
                u = .5f;
                v = .5f;
            }
            for(var k=0;k<6;k++)
            {
                var index=i*48+k*8;
                source.Slice(i*36+k*6,6).CopyTo(values.AsSpan(index,6));
                values[index+6]=u/4;
                values[index+7]=v/4;
            }
        }
        WriteSprites(camera,values.AsSpan(faces.Length*48));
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
