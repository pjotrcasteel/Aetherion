using Android.Util;
using Java.Nio;
using Aetherion.Experiments.Rendering;
using static Android.Opengl.GLES20;

namespace Aetherion.Experiments.AndroidGraphics;

internal sealed partial class NativeRenderer
{
    // Same cosmetic material formula as the browser experiment, adapted to GLSL ES 1.00.
    // No lighting or fire effect modifies the shared scene or geometry.
    private const string MaterialVertex = """
        precision highp float;
        attribute vec3 point; attribute vec3 color; attribute vec2 uv;
        uniform vec2 viewport;
        varying vec3 rgb; varying vec2 tex; varying vec2 pos; varying float projectedDepth;
        void main(){
            gl_Position=vec4(point.x/viewport.x*2.0-1.0,1.0-point.y/viewport.y*2.0,point.z,1.0);
            rgb=color/255.0;tex=uv;pos=point.xy;projectedDepth=point.z;
        }
        """;
    private const string MaterialFragment = """
        precision highp float;
        varying vec3 rgb; varying vec2 tex; varying vec2 pos; varying float projectedDepth;
        uniform float depthRange; uniform sampler2D atlas; uniform bool effects;
        uniform vec4 fire; uniform vec3 light; uniform sampler2D shadeMap; uniform vec4 ground; uniform bool terrain;
        void main(){
            vec4 c=texture2D(atlas,tex);if(c.a<.5)discard;
            vec3 base=rgb*c.rgb;
            if(effects){
                vec2 local=(pos-ground.xy)/ground.z;
                float total=-projectedDepth*depthRange;
                float z=(total-2.0*local.y)/3.0;float sum=total-z;
                vec2 world=terrain?vec2((sum+local.x)*.5,(sum-local.x)*.5):
                    vec2(local.y+1.0+local.x*.5,local.y+1.0-local.x*.5);
                float sun=.5+.5*sin(world.x*.055+world.y*.037)*cos(world.y*.043-world.x*.028);
                vec3 tint=vec3(light.x-0.03,light.x,light.x+0.06)+vec3(1.0,.86,.54)*sun*light.y;
                if(terrain)tint*=texture2D(shadeMap,clamp(world/ground.w,0.0,1.0)).r;
                float glow=max(0.0,1.0-length(pos-fire.xy)/max(1.0,fire.z*5.0));
                float haze=.085*(1.0-smoothstep(35.0,160.0,world.x+world.y));
                base=mix(base*tint,vec3(.18,.29,.26),haze)+vec3(1.0,.38,.07)*glow*glow*light.z*fire.w;
            }
            gl_FragColor=vec4(clamp(base,0.0,1.0),1.0);
        }
        """;
    private const string FlameVertex = """
        attribute vec2 point; uniform float depth;
        void main(){gl_Position=vec4(point,depth,1.0);}
        """;
    private const string FlameFragment = """
        precision highp float;
        uniform vec2 viewport;uniform vec4 fire;uniform vec2 spark;uniform float cell;
        void main(){
            vec2 pos=vec2(gl_FragCoord.x,viewport.y-gl_FragCoord.y);
            vec2 q=(floor((pos-fire.xy)/cell)+0.5)*cell;
            float taper=max(.2,1.0-abs(q.y+fire.z*.15)/fire.z);
            float d=abs(q.x)/(fire.z*taper)+abs(q.y+fire.z*.2)/fire.z;
            vec2 sp=floor((pos-spark)/cell)+.5;
            if(length(sp)<.9){gl_FragColor=vec4(1.0,.83,.30,1.0);return;}
            if(d>1.0)discard;
            gl_FragColor=d<.33?vec4(1.0,1.0,.73,1.0):d<.65?vec4(1.0,.71,.18,1.0):vec4(.98,.28,.05,1.0);
        }
        """;
    private readonly Dictionary<string,int> lightUniforms=new();
    private readonly Dictionary<string,int> flameUniforms=new();
    private int flameProgram,flameBuffer,shadeTexture,worldSize;

    private void InitializeLighting()
    {
        foreach(var name in new[]{"effects","fire","light","shadeMap","ground","terrain","depthRange"})
            lightUniforms[name]=GlGetUniformLocation(visualProgram,name);
        var vertex=Compile(GlVertexShader,FlameVertex);
        var fragment=Compile(GlFragmentShader,FlameFragment);
        flameProgram=GlCreateProgram();
        GlAttachShader(flameProgram,vertex);GlAttachShader(flameProgram,fragment);
        GlBindAttribLocation(flameProgram,0,"point");
        GlLinkProgram(flameProgram);
        var status=new int[1];
        GlGetProgramiv(flameProgram,GlLinkStatus,status,0);
        if(status[0]!=1) throw new InvalidOperationException(GlGetProgramInfoLog(flameProgram));
        GlDeleteShader(vertex);GlDeleteShader(fragment);
        foreach(var name in new[]{"depth","viewport","fire","spark","cell"})
            flameUniforms[name]=GlGetUniformLocation(flameProgram,name);
        if(lightUniforms.Values.Any(v=>v<0)||flameUniforms.Values.Any(v=>v<0))
            throw new InvalidOperationException("Lighting uniforms unavailable");
        var names=new int[1];GlGenBuffers(1,names,0);flameBuffer=names[0];
        float[] triangle=[-1,-1,3,-1,-1,3];
        var bytes=new byte[triangle.Length*sizeof(float)];
        System.Buffer.BlockCopy(triangle,0,bytes,0,bytes.Length);
        using var data=ByteBuffer.AllocateDirect(bytes.Length)!;
        data.Put(bytes);data.Position(0);
        GlBindBuffer(GlArrayBuffer,flameBuffer);
        GlBufferData(GlArrayBuffer,bytes.Length,data,GlStaticDraw);
        shadeTexture=0; // New context: do not delete a name belonging to the old context.
        CheckGl();
    }

    private void UploadShade(VoxelScene scene)
    {
        if(shadeTexture!=0) GlDeleteTextures(1,new[]{shadeTexture},0);
        worldSize=scene.Size;
        var shade=scene.GroundShadeTexture();
        var rgba=new byte[shade.Length*4];
        for(var i=0;i<shade.Length;i++)
        {
            rgba[i*4]=rgba[i*4+1]=rgba[i*4+2]=shade[i];rgba[i*4+3]=255;
        }
        GlActiveTexture(GlTexture1);
        shadeTexture=CreateTexture(rgba,worldSize,worldSize);
        GlActiveTexture(GlTexture0);
    }

    private void SetMaterialLighting(bool enabled,int phase)
    {
        GlUniform1i(lightUniforms["effects"],enabled?1:0);
        GlUniform1i(lightUniforms["shadeMap"],1);
        GlActiveTexture(GlTexture1);GlBindTexture(GlTexture2d,shadeTexture);
        GlActiveTexture(GlTexture0);
        var frame=fireFrames[phase];
        var light=VoxelScene.VisualLight;
        GlUniform4f(lightUniforms["fire"],frame.X,frame.Y,frame.Radius,frame.Pulse);
        GlUniform3f(lightUniforms["light"],light.Ambient,light.Sunlight,light.FireLight);
        GlUniform4f(lightUniforms["ground"],visualCamera.OriginX,visualCamera.OriginY,visualCamera.Scale,worldSize);
        GlUniform1f(lightUniforms["depthRange"],visualCamera.DepthRange);
    }

    private void DrawFlame(int phase)
    {
        var frame=fireFrames[phase];
        GlUseProgram(flameProgram);
        GlUniform1f(flameUniforms["depth"],frame.Depth);
        GlUniform2f(flameUniforms["viewport"],width,height);
        GlUniform4f(flameUniforms["fire"],frame.X,frame.Y,frame.Radius,frame.Pulse);
        GlUniform2f(flameUniforms["spark"],frame.SparkX,frame.SparkY);
        GlUniform1f(flameUniforms["cell"],visualCamera.Scale);
        GlBindBuffer(GlArrayBuffer,flameBuffer);
        GlEnableVertexAttribArray(0);GlDisableVertexAttribArray(1);
        GlVertexAttribPointer(0,2,GlFloat,false,8,0);
        GlDepthMask(false);
        GlDrawArrays(GlTriangles,0,3);
        GlDepthMask(true);
    }

    private void VerifyLighting()
    {
        var uploads=geometryUploads;
        Draw(lit:false);
        var unlit=ReadDigest();
        var phases=new List<string>();
        for(var phase=0;phase<fireFrames.Length;phase++)
        {
            Draw(lit:true,phase:phase);
            phases.Add(ReadDigest());
        }
        Draw(lit:false);
        if(ReadDigest()!=unlit || phases.Contains(unlit) || phases.Distinct().Count()<4 || geometryUploads!=uploads)
            throw new InvalidOperationException("Lighting parity, animation or upload invariant failed");
        Draw(lit:true);
        if(ReadDigest()!=phases[0]) throw new InvalidOperationException("Lighting redraw differs");
        Log.Info(Tag,$"LIGHT|{generation}|{uploads}|{geometryUploads}|{unlit}|{string.Join(",",phases)}");
    }
}
