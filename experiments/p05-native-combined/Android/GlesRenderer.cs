using Android.Opengl;
using Android.Util;
using Java.Nio;
using EGLConfig=Javax.Microedition.Khronos.Egl.EGLConfig;
using Javax.Microedition.Khronos.Opengles;
using Aetherion.Experiments.Combined;
using static Android.Opengl.GLES20;

namespace Aetherion.Experimental.NativeAndroid;

// Native GLES draw adapter. Positions/colors are a detached C# presentation packet, never simulation state.
internal sealed class GlesRenderer(NativeDiagnostic diagnostic,Action<NativeStatus> status):Java.Lang.Object,GLSurfaceView.IRenderer
{
    private int program,buffer,width,height;
    private NativeGeometry? previous;
    private long lastUi;
    private bool terminalReported;
    public string Description {get;private set;}="GLES2 (context pending)";
    public void OnSurfaceCreated(IGL10? gl,EGLConfig? config)
    {
        try
        {
            int vertex=Compile(GlVertexShader,"attribute vec2 point; attribute vec3 color; varying vec3 rgb; void main(){gl_Position=vec4(point,0.0,1.0);rgb=color;}");
            int fragment=Compile(GlFragmentShader,"precision mediump float; varying vec3 rgb; void main(){gl_FragColor=vec4(rgb,1.0);}");
            program=GlCreateProgram();GlAttachShader(program,vertex);GlAttachShader(program,fragment);GlBindAttribLocation(program,0,"point");GlBindAttribLocation(program,1,"color");GlLinkProgram(program);
            var linked=new int[1];GlGetProgramiv(program,GlLinkStatus,linked,0);if(linked[0]!=1)throw new InvalidOperationException(GlGetProgramInfoLog(program));GlDeleteShader(vertex);GlDeleteShader(fragment);
            var b=new int[1];GlGenBuffers(1,b,0);buffer=b[0];GlDisable(GlDepthTest);GlDisable(GlDither);GlClearColor(24/255f,40/255f,44/255f,1);
            Description=$"{GlGetString(GlVersion)} | {GlGetString(GlRenderer)}";CheckGl();Log.Info("AETH_NATIVE",Description);
        }
        catch(Exception ex){diagnostic.Fail("GLES context: "+ex.Message);status(diagnostic.Status());}
    }
    public void OnSurfaceChanged(IGL10? gl,int w,int h){width=w;height=h;GlViewport(0,0,w,h);}
    public void OnDrawFrame(IGL10? gl)
    {
        if(width<=0||height<=0||program==0)return;
        var before=diagnostic.Status();var now=NativeDiagnostic.TimestampUs();
        var result=diagnostic.Frame(now,width,height,geometry=>{previous=geometry;return Draw(geometry);});
        if((before.Completed||before.Paused)&&previous is not null&&result.Error is null)
        {
            try{Draw(previous);}catch(Exception ex){diagnostic.Fail("GLES redraw: "+ex.Message);result=diagnostic.Status();}
        }
        bool terminal=result.Completed||result.Error is not null;
        if((terminal&&!terminalReported)||(!terminal&&now-lastUi>=1_000_000)){terminalReported=terminal;lastUi=now;status(result);}
    }
    private bool Draw(NativeGeometry geometry)
    {
        var bytes=new byte[geometry.Vertices.Length*sizeof(float)];System.Buffer.BlockCopy(geometry.Vertices,0,bytes,0,bytes.Length);
        using var data=ByteBuffer.AllocateDirect(bytes.Length)!;data.Put(bytes);data.Position(0);
        GlClear(GlColorBufferBit);GlUseProgram(program);GlBindBuffer(GlArrayBuffer,buffer);GlBufferData(GlArrayBuffer,bytes.Length,data,GlDynamicDraw);
        GlEnableVertexAttribArray(0);GlEnableVertexAttribArray(1);GlVertexAttribPointer(0,2,GlFloat,false,20,0);GlVertexAttribPointer(1,3,GlFloat,false,20,8);
        GlDrawArrays(GlTriangles,0,geometry.VertexCount);CheckGl();return true;
    }
    private static int Compile(int type,string source)
    {
        int shader=GlCreateShader(type);GlShaderSource(shader,source);GlCompileShader(shader);var status=new int[1];GlGetShaderiv(shader,GlCompileStatus,status,0);if(status[0]!=1)throw new InvalidOperationException(GlGetShaderInfoLog(shader));return shader;
    }
    private static void CheckGl(){int error=GlGetError();if(error!=GlNoError)throw new InvalidOperationException($"GLES error 0x{error:X}");}
}
