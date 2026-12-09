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
        const int size = 224;
        static int At(int coordinate) => coordinate * 7 / 4;
        var occupied = new Dictionary<Cell, int>(size * size * 2);
        static uint Noise(int x, int y, int z = 0) => unchecked((uint)(x * 73856093 ^ y * 19349663 ^ z * 83492791));
        int Pick(int[] colors, int x, int y, int z = 0) => colors[Noise(x,y,z) % (uint)colors.Length];
        int[] grass = [0x365D3F, 0x43734A, 0x4B7D51, 0x56834F, 0x3A6949, 0x648B50];
        int[] path = [0x92764C, 0xA18758, 0xAD9363, 0x9A8055, 0xB49D6C];
        int[] stone = [0x758986, 0x8F9D91, 0x617675, 0xA5AB96, 0x556A69];

        var vegetation = new List<GroveObject>();
        for (var x = 0; x < size; x++)
        for (var y = 0; y < size; y++)
        {
            var along = (x + y) * 4.0 / 7;
            var distance = Math.Abs((x - y) * 4.0 / 7 - 5 * Math.Sin(along * 0.052) - 2 * Math.Sin(along * 0.12));
            var pathWidth = 5.4 + 1.6 * Math.Sin(along * 0.035);
            var isPath = distance < pathWidth;
            // Coherent patches plus sparse grain rather than uniformly noisy checkerboard ground.
            var edge = distance < pathWidth + 2 && Noise(x,y) % 3 == 0;
            var detail = Noise(x,y) % 7 == 0;
            var colors = isPath || edge ? path : grass;
            occupied[new(x,y,0)] = detail ? Pick(colors,x,y) : Pick(colors,x/7,y/7);
            // Sparse deterministic understory sprites; cosmetic, no terrain occupancy or collider.
            if (distance > pathWidth + 3 && x > 8 && y > 8 && x < size - 8 && y < size - 8 &&
                Noise(x,y) % 211 == 0)
            {
                vegetation.Add(new GroveObject(x,y,6+(int)(Noise(x,y,2)%4),0,0));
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
        var entities = trees.Select((t,i) => new GroveObject(At(t.X),At(t.Y),(i*5+i/3)%TreeVariantCount,3,At(t.H))).ToList();
        entities.AddRange(vegetation);

        foreach (var (oldX,oldY,oldRadius) in new (int,int,int)[] {(50,58,4),(73,83,3),(81,73,4),(44,35,3)})
        {
            var (cx,cy,radius) = (At(oldX),At(oldY),At(oldRadius));
            for (var dx=-radius;dx<=radius;dx++)
            for (var dy=-radius;dy<=radius;dy++)
            for (var z=1;z<=radius;z++)
                if (dx*dx+dy*dy+z*z <= radius*radius+2)
                    occupied[new(cx+dx,cy+dy,z)] = Pick(stone,cx+dx,cy+dy,z);
        }

        // Broken stone gateway: volumetric pillars and stepped arch, not billboard art.
        for (var y=At(65);y<=At(67);y++)
        for (var x=At(75);x<=At(90);x++)
        for (var z=1;z<=At(12);z++)
        {
            var edge = Math.Min(x-At(75),At(90)-x);
            var keep = edge<At(3) && z<=At(11) || z>=At(10) && edge>=At(2) && edge<=At(5) || z==At(12) && edge>=At(5);
            if (keep && !(x>=At(88) && z>At(8)))
                occupied[new(x,y,z)] = Pick(stone,x,y,z);
        }
        // Mage is a sprite-backed entity as well. Radius/height are illustrative physical descriptors;
        // this isolated presentation experiment does not implement collision or felling.
        entities.Add(new GroveObject(At(64),At(64),MageKind,1,8));
        return new(size,occupied,entities.ToArray());
    }

    public Camera VisualCamera(float width,float height)
    {
        var scale=Math.Max(0.1f,Math.Max(width/148,height/202));
        return new(width/2,height*.55f-Size*.5f*scale,scale,3*Size+96);
    }

    public int TreeCount => objects.Count(o => o.Kind < TreeVariantCount);
    public int VegetationCount => objects.Count(o => o.Kind >= TreeVariantCount && o.Kind < MageKind);

    // Optional fixed directional ground-shade approximation, not physical ray casting.
    // Presentation data only; derived from tree anchors and never changes occupancy.
    public byte[] GroundShadeTexture()
    {
        var shade = Enumerable.Repeat((byte)255, Size * Size).ToArray();
        foreach (var tree in objects.Where(o => o.Kind < TreeVariantCount))
        {
            for (var y = Math.Max(0,tree.Y-10); y < Math.Min(Size,tree.Y+25); y++)
            for (var x = Math.Max(0,tree.X-9); x < Math.Min(Size,tree.X+24); x++)
            {
                var dx=(x-tree.X-6)/14f;
                var dy=(y-tree.Y-7)/15f;
                var distance=dx*dx+dy*dy;
                if (distance < 1)
                {
                    var value=(byte)(255-82*(1-distance));
                    shade[y*Size+x]=Math.Min(shade[y*Size+x],value);
                }
            }
        }
        return shade;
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
            var point=camera.Project(118,112,7+MathF.Sin(angle)*1.1f);
            result[i]=new(point.X,point.Y,point.Depth,Math.Max(2,camera.Scale*3.5f),
                .8f+.2f*MathF.Cos(angle),point.X+MathF.Sin(angle)*camera.Scale*2,point.Y-camera.Scale*(3+i%3));
        }
        return result;
    }
}
