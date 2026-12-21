using Metal;
using MetalKit;
using CoreGraphics;
using Aetherion.Experiments.Combined;

namespace Aetherion.Experimental.NativeIos;

// A real MTKView callback adapter; submission timing is CPU wall time, not GPU completion / scan-out.
internal sealed class MetalRenderer:MTKViewDelegate
{
    private readonly IMTLDevice device;
    private readonly IMTLCommandQueue queue;
    private readonly IMTLRenderPipelineState pipeline;
    private readonly NativeDiagnostic diagnostic;
    private readonly Action<NativeStatus> status;
    private NativeGeometry? previous;
    private long lastUi;
    private bool terminalReported;
    public string Description=>"Metal | "+device.Name;
    public MetalRenderer(IMTLDevice device,MTKView view,NativeDiagnostic diagnostic,Action<NativeStatus> status)
    {
        this.device=device;this.diagnostic=diagnostic;this.status=status;
        const string shader="""
            #include <metal_stdlib>
            using namespace metal;
            struct Out { float4 position [[position]]; float3 color; };
            vertex Out nativeVertex(const device float* vertices [[buffer(0)]], uint id [[vertex_id]]) {
                uint i=id*5; Out o; o.position=float4(vertices[i],vertices[i+1],0,1);
                o.color=float3(vertices[i+2],vertices[i+3],vertices[i+4]);return o;
            }
            fragment float4 nativeFragment(Out input [[stage_in]]) { return float4(input.color,1); }
            """;
        using var options=new MTLCompileOptions();using var library=device.CreateLibrary(shader,options,out var error)??throw new InvalidOperationException($"Metal shader: {error}");
        using var vertex=library.CreateFunction("nativeVertex")??throw new InvalidOperationException("vertex unavailable");using var fragment=library.CreateFunction("nativeFragment")??throw new InvalidOperationException("fragment unavailable");
        using var descriptor=new MTLRenderPipelineDescriptor{VertexFunction=vertex,FragmentFunction=fragment};descriptor.ColorAttachments[0].PixelFormat=view.ColorPixelFormat;
        pipeline=device.CreateRenderPipelineState(descriptor,out var pipelineError)??throw new InvalidOperationException($"Metal pipeline: {pipelineError}");queue=device.CreateCommandQueue()??throw new InvalidOperationException("Metal queue unavailable");
    }
    public override void DrawableSizeWillChange(MTKView view,CGSize size){ }
    public override void Draw(MTKView view)
    {
        int width=(int)view.DrawableSize.Width,height=(int)view.DrawableSize.Height;if(width<=0||height<=0)return;
        var before=diagnostic.Status();long now=NativeDiagnostic.TimestampUs();
        var result=diagnostic.Frame(now,width,height,geometry=>{previous=geometry;return Submit(view,geometry);});
        if((before.Completed||before.Paused)&&previous is not null&&result.Error is null)
        {
            try{Submit(view,previous);}catch(Exception ex){diagnostic.Fail("Metal redraw: "+ex.Message);result=diagnostic.Status();}
        }
        bool terminal=result.Completed||result.Error is not null;if((terminal&&!terminalReported)||(!terminal&&now-lastUi>=1_000_000)){terminalReported=terminal;lastUi=now;status(result);}
    }
    private bool Submit(MTKView view,NativeGeometry geometry)
    {
        using var pass=view.CurrentRenderPassDescriptor;using var drawable=view.CurrentDrawable;if(pass is null||drawable is null)return false;
        using var buffer=device.CreateBuffer(geometry.Vertices,MTLResourceOptions.StorageModeShared)??throw new InvalidOperationException("Metal vertex buffer unavailable");
        using var command=queue.CommandBuffer()??throw new InvalidOperationException("Metal command buffer unavailable");
        using(var encoder=command.CreateRenderCommandEncoder(pass)??throw new InvalidOperationException("Metal encoder unavailable"))
        {
            encoder.SetRenderPipelineState(pipeline);encoder.SetVertexBuffer(buffer,0,0);encoder.DrawPrimitives(MTLPrimitiveType.Triangle,0,(nuint)geometry.VertexCount);encoder.EndEncoding();
        }
        command.PresentDrawable(drawable);
        command.AddCompletedHandler(c=>{if(c.Status==MTLCommandBufferStatus.Error){diagnostic.Fail("Metal command error: "+c.Error);status(diagnostic.Status());}});
        command.Commit();return true;
    }
}
