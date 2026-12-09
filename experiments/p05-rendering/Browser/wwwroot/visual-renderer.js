// Graphics API adapter. All scene geometry, UVs and fire frame descriptors originate in C#.
export function createVisualRenderer(gl) {
    function shader(type, source) {
        const s=gl.createShader(type);
        gl.shaderSource(s,source);
        gl.compileShader(s);
        if(!gl.getShaderParameter(s,gl.COMPILE_STATUS)) throw Error(gl.getShaderInfoLog(s));
        return s;
    }
    function make(vs,fs) {
        const p=gl.createProgram(), v=shader(gl.VERTEX_SHADER,vs), f=shader(gl.FRAGMENT_SHADER,fs);
        gl.attachShader(p,v);gl.attachShader(p,f);gl.linkProgram(p);
        if(!gl.getProgramParameter(p,gl.LINK_STATUS)) throw Error(gl.getProgramInfoLog(p));
        gl.deleteShader(v);gl.deleteShader(f);
        return p;
    }
    const material=make(
        '#version 300 es\nprecision highp float;\nlayout(location=0) in vec3 point;\nlayout(location=1) in vec3 color;\nlayout(location=2) in vec2 uv;\nuniform vec2 viewport;\nout vec3 rgb;\nout vec2 tex;\nout vec2 pos;\nout float projectedDepth;\nvoid main(){gl_Position=vec4(point.x/viewport.x*2.0-1.0,1.0-point.y/viewport.y*2.0,point.z,1.0);rgb=color/255.0;tex=uv;pos=point.xy;projectedDepth=point.z;}',
        '#version 300 es\nprecision highp float;\nin vec3 rgb;\nin vec2 tex;\nin vec2 pos;\nin float projectedDepth;\nuniform float depthRange;\nuniform sampler2D atlas;\nuniform vec2 viewport;\nuniform bool effects;\nuniform vec4 fire;\nuniform vec3 light;\nuniform sampler2D shadeMap;\nuniform vec4 ground;\nuniform bool terrain;\nout vec4 pixel;\nvoid main(){vec4 sampleColor=texture(atlas,tex);if(sampleColor.a<.5)discard;vec3 base=rgb*sampleColor.rgb;if(effects){vec2 local=(pos-ground.xy)/ground.z;float total=-projectedDepth*depthRange;float z=(total-2.0*local.y)/3.0;float sum=total-z;vec2 world=terrain?vec2((sum+local.x)*.5,(sum-local.x)*.5):vec2(local.y+1.0+local.x*.5,local.y+1.0-local.x*.5);float sun=.5+.5*sin(world.x*.055+world.y*.037)*cos(world.y*.043-world.x*.028);vec3 tint=vec3(light.x-0.03,light.x,light.x+0.06)+vec3(1.0,.86,.54)*sun*light.y;if(terrain)tint*=texture(shadeMap,clamp(world/ground.w,0.0,1.0)).r;float glow=max(0.0,1.0-length(pos-fire.xy)/max(1.0,fire.z*5.0));float haze=.085*(1.0-smoothstep(35.0,160.0,world.x+world.y));base=mix(base*tint,vec3(.18,.29,.26),haze)+vec3(1.0,.38,.07)*glow*glow*light.z*fire.w;}pixel=vec4(clamp(base,0.0,1.0),1.0);}'
    );
    const flame=make(
        '#version 300 es\nprecision highp float;\nuniform float depth;\nvoid main(){vec2 xy=vec2(float((gl_VertexID<<1)&2),float(gl_VertexID&2));gl_Position=vec4(xy*2.0-1.0,depth,1.0);}',
        '#version 300 es\nprecision highp float;\nuniform vec2 viewport;\nuniform vec2 bufferSize;\nuniform vec4 fire;\nuniform vec2 spark;\nuniform float cell;\nout vec4 pixel;\nvoid main(){vec2 pos=vec2(gl_FragCoord.x/bufferSize.x*viewport.x,(1.0-gl_FragCoord.y/bufferSize.y)*viewport.y);vec2 q=(floor((pos-fire.xy)/cell)+0.5)*cell;float taper=max(.2,1.0-abs(q.y+fire.z*.15)/fire.z);float d=abs(q.x)/(fire.z*taper)+abs(q.y+fire.z*.2)/fire.z;vec2 sp=floor((pos-spark)/cell)+.5;if(length(sp)<.9){pixel=vec4(1.0,.83,.30,1.0);return;}if(d>1.0)discard;pixel=d<.33?vec4(1.0,1.0,.73,1.0):d<.65?vec4(1.0,.71,.18,1.0):vec4(.98,.28,.05,1.0);}'
    );
    const vao=gl.createVertexArray(), empty=gl.createVertexArray(), vbo=gl.createBuffer(), texture=gl.createTexture(), spriteTexture=gl.createTexture(), shadeTexture=gl.createTexture();
    gl.activeTexture(gl.TEXTURE1);gl.bindTexture(gl.TEXTURE_2D,shadeTexture);
    gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MIN_FILTER,gl.NEAREST);
    gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MAG_FILTER,gl.NEAREST);
    gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_S,gl.CLAMP_TO_EDGE);
    gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_T,gl.CLAMP_TO_EDGE);
    gl.texImage2D(gl.TEXTURE_2D,0,gl.R8,1,1,0,gl.RED,gl.UNSIGNED_BYTE,new Uint8Array([255]));
    gl.activeTexture(gl.TEXTURE0);
    gl.bindVertexArray(vao);gl.bindBuffer(gl.ARRAY_BUFFER,vbo);
    for(const [index,count,offset] of [[0,3,0],[1,3,12],[2,2,24]]) {
        gl.enableVertexAttribArray(index);gl.vertexAttribPointer(index,count,gl.FLOAT,false,32,offset);
    }
    gl.bindVertexArray(null);
    const uniform=(p,n)=>gl.getUniformLocation(p,n);
    const m={viewport:uniform(material,"viewport"),atlas:uniform(material,"atlas"),effects:uniform(material,"effects"),
        fire:uniform(material,"fire"),light:uniform(material,"light"),shade:uniform(material,"shadeMap"),
        ground:uniform(material,"ground"),terrain:uniform(material,"terrain"),depthRange:uniform(material,"depthRange")};
    const f={depth:uniform(flame,"depth"),viewport:uniform(flame,"viewport"),bufferSize:uniform(flame,"bufferSize"),
        fire:uniform(flame,"fire"),spark:uniform(flame,"spark"),cell:uniform(flame,"cell")};
    let count=0, capacityBytes=0, scratchBytes=0;
    const scratch=gl.createBuffer();
    return {
        setTexture(bytes) {
            if(bytes.byteLength!==64)throw Error("Expected C# 4x4 RGBA material texture");
            gl.activeTexture(gl.TEXTURE0);gl.bindTexture(gl.TEXTURE_2D,texture);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MIN_FILTER,gl.NEAREST);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MAG_FILTER,gl.NEAREST);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_S,gl.CLAMP_TO_EDGE);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_T,gl.CLAMP_TO_EDGE);
            gl.texImage2D(gl.TEXTURE_2D,0,gl.RGBA,4,4,0,gl.RGBA,gl.UNSIGNED_BYTE,bytes);
            if(gl.getError()!==gl.NO_ERROR)throw Error("Material texture upload failed");
        },
        setSpriteTexture(bytes) {
            if(bytes.byteLength!==256*128*4)throw Error("Expected prepared sprite atlas");
            gl.activeTexture(gl.TEXTURE0);gl.bindTexture(gl.TEXTURE_2D,spriteTexture);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MIN_FILTER,gl.NEAREST);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MAG_FILTER,gl.NEAREST);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_S,gl.CLAMP_TO_EDGE);
            gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_T,gl.CLAMP_TO_EDGE);
            gl.texImage2D(gl.TEXTURE_2D,0,gl.RGBA,256,128,0,gl.RGBA,gl.UNSIGNED_BYTE,bytes);
            if(gl.getError()!==gl.NO_ERROR)throw Error("Sprite atlas upload failed");
        },
        setGroundShade(bytes,size) {
            if(bytes.byteLength!==size*size)throw Error("Invalid ground shade map");
            gl.activeTexture(gl.TEXTURE1);gl.bindTexture(gl.TEXTURE_2D,shadeTexture);
            gl.pixelStorei(gl.UNPACK_ALIGNMENT,1);
            gl.texImage2D(gl.TEXTURE_2D,0,gl.R8,size,size,0,gl.RED,gl.UNSIGNED_BYTE,bytes);
            gl.pixelStorei(gl.UNPACK_ALIGNMENT,4);
            gl.activeTexture(gl.TEXTURE0);
            if(gl.getError()!==gl.NO_ERROR)throw Error("Ground shade upload failed");
        },
        upload(data,capacity) {
            if(!Number.isSafeInteger(capacity)||capacity<data.byteLength||capacity%4)
                throw Error("Invalid visual buffer capacity");
            gl.bindVertexArray(vao);gl.bindBuffer(gl.ARRAY_BUFFER,vbo);
            if(capacity===data.byteLength) {
                gl.bufferData(gl.ARRAY_BUFFER,data,gl.DYNAMIC_DRAW);
            } else {
                gl.bufferData(gl.ARRAY_BUFFER,capacity,gl.DYNAMIC_DRAW);
                if(data.byteLength)gl.bufferSubData(gl.ARRAY_BUFFER,0,data);
            }
            count=data.length/8;
            capacityBytes=capacity;
            gl.bindVertexArray(null);
        },
        patch(bytes,p) {
            if(p.oldLength!==count*32 || p.newLength>capacityBytes ||
                p.prefixBytes+bytes.byteLength+p.suffixBytes!==p.newLength ||
                p.prefixBytes+p.suffixBytes>p.oldLength ||
                [p.oldLength,p.newLength,p.prefixBytes,p.suffixBytes,bytes.byteLength].some(v=>!Number.isInteger(v)||v<0||v%192))
                throw Error("Invalid visual buffer patch");
            const oldSuffix=p.oldLength-p.suffixBytes, newSuffix=p.newLength-p.suffixBytes;
            let copied=0;
            if(p.suffixBytes && oldSuffix!==newSuffix) {
                // Use a distinct scratch buffer to avoid overlapping self-copy.
                gl.bindBuffer(gl.COPY_READ_BUFFER,vbo);
                gl.bindBuffer(gl.COPY_WRITE_BUFFER,scratch);
                if(scratchBytes<p.suffixBytes) {
                    gl.bufferData(gl.COPY_WRITE_BUFFER,p.suffixBytes,gl.DYNAMIC_COPY);
                    scratchBytes=p.suffixBytes;
                }
                gl.copyBufferSubData(gl.COPY_READ_BUFFER,gl.COPY_WRITE_BUFFER,oldSuffix,0,p.suffixBytes);
                gl.bindBuffer(gl.COPY_READ_BUFFER,scratch);
                gl.bindBuffer(gl.COPY_WRITE_BUFFER,vbo);
                gl.copyBufferSubData(gl.COPY_READ_BUFFER,gl.COPY_WRITE_BUFFER,0,newSuffix,p.suffixBytes);
                copied=2*p.suffixBytes;
                gl.bindBuffer(gl.COPY_READ_BUFFER,null);gl.bindBuffer(gl.COPY_WRITE_BUFFER,null);
            }
            gl.bindBuffer(gl.ARRAY_BUFFER,vbo);
            if(bytes.byteLength)gl.bufferSubData(gl.ARRAY_BUFFER,p.prefixBytes,bytes);
            count=p.newLength/32;
            if(gl.getError()!==gl.NO_ERROR)throw Error("Visual buffer patch failed");
            return {copiedBytes:copied,capacityBytes,scratchBytes};
        },
        draw(info,phase,spritesVisible) {
            const frame=info.fireFrames[phase];
            const enabled=info.effects && !!frame;
            gl.clear(gl.COLOR_BUFFER_BIT|gl.DEPTH_BUFFER_BIT);
            gl.useProgram(material);gl.bindVertexArray(vao);
            gl.activeTexture(gl.TEXTURE0);gl.bindTexture(gl.TEXTURE_2D,texture);
            gl.uniform1i(m.atlas,0);gl.uniform2f(m.viewport,info.width,info.height);
            gl.uniform1i(m.effects,enabled?1:0);
            gl.uniform1i(m.shade,1);gl.uniform1i(m.terrain,1);
            gl.uniform4f(m.ground,info.originX,info.originY,info.scale,info.worldSize);
            gl.uniform1f(m.depthRange,info.depthRange);
            gl.uniform3f(m.light,info.ambient,info.sunlight,info.fireLight);
            gl.uniform4f(m.fire,frame?.x??0,frame?.y??0,frame?.radius??1,frame?.pulse??0);
            const terrainVertices=info.faceCount*6;
            if(count!==(info.faceCount+info.spriteCount)*6)throw Error("Visual batch size mismatch");
            gl.drawArrays(gl.TRIANGLES,0,terrainVertices);
            if(spritesVisible && info.spriteCount) {
                gl.bindTexture(gl.TEXTURE_2D,spriteTexture);
                gl.uniform1i(m.terrain,0);
                gl.drawArrays(gl.TRIANGLES,terrainVertices,info.spriteCount*6);
            }
            if(enabled) {
                gl.useProgram(flame);gl.bindVertexArray(empty);
                gl.uniform1f(f.depth,frame.depth);
                gl.uniform2f(f.viewport,info.width,info.height);
                gl.uniform2f(f.bufferSize,gl.drawingBufferWidth,gl.drawingBufferHeight);
                gl.uniform4f(f.fire,frame.x,frame.y,frame.radius,frame.pulse);
                gl.uniform2f(f.spark,frame.sparkX,frame.sparkY);
                gl.uniform1f(f.cell,info.scale);
                gl.depthMask(false);gl.drawArrays(gl.TRIANGLES,0,3);gl.depthMask(true);
            }
            gl.bindVertexArray(null);
            if(gl.getError()!==gl.NO_ERROR)throw Error("Visual draw failed");
        }
    };
}
