using Android.Opengl;
using Android.Content.Res;
using System.Security.Cryptography;
using Android.Util;
using Java.Nio;
using EGLConfig = Javax.Microedition.Khronos.Egl.EGLConfig;
using Javax.Microedition.Khronos.Opengles;
using Aetherion.Experiments.Rendering;
using static Android.Opengl.GLES20;

namespace Aetherion.Experiments.AndroidGraphics;

// Disposable native API adapter. The shared C# scene owns geometry and projection.
internal sealed partial class NativeRenderer : Java.Lang.Object, GLSurfaceView.IRenderer
{
    private const string Tag = "AETH_GRAPHICS";
    private int program, buffer, viewport, width, height, count, generation;
    private int mode, visualProgram, visualViewport, atlasUniform, materialTexture, spriteTexture, spriteCount;
    private readonly byte[] spriteAtlas;
    private bool dirty = true, failed, lightingPending;
    private bool Visual => mode>=2;
    private int geometryUploads;
    private Camera visualCamera;
    private FireFrame[] fireFrames=[];

    public NativeRenderer(AssetManager assets)
    {
        spriteAtlas=NativeAtlas.Prepare(assets);
    }

    public void OnSurfaceCreated(IGL10? gl, EGLConfig? config)
    {
        Guard(() =>
        {
            generation++;
            var vertex = Compile(GlVertexShader,
                "attribute vec3 point; attribute vec3 color; uniform vec2 viewport; varying vec3 rgb; " +
                "void main(){gl_Position=vec4(point.x/viewport.x*2.0-1.0,1.0-point.y/viewport.y*2.0,point.z,1.0);rgb=color/255.0;}");
            var fragment = Compile(GlFragmentShader,
                "precision mediump float; varying vec3 rgb; void main(){gl_FragColor=vec4(rgb,1.0);}");
            program = GlCreateProgram();
            GlAttachShader(program,vertex);
            GlAttachShader(program,fragment);
            GlBindAttribLocation(program,0,"point");
            GlBindAttribLocation(program,1,"color");
            GlLinkProgram(program);
            var linked = new int[1];
            GlGetProgramiv(program,GlLinkStatus,linked,0);
            if(linked[0]!=1) throw new InvalidOperationException(GlGetProgramInfoLog(program));
            GlDeleteShader(vertex);
            GlDeleteShader(fragment);
            viewport = GlGetUniformLocation(program,"viewport");
            var buffers = new int[1];
            GlGenBuffers(1,buffers,0);
            buffer=buffers[0];
            visualProgram=CreateVisualProgram();
            InitializeLighting();
            visualViewport=GlGetUniformLocation(visualProgram,"viewport");
            atlasUniform=GlGetUniformLocation(visualProgram,"atlas");
            materialTexture=CreateTexture(VoxelScene.MaterialTexture(),4,4);
            spriteTexture=CreateTexture(spriteAtlas,VoxelScene.SpriteAtlasWidth,VoxelScene.SpriteAtlasHeight);
            Log.Info(Tag,$"ATLAS|{generation}|{Convert.ToHexString(SHA256.HashData(spriteAtlas)).ToLowerInvariant()}");
            GlEnable(GlDepthTest);
            GlDepthFunc(GlLess);
            GlDisable(GlDither);
            GlClearColor(20/255f,36/255f,31/255f,1);
            dirty=true;
            CheckGl();
            Log.Info(Tag,$"CONTEXT|{generation}|{GlGetString(GlVersion)}|{GlGetString(GlRenderer)}");
        });
    }

    public void OnSurfaceChanged(IGL10? gl,int w,int h)
    {
        width=w;height=h;
        GlViewport(0,0,w,h);
        dirty=true;
    }

    public void ToggleScene()
    {
        if(mode==2 && !dirty)
        {
            mode=3;
            lightingPending=true;
            return;
        }
        mode=(mode+1)%4;
        dirty=true;
    }

    public void OnDrawFrame(IGL10? gl)
    {
        if(width<=0 || height<=0 || failed) return;
        Guard(() =>
        {
            if(dirty)
            {
                var scene=mode switch { 0=>VoxelScene.Canonical(),1=>VoxelScene.Forest(100),_=>VoxelScene.Clearing() };
                var camera=Visual ? scene.VisualCamera(width,height) : scene.Fit(width,height,mode==0);
                var geometry=Visual ? scene.BuildVisual(camera) : scene.Build(camera);
                spriteCount=Visual ? scene.SpriteCount : 0;
                if(Visual)
                {
                    visualCamera=camera;
                    fireFrames=VoxelScene.FireFrames(camera);
                    UploadShade(scene);
                }
                Upload(geometry);
                Draw(lit:false);
                if(mode==0)
                {
                    VerifyDepth(camera,"forward");
                    var reversed=scene.Build(camera,true);
                    if(reversed.WorldDigest!=geometry.WorldDigest || reversed.GeometryDigest==geometry.GeometryDigest)
                        throw new InvalidOperationException("Reversed reference invalid");
                    Upload(reversed);
                    Draw();
                    VerifyDepth(camera,"reverse");
                }
                if(Visual)
                {
                    var trailOverlap=scene.TrailStoneOverlapCount();
                    if(trailOverlap!=0) throw new InvalidOperationException("Protected trail blocked by stone");
                    Log.Info(Tag,$"TRAIL|{generation}|{trailOverlap}");
                    var withSprites=ReadDigest();
                    Draw(false,lit:false);
                    var withoutSprites=ReadDigest();
                    if(withSprites==withoutSprites) throw new InvalidOperationException("Sprites did not change actual pixels");
                    Draw(lit:false);
                    if(ReadDigest()!=withSprites) throw new InvalidOperationException("Sprite redraw changed pixels");
                    Log.Info(Tag,$"GROVE|{generation}|{spriteCount}|{withSprites}|{withoutSprites}");
                }
                CheckGl();
                var name=mode switch { 0=>"canonical",1=>"forest",_=>"grove" };
                Log.Info(Tag,$"FRAME|{name}|{generation}|{width}|{height}|{geometry.FaceCount}|{geometry.WorldDigest}|{geometry.GeometryDigest}");
                dirty=false;
                if(mode==3) lightingPending=true;
            }
            if(lightingPending)
            {
                VerifyLighting();
                lightingPending=false;
            }
            else
            {
                Draw();
            }
        });
    }

    private static int Compile(int type,string source)
    {
        var shader=GlCreateShader(type);
        GlShaderSource(shader,source);
        GlCompileShader(shader);
        var status=new int[1];
        GlGetShaderiv(shader,GlCompileStatus,status,0);
        if(status[0]!=1) throw new InvalidOperationException(GlGetShaderInfoLog(shader));
        return shader;
    }

    private void Upload(Geometry geometry)
    {
        using var data=ByteBuffer.AllocateDirect(geometry.Bytes.Length)!;
        data.Put(geometry.Bytes);
        data.Position(0);
        GlBindBuffer(GlArrayBuffer,buffer);
        GlBufferData(GlArrayBuffer,geometry.Bytes.Length,data,GlStaticDraw);
        count=geometry.FaceCount*6;
        geometryUploads++;
    }

    private void Draw(bool sprites=true,bool? lit=null,int phase=0)
    {
        GlClear(GlColorBufferBit|GlDepthBufferBit);
        if(Visual)
        {
            GlUseProgram(visualProgram);
            GlUniform2f(visualViewport,width,height);
            GlUniform1i(atlasUniform,0);
            var enabled=lit??mode==3;
            SetMaterialLighting(enabled,phase);
            GlBindBuffer(GlArrayBuffer,buffer);
            GlEnableVertexAttribArray(0);GlEnableVertexAttribArray(1);GlEnableVertexAttribArray(2);
            GlVertexAttribPointer(0,3,GlFloat,false,32,0);
            GlVertexAttribPointer(1,3,GlFloat,false,32,12);
            GlVertexAttribPointer(2,2,GlFloat,false,32,24);
            GlActiveTexture(GlTexture0);
            GlBindTexture(GlTexture2d,materialTexture);
            GlUniform1i(lightUniforms["terrain"],1);
            GlDrawArrays(GlTriangles,0,count);
            if(sprites && spriteCount>0)
            {
                GlBindTexture(GlTexture2d,spriteTexture);
                GlUniform1i(lightUniforms["terrain"],0);
                GlDrawArrays(GlTriangles,count,spriteCount*6);
            }
            GlDisableVertexAttribArray(2);
            if(enabled) DrawFlame(phase);
            return;
        }
        GlUseProgram(program);
        GlUniform2f(viewport,width,height);
        GlBindBuffer(GlArrayBuffer,buffer);
        GlEnableVertexAttribArray(0);
        GlEnableVertexAttribArray(1);
        GlVertexAttribPointer(0,3,GlFloat,false,24,0);
        GlVertexAttribPointer(1,3,GlFloat,false,24,12);
        GlDrawArrays(GlTriangles,0,count);
    }

    private static int CreateVisualProgram()
    {
        var vertex=Compile(GlVertexShader,MaterialVertex);
        var fragment=Compile(GlFragmentShader,MaterialFragment);
        var handle=GlCreateProgram();
        GlAttachShader(handle,vertex);GlAttachShader(handle,fragment);
        GlBindAttribLocation(handle,0,"point");GlBindAttribLocation(handle,1,"color");GlBindAttribLocation(handle,2,"uv");
        GlLinkProgram(handle);
        var status=new int[1];
        GlGetProgramiv(handle,GlLinkStatus,status,0);
        if(status[0]!=1) throw new InvalidOperationException(GlGetProgramInfoLog(handle));
        GlDeleteShader(vertex);GlDeleteShader(fragment);
        return handle;
    }

    private static int CreateTexture(byte[] bytes,int w,int h)
    {
        var names=new int[1];
        GlGenTextures(1,names,0);
        GlBindTexture(GlTexture2d,names[0]);
        GlTexParameteri(GlTexture2d,GlTextureMinFilter,GlNearest);
        GlTexParameteri(GlTexture2d,GlTextureMagFilter,GlNearest);
        GlTexParameteri(GlTexture2d,GlTextureWrapS,GlClampToEdge);
        GlTexParameteri(GlTexture2d,GlTextureWrapT,GlClampToEdge);
        using var data=ByteBuffer.AllocateDirect(bytes.Length)!;
        data.Put(bytes);data.Position(0);
        GlTexImage2D(GlTexture2d,0,GlRgba,w,h,0,GlRgba,GlUnsignedByte,data);
        CheckGl();
        return names[0];
    }

    private string ReadDigest()
    {
        var bytes=new byte[checked(width*height*4)];
        using var buffer=ByteBuffer.AllocateDirect(bytes.Length)!;
        GlReadPixels(0,0,width,height,GlRgba,GlUnsignedByte,buffer);
        CheckGl();
        buffer.Position(0);buffer.Get(bytes);
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }

    private void VerifyDepth(Camera camera,string order)
    {
        (int X,int Y,int R,int G,int B)[] probes=[(0,-12,80,200,120),(12,6,64,160,96),(-12,6,48,120,72)];
        using var pixel=ByteBuffer.AllocateDirect(4)!;
        foreach(var (x,y,r,g,b) in probes)
        {
            GlReadPixels((int)MathF.Round(camera.OriginX+x),height-1-(int)MathF.Round(camera.OriginY+y),
                1,1,GlRgba,GlUnsignedByte,pixel);
            var actual=new[]{unchecked((byte)pixel.Get(0)),unchecked((byte)pixel.Get(1)),unchecked((byte)pixel.Get(2))};
            if(Math.Abs(actual[0]-r)>2 || Math.Abs(actual[1]-g)>2 || Math.Abs(actual[2]-b)>2)
                throw new InvalidOperationException($"Depth {order}: {string.Join(",",actual)} vs {r},{g},{b}");
        }
        CheckGl();
        Log.Info(Tag,$"DEPTH|{order}|{generation}|PASS");
    }

    private static void CheckGl()
    {
        var error=GlGetError();
        if(error!=GlNoError) throw new InvalidOperationException($"GL error 0x{error:x}");
    }

    private void Guard(Action action)
    {
        if(failed) return;
        try { action(); }
        catch(Exception ex)
        {
            failed=true;
            Log.Error(Tag,"FAIL: "+ex);
        }
    }
}
