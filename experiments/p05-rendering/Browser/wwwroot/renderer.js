// Browser transport and graphics API adapter only. C# owns fixture, projection and intents.
const background = [20, 36, 31];
const floatsPerFace = 36;
let stage, canvas, glCanvas, context, gl, program, buffer, viewportUniform, dotnet;
let vertices, metadata, active = "canvas", resizeObserver, pointer, pending = Promise.resolve();
let uploadMs = 0, uploads = 0, uploadBytes = 0, interopCalls = 0;
let capabilities;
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
        choose,
        info: () => ({ ...metadata, active, dpr: devicePixelRatio, bufferWidth: canvas.width, bufferHeight: canvas.height,
            uploadMs, uploads, uploadBytes, interopCalls, capabilities }),
        bench
    };
    return dimensions();
}
export function upload(bytes, info) {
    const start = performance.now();
    // One typed byte-array transfer per camera/fixture change, no interop per face or frame.
    vertices = new Float32Array(bytes.buffer.slice(bytes.byteOffset, bytes.byteOffset + bytes.byteLength));
    metadata = info;
    if (vertices.length !== info.faceCount * floatsPerFace) throw Error("Malformed face batch");
    sizeBuffers();
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, vertices, gl.STATIC_DRAW);
    if (gl.getError() !== gl.NO_ERROR) throw Error("WebGL upload failed");
    uploads++;
    interopCalls++;
    uploadBytes += vertices.byteLength;
    uploadMs = performance.now() - start;
    draw();
    stage.dataset.ready = "true";
    document.querySelector("#status").textContent = info.voxelCount + " voxels · " + info.faceCount + " faces · " + active;
}
export function intent(x,y) {
    const label = document.querySelector("#intent");
    label.dataset.x = String(x);
    label.dataset.y = String(y);
    label.textContent = "Ground intent: " + x.toFixed(2) + ", " + y.toFixed(2);
}
export function choose(name) {
    if (name !== "canvas" && name !== "webgl") throw Error("Unknown renderer");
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
        gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
        gl.uniform2f(viewportUniform, metadata.width, metadata.height);
        gl.drawArrays(gl.TRIANGLES, 0, vertices.length / 6);
        if (gl.getError() !== gl.NO_ERROR) throw Error("WebGL draw failed");
    }
}
async function bench(name, warmupMs, durationMs) {
    choose(name);
    // Browser frame intervals and CPU submission time, not measured GPU execution time.
    const before = window.probe.info();
    await new Promise(resolve => {
        const start = performance.now();
        function warm() {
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
            draw();
            submission.push(performance.now() - begin);
            if (timestamp - start >= durationMs) resolve();
            else requestAnimationFrame(frame);
        }
        requestAnimationFrame(frame);
    });
    return { backend: name, intervals, submission, warmupMs, durationMs, metadata: before,
        drawCallsPerFrame: name === "webgl" ? 1 : metadata.faceCount, gpuMs: null,
        endRevision: metadata.revision, endUploads: uploads, heap: performance.memory ? performance.memory.usedJSHeapSize : null };
}
