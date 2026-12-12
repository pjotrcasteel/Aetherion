using Metal;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Aetherion.Experiments.Rendering;

namespace Aetherion.Experiments.IosGraphics;

// Isolated diagnostic render target; no game engine, display loop or production renderer.
internal static partial class MetalProbe
{
    internal const int Width=320, Height=640;
    private const string Shader="""
        #include <metal_stdlib>
        using namespace metal;
        struct Out { float4 position [[position]]; float3 color; };
        vertex Out sceneVertex(const device float* vertices [[buffer(0)]],
                               constant float2& viewport [[buffer(1)]], uint id [[vertex_id]]) {
            uint i=id*6;
            float3 p=float3(vertices[i],vertices[i+1],vertices[i+2]);
            Out o;
            // Metal clip depth is [0,1], unlike the shared OpenGL convention [-1,1].
            o.position=float4(p.x/viewport.x*2.0-1.0,1.0-p.y/viewport.y*2.0,p.z*0.5+0.5,1.0);
            o.color=float3(vertices[i+3],vertices[i+4],vertices[i+5])/255.0;
            return o;
        }
        fragment float4 sceneFragment(Out input [[stage_in]]) { return float4(input.color,1.0); }
        """;

    public static (byte[] Forest,byte[] Unlit,string Evidence) Run(string directory)
    {
        using var device=MTLDevice.SystemDefault ?? throw new InvalidOperationException("Metal unavailable");
        using var compileOptions=new MTLCompileOptions();
        using var library=device.CreateLibrary(Shader,compileOptions,out var libraryError)
            ?? throw new InvalidOperationException($"Metal shader: {libraryError}");
        using var vertex=library.CreateFunction("sceneVertex") ?? throw new InvalidOperationException("Vertex missing");
        using var fragment=library.CreateFunction("sceneFragment") ?? throw new InvalidOperationException("Fragment missing");
        using var pipelineDescriptor=new MTLRenderPipelineDescriptor
        {
            VertexFunction=vertex,FragmentFunction=fragment,DepthAttachmentPixelFormat=MTLPixelFormat.Depth32Float
        };
        pipelineDescriptor.ColorAttachments[0].PixelFormat=MTLPixelFormat.RGBA8Unorm;
        using var pipeline=device.CreateRenderPipelineState(pipelineDescriptor,out var pipelineError)
            ?? throw new InvalidOperationException($"Metal pipeline: {pipelineError}");
        using var depthDescriptor=new MTLDepthStencilDescriptor { DepthCompareFunction=MTLCompareFunction.Less,DepthWriteEnabled=true };
        using var depthState=device.CreateDepthStencilState(depthDescriptor) ?? throw new InvalidOperationException("Depth state unavailable");
        using var queue=device.CreateCommandQueue() ?? throw new InvalidOperationException("Metal queue unavailable");
        var canonical=VoxelScene.Canonical();
        var camera=canonical.Fit(Width,Height,true);
        var forward=canonical.Build(camera);
        var reverse=canonical.Build(camera,true);
        if(forward.WorldDigest!=reverse.WorldDigest || forward.GeometryDigest==reverse.GeometryDigest)
            throw new InvalidOperationException("Canonical reference invalid");
        var a=Render(device,queue,pipeline,depthState,forward);
        var b=Render(device,queue,pipeline,depthState,reverse);
        VerifyDepth(a,camera);VerifyDepth(b,camera);
        if(!a.SequenceEqual(b)) throw new InvalidOperationException("Reversed submission changed rendered pixels");
        var forest=VoxelScene.Forest(100);
        var batch=forest.Build(forest.Fit(Width,Height,false));
        var pixels=Render(device,queue,pipeline,depthState,batch);
        var repeated=Render(device,queue,pipeline,depthState,batch);
        if(batch.FaceCount!=12004 || !pixels.SequenceEqual(repeated))
            throw new InvalidOperationException("Repeated forest render differs");
        File.WriteAllBytes(Path.Combine(directory,"canonical.rgba"),a);
        File.WriteAllBytes(Path.Combine(directory,"reverse.rgba"),b);
        File.WriteAllBytes(Path.Combine(directory,"forest.rgba"),pixels);
        File.WriteAllBytes(Path.Combine(directory,"repeated.rgba"),repeated);
        string Frame(string name,Geometry geometry,byte[] image)=>
            $"FRAME|{name}|{Width}|{Height}|{geometry.FaceCount}|{geometry.WorldDigest}|{geometry.GeometryDigest}|{Convert.ToHexString(SHA256.HashData(image)).ToLowerInvariant()}";
        var grove=VerifyGrove(device,queue,depthState,directory);
        return (grove.Lit,grove.Unlit,$"DEVICE|{device.Name}\nDEPTH|forward|PASS\nDEPTH|reverse|PASS\n{Frame("canonical",forward,a)}\n{Frame("reverse",reverse,b)}\n{Frame("forest",batch,pixels)}\n{Frame("repeated",batch,repeated)}\n{grove.Evidence}PASS\n");
    }

    private static byte[] Render(IMTLDevice device,IMTLCommandQueue queue,IMTLRenderPipelineState pipeline,
        IMTLDepthStencilState depthState,Geometry geometry,IMTLBuffer? sharedVertices=null,
        IMTLTexture? material=null,IMTLTexture? sprites=null,IMTLTexture? shade=null,IMTLBuffer? lighting=null,
        int spriteCount=0)
    {
        using var colorDescriptor=MTLTextureDescriptor.CreateTexture2DDescriptor(MTLPixelFormat.RGBA8Unorm,Width,Height,false);
        colorDescriptor.StorageMode=MTLStorageMode.Shared;
        colorDescriptor.Usage=MTLTextureUsage.RenderTarget;
        using var color=device.CreateTexture(colorDescriptor) ?? throw new InvalidOperationException("Color texture unavailable");
        using var depthDescriptor=MTLTextureDescriptor.CreateTexture2DDescriptor(MTLPixelFormat.Depth32Float,Width,Height,false);
        depthDescriptor.StorageMode=MTLStorageMode.Private;
        depthDescriptor.Usage=MTLTextureUsage.RenderTarget;
        using var depth=device.CreateTexture(depthDescriptor) ?? throw new InvalidOperationException("Depth texture unavailable");
        using var ownedVertices=sharedVertices is null ? device.CreateBuffer(geometry.Bytes,MTLResourceOptions.StorageModeShared) : null;
        var vertices=sharedVertices ?? ownedVertices ?? throw new InvalidOperationException("Vertex buffer unavailable");
        using var viewport=device.CreateBuffer(new float[]{Width,Height},MTLResourceOptions.StorageModeShared);
        using var pass=MTLRenderPassDescriptor.CreateRenderPassDescriptor();
        pass.ColorAttachments[0].Texture=color;
        pass.ColorAttachments[0].LoadAction=MTLLoadAction.Clear;
        pass.ColorAttachments[0].StoreAction=MTLStoreAction.Store;
        pass.ColorAttachments[0].ClearColor=new MTLClearColor(20/255.0,36/255.0,31/255.0,1);
        pass.DepthAttachment.Texture=depth;
        pass.DepthAttachment.LoadAction=MTLLoadAction.Clear;
        pass.DepthAttachment.StoreAction=MTLStoreAction.DontCare;
        pass.DepthAttachment.ClearDepth=1;
        using var command=queue.CommandBuffer() ?? throw new InvalidOperationException("Metal command unavailable");
        using(var encoder=command.CreateRenderCommandEncoder(pass) ?? throw new InvalidOperationException("Metal encoder unavailable"))
        {
            encoder.SetRenderPipelineState(pipeline);
            encoder.SetDepthStencilState(depthState);
            encoder.SetVertexBuffer(vertices,0,0);
            encoder.SetVertexBuffer(viewport,0,1);
            if(material is not null && sprites is not null && shade is not null && lighting is not null)
            {
                encoder.SetFragmentTexture(material,0);
                encoder.SetFragmentTexture(shade,1);
                encoder.SetFragmentBuffer(lighting,0,0);
            }
            encoder.DrawPrimitives(MTLPrimitiveType.Triangle,0,(nuint)(geometry.FaceCount*6));
            if(spriteCount>0 && sprites is not null)
            {
                encoder.SetFragmentTexture(sprites,0);
                encoder.DrawPrimitives(MTLPrimitiveType.Triangle,(nuint)(geometry.FaceCount*6),(nuint)(spriteCount*6));
            }
            encoder.EndEncoding();
        }
        command.Commit();
        command.WaitUntilCompleted();
        if(command.Status!=MTLCommandBufferStatus.Completed)
            throw new InvalidOperationException($"Metal command {command.Status}: {command.Error}");
        var result=new byte[Width*Height*4];
        var handle=GCHandle.Alloc(result,GCHandleType.Pinned);
        try { color.GetBytes(handle.AddrOfPinnedObject(),Width*4,MTLRegion.Create2D(0,0,Width,Height),0); }
        finally { handle.Free(); }
        return result;
    }

    private static void VerifyDepth(byte[] pixels,Camera camera)
    {
        (int X,int Y,int R,int G,int B)[] probes=[(0,-12,80,200,120),(12,6,64,160,96),(-12,6,48,120,72)];
        foreach(var (x,y,r,g,b) in probes)
        {
            var i=((int)MathF.Round(camera.OriginY+y)*Width+(int)MathF.Round(camera.OriginX+x))*4;
            if(Math.Abs(pixels[i]-r)>2 || Math.Abs(pixels[i+1]-g)>2 || Math.Abs(pixels[i+2]-b)>2)
                throw new InvalidOperationException($"Depth probe {x},{y}: {pixels[i]},{pixels[i+1]},{pixels[i+2]}");
        }
        if(pixels[0]!=20 || pixels[1]!=36 || pixels[2]!=31) throw new InvalidOperationException("Clear pixel differs");
    }
}
