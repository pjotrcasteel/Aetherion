using Foundation;
using Metal;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Aetherion.Experiments.Rendering;

namespace Aetherion.Experiments.IosGraphics;

internal static partial class MetalProbe
{
    // Bounded representative quality toggle, not full shader parity or an interactive engine.
    private const string GroveShader="""
        #include <metal_stdlib>
        using namespace metal;
        struct Out { float4 position [[position]]; float3 color; float2 uv; float2 screen; float depth; };
        vertex Out groveVertex(const device float* vertices [[buffer(0)]],
            constant float2& viewport [[buffer(1)]], uint id [[vertex_id]]) {
            uint i=id*8;
            float3 p=float3(vertices[i],vertices[i+1],vertices[i+2]);
            Out o;
            o.position=float4(p.x/viewport.x*2.0-1.0,1.0-p.y/viewport.y*2.0,p.z*0.5+0.5,1.0);
            o.color=float3(vertices[i+3],vertices[i+4],vertices[i+5])/255.0;
            o.uv=float2(vertices[i+6],vertices[i+7]);o.screen=p.xy;o.depth=p.z;
            return o;
        }
        fragment float4 groveFragment(Out input [[stage_in]],texture2d<float> atlas [[texture(0)]],
            texture2d<float> shade [[texture(1)]],constant float* light [[buffer(0)]]) {
            constexpr sampler nearest(coord::normalized,address::clamp_to_edge,filter::nearest);
            float4 texel=atlas.sample(nearest,input.uv);
            if(texel.a<0.5)discard_fragment();
            float3 base=input.color*texel.rgb;
            if(light[0]>0.5){
                float2 local=(input.screen-float2(light[1],light[2]))/light[3];
                float total=-input.depth*light[4];
                float z=(total-2.0*local.y)/3.0;float sum=total-z;
                float2 world=float2((sum+local.x)*0.5,(sum-local.x)*0.5);
                float sun=0.5+0.5*sin(world.x*0.055+world.y*0.037)*cos(world.y*0.043-world.x*0.028);
                float3 tint=float3(light[6]-0.03,light[6],light[6]+0.06)+float3(1.0,0.86,0.54)*sun*light[7];
                if(atlas.get_width()==4)tint*=shade.sample(nearest,clamp(world/light[5],0.0,1.0)).r;
                float glow=max(0.0,1.0-length(input.screen-float2(light[9],light[10]))/max(1.0,light[11]*5.0));
                base=base*tint+float3(1.0,0.38,0.07)*glow*glow*light[8]*light[12];
            }
            return float4(clamp(base,0.0,1.0),1.0);
        }
        """;

    private static byte[] LoadAtlas()
    {
        byte[] Read(string name,int w,int h)
        {
            var path=NSBundle.MainBundle.PathForResource(name,"rgba") ?? throw new InvalidOperationException("Missing art "+name);
            var bytes=File.ReadAllBytes(path);
            if(bytes.Length!=w*h*4)throw new InvalidOperationException("Art length "+name);
            return bytes;
        }
        var trees=Read("live-trees",768,448);var forest=Read("forest-kit",1024,833);
        var atlas=VoxelScene.SpriteTexture();
        foreach(var region in VoxelScene.TreeRegions())
        {
            var source=region.SourceAtlas==0?trees:forest;
            var w=region.SourceAtlas==0?768:1024;
            var h=region.SourceAtlas==0?448:833;
            if(region.SourceX+region.SourceWidth>w || region.SourceY+region.SourceHeight>h)
                throw new InvalidOperationException("Art crop out of bounds");
            for(var y=0;y<region.Height;y++)
            for(var x=0;x<region.Width;x++)
            {
                var sx=region.SourceX+(2*x+1)*region.SourceWidth/(2*region.Width);
                var sy=region.SourceY+(2*y+1)*region.SourceHeight/(2*region.Height);
                Buffer.BlockCopy(source,(sy*w+sx)*4,atlas,((region.Y+y)*VoxelScene.SpriteAtlasWidth+region.X+x)*4,4);
            }
            var alpha=Enumerable.Range(region.Y,region.Height).SelectMany(y=>Enumerable.Range(region.X,region.Width)
                .Select(x=>atlas[(y*VoxelScene.SpriteAtlasWidth+x)*4+3])).ToArray();
            if(!alpha.Any(a=>a>=128)||!alpha.Any(a=>a<128))throw new InvalidOperationException("Empty or opaque sprite crop");
        }
        return atlas;
    }

    private static IMTLTexture CreateSampleTexture(IMTLDevice device,byte[] rgba,int w,int h)
    {
        using var descriptor=MTLTextureDescriptor.CreateTexture2DDescriptor(MTLPixelFormat.RGBA8Unorm,(nuint)w,(nuint)h,false);
        descriptor.StorageMode=MTLStorageMode.Shared;
        descriptor.Usage=MTLTextureUsage.ShaderRead;
        var texture=device.CreateTexture(descriptor) ?? throw new InvalidOperationException("Sample texture unavailable");
        var pinned=GCHandle.Alloc(rgba,GCHandleType.Pinned);
        try { texture.ReplaceRegion(MTLRegion.Create2D(0,0,(nuint)w,(nuint)h),0,pinned.AddrOfPinnedObject(),(nuint)(w*4)); }
        catch { texture.Dispose();throw; }
        finally { pinned.Free(); }
        return texture;
    }

    private static (byte[] Lit,byte[] Unlit,string Evidence) VerifyGrove(IMTLDevice device,IMTLCommandQueue queue,
        IMTLDepthStencilState depthState,string directory)
    {
        using var options=new MTLCompileOptions();
        using var library=device.CreateLibrary(GroveShader,options,out var error) ?? throw new InvalidOperationException($"Grove shader: {error}");
        using var vertex=library.CreateFunction("groveVertex") ?? throw new InvalidOperationException("Grove vertex");
        using var fragment=library.CreateFunction("groveFragment") ?? throw new InvalidOperationException("Grove fragment");
        using var descriptor=new MTLRenderPipelineDescriptor
        {
            VertexFunction=vertex,FragmentFunction=fragment,DepthAttachmentPixelFormat=MTLPixelFormat.Depth32Float
        };
        descriptor.ColorAttachments[0].PixelFormat=MTLPixelFormat.RGBA8Unorm;
        using var pipeline=device.CreateRenderPipelineState(descriptor,out var pipelineError) ?? throw new InvalidOperationException($"Grove pipeline: {pipelineError}");
        var scene=VoxelScene.Clearing();
        if(scene.TrailStoneOverlapCount()!=0)throw new InvalidOperationException("Blocked trail");
        var camera=scene.VisualCamera(Width,Height);
        var geometry=scene.BuildVisual(camera);
        var atlas=LoadAtlas();
        var shade=scene.GroundShadeTexture();
        var shadeRgba=new byte[shade.Length*4];
        for(var i=0;i<shade.Length;i++){shadeRgba[i*4]=shadeRgba[i*4+1]=shadeRgba[i*4+2]=shade[i];shadeRgba[i*4+3]=255;}
        var material=VoxelScene.MaterialTexture();
        var light=VoxelScene.VisualLight;var fire=VoxelScene.FireFrames(camera)[0];
        float[] Settings(float enabled)=>[enabled,camera.OriginX,camera.OriginY,camera.Scale,camera.DepthRange,scene.Size,
            light.Ambient,light.Sunlight,light.FireLight,fire.X,fire.Y,fire.Radius,fire.Pulse];
        using var off=device.CreateBuffer(Settings(0),MTLResourceOptions.StorageModeShared);
        using var on=device.CreateBuffer(Settings(1),MTLResourceOptions.StorageModeShared);
        byte[] unlit,lit,terrain,restored,recreated;
        // Quality transition reuses the same uploaded vertex and sampled texture buffers.
        using(var vertices=device.CreateBuffer(geometry.Bytes,MTLResourceOptions.StorageModeShared))
        using(var m=CreateSampleTexture(device,material,4,4))
        using(var s=CreateSampleTexture(device,atlas,VoxelScene.SpriteAtlasWidth,VoxelScene.SpriteAtlasHeight))
        using(var g=CreateSampleTexture(device,shadeRgba,scene.Size,scene.Size))
        {
            unlit=Render(device,queue,pipeline,depthState,geometry,vertices,m,s,g,off,scene.SpriteCount);
            terrain=Render(device,queue,pipeline,depthState,geometry,vertices,m,s,g,off,0);
            lit=Render(device,queue,pipeline,depthState,geometry,vertices,m,s,g,on,scene.SpriteCount);
            restored=Render(device,queue,pipeline,depthState,geometry,vertices,m,s,g,off,scene.SpriteCount);
        }
        // Explicit sampled-texture and vertex resource recreation, not OS lifecycle recovery.
        using(var vertices=device.CreateBuffer(geometry.Bytes,MTLResourceOptions.StorageModeShared))
        using(var m=CreateSampleTexture(device,material,4,4))
        using(var s=CreateSampleTexture(device,atlas,VoxelScene.SpriteAtlasWidth,VoxelScene.SpriteAtlasHeight))
        using(var g=CreateSampleTexture(device,shadeRgba,scene.Size,scene.Size))
            recreated=Render(device,queue,pipeline,depthState,geometry,vertices,m,s,g,off,scene.SpriteCount);
        if(unlit.SequenceEqual(terrain)||unlit.SequenceEqual(lit)||!unlit.SequenceEqual(restored)||!unlit.SequenceEqual(recreated))
            throw new InvalidOperationException("Sprite, quality or recreation invariant failed");
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        string Frame(string name,byte[] bytes)
        {
            File.WriteAllBytes(Path.Combine(directory,name+".rgba"),bytes);
            return $"FRAME|{name}|{Width}|{Height}|{geometry.FaceCount}|{geometry.WorldDigest}|{geometry.GeometryDigest}|{Hash(bytes)}\n";
        }
        return (lit,unlit,$"GROVE|{scene.SpriteCount}|{scene.TrailStoneOverlapCount()}|{Hash(atlas)}\n"+
            Frame("grove",unlit)+Frame("grove-terrain",terrain)+Frame("grove-lit",lit)+Frame("grove-restored",restored)+Frame("grove-recreated",recreated));
    }
}
