// Browser transport and graphics API adapter only. C# owns fixture, projection and intents.
import { createVisualRenderer } from "./visual-renderer.js";
const background = [20, 36, 31];
const floatsPerFace = 36;
let stage, canvas, glCanvas, context, gl, program, buffer, viewportUniform, dotnet;
let vertices, metadata, active = "canvas", resizeObserver, pointer, pending = Promise.resolve();
let uploadMs = 0, uploads = 0, uploadBytes = 0, interopCalls = 0;
let capabilities, texels, visualRenderer, spriteAtlasInfo;
let phase = 0, spritesVisible = true;
let lastUploadMode = null, lastPatch = null;
function shader(type, source) {
    const s = gl.createShader(type);
    gl.shaderSource(s, source);
    gl.compileShader(s);
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw Error(gl.getShaderInfoLog(s));
    return s;
}
function setupGl() {
    gl = glCanvas.getContext("webgl2", { alpha: false, antialias: false, depth: true, preserveDrawingBuffer: true });
    if (!gl) throw Error("WebGL 2 unavailable");
    program = gl.createProgram();
    const vs = shader(gl.VERTEX_SHADER, '#version 300 es\nprecision highp float;\nlayout(location=0) in vec3 point;\nlayout(location=1) in vec3 color;\nuniform vec2 viewport;\nout vec3 rgb;\nvoid main(){gl_Position=vec4(point.x/viewport.x*2.0-1.0,1.0-point.y/viewport.y*2.0,point.z,1.0);rgb=color/255.0;}');
    const fs = shader(gl.FRAGMENT_SHADER, '#version 300 es\nprecision highp float;\nin vec3 rgb;\nout vec4 pixel;\nvoid main(){pixel=vec4(rgb,1.0);}');
    gl.attachShader(program, vs);
    gl.attachShader(program, fs);
    gl.linkProgram(program);
    if (!gl.getProgramParameter(program, gl.LINK_STATUS)) throw Error(gl.getProgramInfoLog(program));
    gl.deleteShader(vs);
    gl.deleteShader(fs);
    gl.useProgram(program);
    viewportUniform = gl.getUniformLocation(program, "viewport");
    buffer = gl.createBuffer();
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 24, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 3, gl.FLOAT, false, 24, 12);
    gl.enable(gl.DEPTH_TEST);
    gl.depthFunc(gl.LESS);
    gl.disable(gl.DITHER);
    gl.clearColor(background[0] / 255, background[1] / 255, background[2] / 255, 1);
    gl.clearDepth(1);
    visualRenderer = createVisualRenderer(gl);
    const debug = gl.getExtension("WEBGL_debug_renderer_info");
    capabilities = { version: gl.getParameter(gl.VERSION), renderer: debug ? gl.getParameter(debug.UNMASKED_RENDERER_WEBGL) : gl.getParameter(gl.RENDERER),
        vendor: debug ? gl.getParameter(debug.UNMASKED_VENDOR_WEBGL) : gl.getParameter(gl.VENDOR),
        timerQuerySupported: !!gl.getExtension("EXT_disjoint_timer_query_webgl2"), gpuTiming: null,
        drawingBufferPreserved: true, antialias: false, textureSampling: "not exercised: solid material faces" };
}
function dimensions() {
    return [stage.clientWidth, stage.clientHeight];
}
function sizeBuffers() {
    const dpr = devicePixelRatio;
    for (const surface of [canvas, glCanvas]) {
        const w = Math.max(1, Math.round(metadata.width * dpr)), h = Math.max(1, Math.round(metadata.height * dpr));
        if (surface.width !== w || surface.height !== h) {
            surface.width = w;
            surface.height = h;
        }
    }
    context.setTransform(canvas.width / metadata.width, 0, 0, canvas.height / metadata.height, 0, 0);
    context.imageSmoothingEnabled = false;
    gl.viewport(0, 0, glCanvas.width, glCanvas.height);
}
function enqueue(action) {
    const next = pending.then(action);
    pending = next.catch(error => { console.error(error); });
    return next;
}
export function start(reference) {
    dotnet = reference;
    stage = document.querySelector("#stage");
    canvas = document.querySelector("#canvas2d");
    glCanvas = document.querySelector("#canvasgl");
    context = canvas.getContext("2d", { alpha: false });
    if (!context) throw Error("Canvas 2D unavailable");
    setupGl();
    context.imageSmoothingEnabled = false;
    stage.addEventListener("pointerdown", e => {
        pointer = { id: e.pointerId, x: e.clientX, y: e.clientY };
        stage.setPointerCapture(e.pointerId);
    });
    stage.addEventListener("pointercancel", () => { pointer = null; });
    stage.addEventListener("pointerup", e => {
        if (!pointer || pointer.id !== e.pointerId) return;
        const rect = stage.getBoundingClientRect();
        const dx = e.clientX - pointer.x, dy = e.clientY - pointer.y;
        pointer = null;
        enqueue(() => dotnet.invokeMethodAsync("Pointer", e.clientX - rect.left, e.clientY - rect.top, dx, dy));
    });
    resizeObserver = new ResizeObserver(() => {
        if (!metadata) return;
        const [w,h] = dimensions();
        if (w !== metadata.width || h !== metadata.height) enqueue(() => dotnet.invokeMethodAsync("Resize", w,h));
    });
    resizeObserver.observe(stage);
    window.probe = {
        setScene: size => enqueue(() => dotnet.invokeMethodAsync("SetScene", size)),
        impact: localized => enqueue(() => dotnet.invokeMethodAsync("Impact", localized)),
        focusImpact: focused => enqueue(() => dotnet.invokeMethodAsync("FocusImpact", focused)),
        setCulling: enabled => enqueue(() => dotnet.invokeMethodAsync("SetCulling", enabled)),
        setReferencePacking: enabled => enqueue(() => dotnet.invokeMethodAsync("SetReferencePacking", enabled)),
        choose,
        info: () => ({ ...metadata, active, dpr: devicePixelRatio, bufferWidth: canvas.width, bufferHeight: canvas.height,
            uploadMs, uploads, uploadBytes, interopCalls, capabilities, phase, spriteAtlasInfo, lastUploadMode, lastPatch }),
        reverseFaces: reverse => enqueue(() => dotnet.invokeMethodAsync("ReverseFaces", reverse)),
        textureProbe,
        setEffects: enabled => enqueue(() => dotnet.invokeMethodAsync("SetEffects", enabled)),
        setPhase,
        setSpritesVisible: visible => { spritesVisible = !!visible; draw(); },
        bench
    };
    return dimensions();
}
export function upload(bytes, info) {
    const start = performance.now();
    // One typed byte-array transfer per camera/fixture change, no interop per face or frame.
    vertices = new Float32Array(bytes.buffer.slice(bytes.byteOffset, bytes.byteOffset + bytes.byteLength));
    metadata = info;
    lastUploadMode = "full";
    lastPatch = null;
    if (vertices.length !== (info.faceCount + info.spriteCount) * (info.visual ? 48 : floatsPerFace)) throw Error("Malformed face batch");
    sizeBuffers();
    phase = 0;
    spritesVisible = true;
    if (info.visual) {
        visualRenderer.upload(vertices,info.bufferCapacityBytes);
        active = "webgl";
        canvas.hidden = true;
        glCanvas.hidden = false;
    } else {
        gl.bindVertexArray(null);
        gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
        gl.bufferData(gl.ARRAY_BUFFER, vertices, gl.STATIC_DRAW);
    }
    if (gl.getError() !== gl.NO_ERROR) throw Error("WebGL upload failed");
    uploads++;
    interopCalls++;
    uploadBytes += vertices.byteLength;
    uploadMs = performance.now() - start;
    draw();
    stage.dataset.ready = "true";
    document.querySelector("#status").textContent = info.voxelCount + " voxels · " + info.faceCount + " faces · " + active;
}
export function uploadPatch(bytes,info,patch) {
    const start=performance.now();
    if(!metadata?.visual || !metadata.damage || !info.visual || !info.damage ||
        metadata.geometryDigest!==patch.baseGeometryDigest ||
        patch.newLength!==(info.faceCount+info.spriteCount)*192 ||
        metadata.bufferCapacityBytes!==info.bufferCapacityBytes || patch.newLength>info.bufferCapacityBytes ||
        metadata.width!==info.width || metadata.height!==info.height ||
        metadata.scale!==info.scale || metadata.originX!==info.originX || metadata.originY!==info.originY)
        throw Error("Visual patch baseline mismatch");
    const result=visualRenderer.patch(bytes,patch);
    metadata=info;
    // Visual draws use GPU state only, not the old CPU-side transport copy.
    vertices=new Float32Array(0);
    phase=0;
    spritesVisible=true;
    lastUploadMode="patch";
    lastPatch={...patch,...result,transferredBytes:bytes.byteLength};
    uploads++;interopCalls++;uploadBytes+=bytes.byteLength;
    uploadMs=performance.now()-start;
    draw();
    document.querySelector("#status").textContent=info.voxelCount+" voxels · "+info.faceCount+" faces · "+active;
}
export function intent(x,y) {
    const label = document.querySelector("#intent");
    label.dataset.x = String(x);
    label.dataset.y = String(y);
    label.textContent = "Ground intent: " + x.toFixed(2) + ", " + y.toFixed(2);
}
export function choose(name) {
    if (name !== "canvas" && name !== "webgl") throw Error("Unknown renderer");
    if (metadata?.visual && name !== "webgl") throw Error("Visual materials require WebGL");
    active = name;
    canvas.hidden = active !== "canvas";
    glCanvas.hidden = active !== "webgl";
    if (metadata) {
        draw();
        document.querySelector("#status").textContent = metadata.voxelCount + " voxels · " + metadata.faceCount + " faces · " + active;
    }
}
function draw() {
    if (!vertices) return;
    if (metadata.visual) {
        visualRenderer.draw(metadata, phase, spritesVisible);
        return;
    }
    if (active === "canvas") {
        context.fillStyle = "rgb(20,36,31)";
        context.fillRect(0, 0, metadata.width, metadata.height);
        for (let i = 0; i < vertices.length; i += floatsPerFace) {
            context.fillStyle = "rgb(" + vertices[i+3] + "," + vertices[i+4] + "," + vertices[i+5] + ")";
            context.beginPath();
            context.moveTo(vertices[i], vertices[i+1]);
            for (const offset of [6,12,30]) context.lineTo(vertices[i+offset], vertices[i+offset+1]);
            context.closePath();
            context.fill();
        }
    } else {
        gl.useProgram(program);
        gl.bindVertexArray(null);
        gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
        gl.uniform2f(viewportUniform, metadata.width, metadata.height);
        gl.drawArrays(gl.TRIANGLES, 0, vertices.length / 6);
        if (gl.getError() !== gl.NO_ERROR) throw Error("WebGL draw failed");
    }
}
export function setMaterialTexture(bytes) {
    visualRenderer.setTexture(bytes);
}
export async function setSpriteTexture(bytes, regions) {
    // One-time graphics asset preparation only. C# supplies source/target rectangles and root anchors.
    const bitmaps = [];
    try {
        for (const [file,w,h] of [["live-trees.png",768,448],["forest-kit.png",1024,833]]) {
            const response = await fetch(new URL("./art/"+file, import.meta.url));
            if (!response.ok) throw Error("Missing historical artwork");
            const bitmap = await createImageBitmap(await response.blob());
            bitmaps.push(bitmap);
            if (bitmap.width !== w || bitmap.height !== h) throw Error("Unexpected source atlas dimensions");
        }
        const atlas = document.createElement("canvas");
        atlas.width = 256;
        atlas.height = 128;
        const ctx = atlas.getContext("2d", {willReadFrequently:true});
        ctx.imageSmoothingEnabled = false;
        ctx.putImageData(new ImageData(new Uint8ClampedArray(bytes), atlas.width, atlas.height), 0, 0);
        const stats = [];
        for (const r of regions) {
            ctx.drawImage(bitmaps[r.sourceAtlas], r.sourceX, r.sourceY, r.sourceWidth, r.sourceHeight, r.x, r.y, r.width, r.height);
            const pixels = ctx.getImageData(r.x,r.y,r.width,r.height).data;
            const colors = new Set();
            let opaque = 0, transparent = 0;
            for (let i=0;i<pixels.length;i+=4) {
                if (pixels[i+3] >= 128) {
                    opaque++;
                    colors.add((pixels[i]<<16)|(pixels[i+1]<<8)|pixels[i+2]);
                } else transparent++;
            }
            if (opaque === 0 || transparent === 0 || colors.size < 2) throw Error("Invalid artwork crop");
            stats.push({opaque,transparent,colors:colors.size});
        }
        spriteAtlasInfo = {width:atlas.width,height:atlas.height,treeRegions:stats.slice(0,6),vegetationRegions:stats.slice(6)};
        visualRenderer.setSpriteTexture(new Uint8Array(ctx.getImageData(0,0,atlas.width,atlas.height).data));
    } finally { for (const bitmap of bitmaps) bitmap.close(); }
}
export function setGroundShade(bytes,size) {
    visualRenderer.setGroundShade(bytes,size);
}
export function setEffects(enabled) {
    if (!metadata?.visual) throw Error("Visual scene only");
    metadata = { ...metadata, effects: enabled };
    draw();
}
function setPhase(index) {
    if (!metadata?.visual || !Number.isInteger(index) || index < 0 || index >= metadata.fireFrames.length)
        throw Error("Invalid C# effect frame");
    phase = index;
    draw();
}
export function setTexture(bytes) {
    if (bytes.byteLength !== 16) throw Error("Invalid 2x2 RGBA texture");
    texels = new Uint8Array(bytes);
}
// Separate diagnostic surfaces. This verifies API sampling, not the forest mesh material path.
function textureProbe() {
    if (!texels) throw Error("Missing C# texture fixture");
    const size = 16 * devicePixelRatio;
    const source = document.createElement("canvas");
    source.width = source.height = 2;
    source.getContext("2d").putImageData(new ImageData(new Uint8ClampedArray(texels), 2, 2), 0, 0);
    const reference = document.createElement("canvas");
    reference.width = reference.height = size;
    const ctx = reference.getContext("2d", {alpha:false});
    ctx.imageSmoothingEnabled = false;
    ctx.drawImage(source, 0, 0, size, size);

    const gpu = document.createElement("canvas");
    gpu.width = gpu.height = size;
    const g = gpu.getContext("webgl2", {alpha:false, antialias:false, preserveDrawingBuffer:true});
    if (!g) throw Error("Texture probe WebGL unavailable");
    function compile(type, code) {
        const s = g.createShader(type);
        g.shaderSource(s, code);
        g.compileShader(s);
        if (!g.getShaderParameter(s, g.COMPILE_STATUS)) throw Error(g.getShaderInfoLog(s));
        return s;
    }
    const p = g.createProgram();
    const vs = compile(g.VERTEX_SHADER, '#version 300 es\nprecision highp float;\nout vec2 uv;\nvoid main(){vec2 xy=vec2(float((gl_VertexID<<1)&2),float(gl_VertexID&2));gl_Position=vec4(xy*2.0-1.0,0.0,1.0);uv=vec2(xy.x,1.0-xy.y);}');
    const fs = compile(g.FRAGMENT_SHADER, '#version 300 es\nprecision highp float;\nin vec2 uv;\nuniform sampler2D image;\nout vec4 pixel;\nvoid main(){pixel=texture(image,uv);}');
    g.attachShader(p,vs);g.attachShader(p,fs);g.linkProgram(p);
    if (!g.getProgramParameter(p,g.LINK_STATUS)) throw Error(g.getProgramInfoLog(p));
    g.useProgram(p);
    const texture = g.createTexture();
    g.activeTexture(g.TEXTURE0);g.bindTexture(g.TEXTURE_2D,texture);
    g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MIN_FILTER,g.NEAREST);
    g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MAG_FILTER,g.NEAREST);
    g.texParameteri(g.TEXTURE_2D,g.TEXTURE_WRAP_S,g.CLAMP_TO_EDGE);
    g.texParameteri(g.TEXTURE_2D,g.TEXTURE_WRAP_T,g.CLAMP_TO_EDGE);
    g.texImage2D(g.TEXTURE_2D,0,g.RGBA,2,2,0,g.RGBA,g.UNSIGNED_BYTE,texels);
    g.uniform1i(g.getUniformLocation(p,"image"),0);
    g.disable(g.DITHER);g.viewport(0,0,size,size);
    g.drawArrays(g.TRIANGLES,0,3);
    if (g.getError() !== g.NO_ERROR) throw Error("Texture probe draw failed");
    const result = {canvas:reference.toDataURL(),webgl:gpu.toDataURL(),size};
    g.deleteTexture(texture);g.deleteProgram(p);g.deleteShader(vs);g.deleteShader(fs);
    return result;
}
async function bench(name, warmupMs, durationMs) {
    choose(name);
    // Browser frame intervals and CPU submission time, not measured GPU execution time.
    const before = window.probe.info();
    await new Promise(resolve => {
        const start = performance.now();
        function warm() {
            if (metadata.visual && metadata.effects && metadata.fireFrames.length)
                phase = Math.floor((performance.now() - start)/125) % metadata.fireFrames.length;
            draw();
            if (performance.now() - start >= warmupMs) resolve();
            else requestAnimationFrame(warm);
        }
        requestAnimationFrame(warm);
    });
    const intervals = [], submission = [];
    await new Promise(resolve => {
        let start = null, last = null;
        function frame(timestamp) {
            if (start === null) start = timestamp;
            if (last !== null) intervals.push(timestamp - last);
            last = timestamp;
            const begin = performance.now();
            if (metadata.visual && metadata.effects && metadata.fireFrames.length)
                phase = Math.floor((timestamp - start)/125) % metadata.fireFrames.length;
            draw();
            submission.push(performance.now() - begin);
            if (timestamp - start >= durationMs) resolve();
            else requestAnimationFrame(frame);
        }
        requestAnimationFrame(frame);
    });
    return { backend: name, intervals, submission, warmupMs, durationMs, metadata: before,
        drawCallsPerFrame: name === "webgl" ? (1 + (metadata.visual && metadata.spriteCount && spritesVisible ? 1 : 0) + (metadata.visual && metadata.effects && metadata.fireFrames.length ? 1 : 0)) : metadata.faceCount, gpuMs: null,
        endRevision: metadata.revision, endUploads: uploads, heap: performance.memory ? performance.memory.usedJSHeapSize : null };
}
