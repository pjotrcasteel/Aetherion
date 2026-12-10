using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Aetherion.Experiments.Rendering;

public readonly record struct FireFrame(float X, float Y, float Depth, float Radius, float Pulse, float SparkX, float SparkY);

public sealed partial class VoxelScene
{
    // Fixed handcrafted-style fixture; every occupied coordinate is one source-artwork voxel.
    public static VoxelScene Clearing() => BuildClearing(false);

    // Keep the accepted historical mutation workload reproducible; it is a separate
    // diagnostic fixture, not the normal traversal/forest placement layout.
    private static VoxelScene BuildClearing(bool historicalImpactLayout)
    {
        const int size = 224;
        static int At(int coordinate) => coordinate * 7 / 4;
        var occupied = new Dictionary<Cell, int>(size * size * 2);
        static uint Noise(int x, int y, int z = 0) => unchecked((uint)(x * 73856093 ^ y * 19349663 ^ z * 83492791));
        int Pick(int[] colors, int x, int y, int z = 0) => colors[Noise(x,y,z) % (uint)colors.Length];
        static int Blend(int a, int b, double amount)
        {
            amount = Math.Clamp(amount, 0, 1);
            int Channel(int shift) => (int)Math.Round((a >> shift & 255) * (1-amount) + (b >> shift & 255)*amount);
            return Channel(16)<<16 | Channel(8)<<8 | Channel(0);
        }
        static double Field(int x,int y) => .5 + .23*Math.Sin(x*.063+y*.032) +
            .16*Math.Cos(y*.091-x*.049) + .09*Math.Sin(x*.21+y*.17);
        static uint Scatter(int x,int y)
        {
            unchecked
            {
                var h=(uint)x*0x9E3779B9u ^ (uint)y*0x85EBCA6Bu;
                h=(h^(h>>16))*0x7FEB352Du;
                h=(h^(h>>15))*0x846CA68Bu;
                return h^(h>>16);
            }
        }
        int[] stone = [0x758986, 0x8F9D91, 0x617675, 0xA5AB96, 0x556A69];

        var vegetation = new List<GroveObject>();
        for (var x = 0; x < size; x++)
        for (var y = 0; y < size; y++)
        {
            var (along,offset,pathWidth)=TrailProfile(x,y);
            var distance = Math.Abs(offset);
            var field = Field(x,y);
            var random = Scatter(x,y);
            var grain = (random & 255)/255.0;
            var grass = Blend(0x365E40,0x64884E,field);
            grass = Blend(grass,grain < .5 ? 0x304F37 : 0x83A65C,.10);
            var dirt = Blend(0x92764C,0xB29A69,field);
            dirt = Blend(dirt,grain < .5 ? 0x796343 : 0xC4AB7C,.12);
            // Let coherent fingers of grass reclaim the trail edge, preserving its readable center.
            var coverage = TrailGrassCoverage(distance,pathWidth,along,grain,Math.Sign(offset));
            occupied[new(x,y,0)] = Blend(dirt,grass,coverage);
            // Clustered understory: density follows a coherent field, with small gaps and clear path.
            if (distance > pathWidth + 3 && x > 8 && y > 8 && x < size - 8 && y < size - 8 &&
                random % 1000 < (field > .57 ? 9 : 2))
            {
                var kind = ((random>>12)%10) switch { 0 or 1 => 6, 2 or 3 => 8, 4 or 5 => 9, _ => 7 };
                vegetation.Add(new GroveObject(x,y,kind,0,0));
            }
        }

        // Hand-placed tree groupings flank the path rather than obscuring the entire clearing.
        (int X,int Y,int H,int R)[] trees =
        [
            (21,42,20,7),(36,19,22,8),(29,48,18,7),(46,23,24,8),
            (42,68,23,8),(72,45,21,7),(49,77,17,6),(83,52,20,7),
            (79,104,23,8),(102,78,24,8),(88,110,18,7),(113,94,20,7),
            (17,69,24,8),(63,21,23,8),(47,94,21,8),(94,48,21,8),
            (101,123,18,6),(123,99,19,6)
        ];
        // Objects have explicit independent fixture descriptors, not baked tree canopy terrain voxels.
        var entities = trees.Select((t,i) => new GroveObject(At(t.X),At(t.Y),(i*5+i/3)%TreeVariantCount,3,At(t.H))).ToList();

        // Whole rocks are placed beside the nominal trail, not clipped against it.
        // Coordinates use the actual shared unit-voxel grid.
        (int X,int Y,int R)[] rocks = historicalImpactLayout
            ? [(87,101,7),(127,145,5),(141,127,7),(77,61,5)]
            : [(84,108,7),(127,145,5),(155,125,7),(77,61,5)];
        foreach (var (cx,cy,radius) in rocks)
        {
            var volume=new List<Cell>();
            for (var dx=-radius;dx<=radius;dx++)
            for (var dy=-radius;dy<=radius;dy++)
            for (var z=1;z<=radius;z++)
                if (dx*dx+dy*dy+z*z <= radius*radius+2)
                    volume.Add(new(cx+dx,cy+dy,z));
            if(!historicalImpactLayout && !volume.All(TrailAllowsStone))
                throw new InvalidOperationException($"Rock at {cx},{cy} intrudes into protected trail");
            foreach(var cell in volume)
                occupied[cell]=Pick(stone,cell.X,cell.Y,cell.Z);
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
        // Decide decoration placement only after all elevated stone voxels have been committed.
        // Check both physical footprint clearance and the fixed isometric projected artwork bounds.
        var elevatedStone = occupied.Keys.Where(cell => cell.Z > 0).ToArray();
        if(!historicalImpactLayout && elevatedStone.Any(cell=>!TrailAllowsStone(cell)))
            throw new InvalidOperationException("Elevated stone intrudes into protected trail");
        var regions = TreeRegions();
        var understory = vegetation.Where(v =>
            entities.All(t => Math.Abs(t.X-v.X)+Math.Abs(t.Y-v.Y)>5) &&
            Math.Abs(v.X-At(64))+Math.Abs(v.Y-At(64))>12 &&
            DecorationClearsStone(v.X,v.Y,regions[v.Kind],elevatedStone)).ToArray();
        entities.AddRange(understory);
        // Mage is a sprite-backed entity as well. Radius/height are illustrative physical descriptors;
        // this isolated presentation experiment does not implement collision or felling.
        entities.Add(new GroveObject(At(64),At(64),MageKind,1,8));
        return new(size,occupied,entities.ToArray());
    }

    private static (double Along,double Offset,double Width) TrailProfile(double x,double y)
    {
        var along=(x+y)*4.0/7;
        var offset=(x-y)*4.0/7-5*Math.Sin(along*.052)-2*Math.Sin(along*.12);
        return (along,offset,5.4+1.6*Math.Sin(along*.035));
    }

    // Conservative fixture-level clearance against the nominal trail, including the
    // complete horizontal voxel footprint. Extra margin covers between-corner curvature.
    // Grass encroachment does not reduce the protected corridor.
    public static bool TrailAllowsStone(Cell cell)
    {
        if(cell.Z<=0) return true;
        for(var dx=0;dx<=1;dx++)
        for(var dy=0;dy<=1;dy++)
        {
            var (_,offset,width)=TrailProfile(cell.X+dx,cell.Y+dy);
            if(Math.Abs(offset)<width+1) return false;
        }
        return true;
    }

    public int TrailStoneOverlapCount() => cells.Keys.Count(cell=>!TrailAllowsStone(cell));

    // A coherent, asymmetric edge field rather than a uniform smooth fade or square patches.
    public static double TrailGrassCoverage(double distance,double pathWidth,double along,double grain,int side)
    {
        if (distance <= 1.8)
        {
            return 0;
        }
        var intrusion = .45 + .85*Math.Sin(along*.33+side*1.6) +
            .60*Math.Sin(along*.75+side*.9) + .35*Math.Sin(along*1.37);
        var boundary = distance-pathWidth+intrusion+(grain-.5)*.9;
        var t = Math.Clamp((boundary+.35)/1.15,0,1);
        return t*t*(3-2*t);
    }

    // Conservative fixture-only rule: avoid even visible silhouette intersections with stone.
    // The projected coordinates are in common artwork pixels, independent of camera pan/zoom.
    // This is a placement rule, not a production collider or general occlusion solution.
    public static bool DecorationClearsStone(int x,int y,SpriteRegion sprite,IReadOnlyList<Cell> stone)
    {
        var radius = (sprite.Width+1)/2+2;
        var rootX = x-y;
        var rootY = (x+y)*.5f-.5f;
        var left = rootX-sprite.AnchorX;
        var right = left+sprite.Width;
        var top = rootY-sprite.AnchorY;
        var bottom = top+sprite.Height;
        foreach (var cell in stone)
        {
            if (cell.Z <= 0)
            {
                continue;
            }
            if (Math.Abs(cell.X-x)<=radius && Math.Abs(cell.Y-y)<=radius)
            {
                return false;
            }
            var sx = cell.X-cell.Y;
            var sy = (cell.X+cell.Y)*.5f-cell.Z;
            // Each occupied unit voxel projects within this conservative two-pixel box.
            if (left<=sx+1.5f && right>=sx-1.5f && top<=sy+1.5f && bottom>=sy-1.5f)
            {
                return false;
            }
        }
        return true;
    }

    public int DecorationStoneOverlapCount()
    {
        var stone = cells.Keys.Where(cell => cell.Z > 0).ToArray();
        var regions = TreeRegions();
        return objects.Count(o => o.Kind>=TreeVariantCount && o.Kind<MageKind &&
            !DecorationClearsStone(o.X,o.Y,regions[o.Kind],stone));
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
                var contactX=(x-tree.X)/5f;
                var contactY=(y-tree.Y)/5f;
                var contact=Math.Max(0,1-contactX*contactX-contactY*contactY);
                var canopy=Math.Max(0,1-distance);
                var value=(byte)(255-83*canopy*canopy-46*contact);
                shade[y*Size+x]=Math.Min(shade[y*Size+x],value);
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

    public Geometry BuildVisual(Camera camera, bool referencePacking = false) => BuildVisualFaces(camera,faces,referencePacking);

    private Geometry BuildVisualFaces(Camera camera, Face[] selected, bool referencePacking = false)
    {
        if (referencePacking)
        {
            return BuildVisualReference(camera,selected);
        }

        // Directly fill the final interleaved byte batch. No intermediate solid-color
        // float/byte arrays, intermediate digest or final float-to-byte copy.
        var watch=Stopwatch.StartNew();
        var bytes=new byte[checked((selected.Length+objects.Length)*GeometryPatch.RecordBytes)];
        var values=MemoryMarshal.Cast<byte,float>(bytes.AsSpan());
        Span<Point> quad=stackalloc Point[4];
        var index=0;
        foreach(var f in selected)
        {
            ProjectFace(camera,f,quad);
            var (x,y,z)=f.Cell;
            var u=((x+z+f.Axis)&3)+.5f;
            var v=((y+z)&3)+.5f;
            if(objects.Length>0 && z==0)
            {
                u=.5f;
                v=.5f;
            }
            var r=f.Color>>16&255;
            var g=f.Color>>8&255;
            var b=f.Color&255;
            WriteTerrainVertex(values,ref index,quad[0],r,g,b,u/4,v/4);
            WriteTerrainVertex(values,ref index,quad[1],r,g,b,u/4,v/4);
            WriteTerrainVertex(values,ref index,quad[2],r,g,b,u/4,v/4);
            WriteTerrainVertex(values,ref index,quad[0],r,g,b,u/4,v/4);
            WriteTerrainVertex(values,ref index,quad[2],r,g,b,u/4,v/4);
            WriteTerrainVertex(values,ref index,quad[3],r,g,b,u/4,v/4);
        }
        WriteSprites(camera,values[index..]);
        return new(bytes,selected.Length,cells.Count,digest,
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),watch.Elapsed.TotalMilliseconds);
    }

    private static void WriteTerrainVertex(Span<float> output,ref int index,Point p,int r,int g,int b,float u,float v)
    {
        output[index++]=p.X;output[index++]=p.Y;output[index++]=p.Depth;
        output[index++]=r;output[index++]=g;output[index++]=b;
        output[index++]=u;output[index++]=v;
    }

    // Retain original two-pass packer as an executable reference during P05.
    private Geometry BuildVisualReference(Camera camera,Face[] selected)
    {
        var watch=Stopwatch.StartNew();
        var original=BuildFaces(camera,selected);
        var source=MemoryMarshal.Cast<byte,float>(original.Bytes.AsSpan());
        var values=new float[(selected.Length+objects.Length)*48];
        for(var i=0;i<selected.Length;i++)
        {
            var f=selected[i];
            var (x,y,z)=f.Cell;
            var u=((x+z+f.Axis)&3)+.5f;
            var v=((y+z)&3)+.5f;
            // Keep the canonical material probes unchanged; reduce high-frequency ground contrast in the grove.
            if (objects.Length > 0 && z == 0)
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
        WriteSprites(camera,values.AsSpan(selected.Length*48));
        var bytes=MemoryMarshal.AsBytes(values.AsSpan()).ToArray();
        return new(bytes,selected.Length,cells.Count,digest,
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),watch.Elapsed.TotalMilliseconds);
    }

    public static (float Ambient,float Sunlight,float FireLight) VisualLight => (0.91f,0.31f,0.67f);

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
