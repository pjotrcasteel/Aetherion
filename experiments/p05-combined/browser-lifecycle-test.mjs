// Controlled JS lifecycle/telemetry unit checks; not desktop/browser/device performance evidence.
import assert from 'node:assert/strict';
import {readFile} from 'node:fs/promises';
const source=await readFile(new URL('./Browser/wwwroot/diagnostic.js',import.meta.url),'utf8');
const {initialize}=await import('data:text/javascript;base64,'+Buffer.from(source).toString('base64'));
const flush=()=>new Promise(resolve=>setImmediate(resolve));
function fixture(){
  const elements=new Map(), listeners={}, rafs=new Map(), calls=[], downloads=[];
  let rafId=0,time=0,tick=0,frame=0,paused=false,releaseStart;
  const ctx={fillRect(){},strokeRect(){}};
  function element(id){const e={id,dataset:{},listeners:{},textContent:'',disabled:false,checked:true,value:'',width:320,height:160,addEventListener(n,f){this.listeners[n]=f;},getContext(){return ctx;},getBoundingClientRect(){return {left:0,top:0,width:320,height:160};}};elements.set(id,e);return e;}
  for(const id of ['stage','status','start','calibrate','pause','export','pressure','device'])element(id);
  globalThis.document={hidden:false,querySelector(q){return elements.get(q.slice(1));},addEventListener(n,f){listeners[n]=f;},createElement(){return {click(){}};}};
  Object.defineProperty(globalThis,'navigator',{value:{userAgent:'test'},configurable:true});globalThis.screen={width:320,height:160};globalThis.devicePixelRatio=1;
  globalThis.fetch=async()=>({ok:true,text:async()=> 'a'.repeat(40)});globalThis.requestAnimationFrame=f=>{rafs.set(++rafId,f);return rafId;};globalThis.cancelAnimationFrame=id=>rafs.delete(id);
  globalThis.URL.createObjectURL=blob=>{downloads.push(blob);return 'blob:test';};globalThis.URL.revokeObjectURL=()=>{};
  const dotnet={invokeMethodAsync:async(n,...args)=>{calls.push([n,...args]);switch(n){case 'Start':return releaseStart?new Promise(r=>releaseStart=r):undefined;case 'Preview':return {voxels:[6,5,3,0],effects:[1,2]};case 'CalibratePressure':return 38000;case 'Pause':paused=true;return;case 'Resume':paused=false;return;case 'Advance':case 'AdvanceCalibrated':assert(!paused,'advance cannot run paused');frame++;tick++;return {tick,profile:2,destroyed:0,fluidVolume:8,debtUs:0,voxels:[6,5,3,0],effects:[1,2],sample:{frame,totalUs:20}};case 'Digest':return 'd'.repeat(64);default:return '';}}};
  initialize(dotnet);
  return {elements,calls,rafs,downloads,click:async id=>{elements.get(id).listeners.click();await flush();},touch:async(x,y)=>{elements.get('stage').listeners.pointerdown({clientX:x,clientY:y,pointerType:'touch'});},hide:async hidden=>{document.hidden=hidden;listeners.visibilitychange();await flush();},step:async ms=>{assert.equal(rafs.size,1,'one pending RAF');time+=ms;const [id,f]=rafs.entries().next().value;rafs.delete(id);f(time);await flush();},holdStart:()=>{releaseStart=()=>{};},releaseStart:()=>releaseStart()};
}
const a=fixture();await a.click('calibrate');assert.equal(a.elements.get('status').dataset.phase,'idle');
for(let i=0;i<302;i++)await a.step(33.333);assert.equal(a.elements.get('status').dataset.phase,'render');
assert.equal(a.calls.filter(c=>c[0].startsWith('Advance')).length,0);assert(a.calls.find(c=>c[0]==='CalibratePressure')[1].length>=300);
await a.hide(true);assert.equal(a.rafs.size,0);await a.hide(false);assert.equal(a.rafs.size,1);
for(let i=0;i<22&&a.elements.get('status').dataset.phase==='render';i++)await a.step(500);assert.equal(a.elements.get('status').dataset.phase,'live');
assert.equal(a.calls.filter(c=>c[0].startsWith('Advance')).length,0);
await a.step(33);await a.step(41);await a.step(130);await a.touch(10,11);await a.touch(20,21);await flush();
assert.deepEqual(a.calls.filter(c=>c[0]==='Touch').map(c=>c.slice(1)),[[10,11,'touch'],[20,21,'touch']]);
await a.hide(true);assert.equal(a.rafs.size,0);await a.hide(false);await a.step(1000);assert.equal(a.calls.filter(c=>c[0]==='AdvanceCalibrated').at(-1)[1],0,'resume excludes hidden time');
for(let i=0;i<32&&a.elements.get('status').dataset.state!=='complete';i++)await a.step(1000);
assert.equal(a.elements.get('status').dataset.state,'complete');await a.click('export');const report=JSON.parse(await a.downloads[0].text());
assert(report.completed_calibration&&!report.completed_5_min);assert.equal(report.pressure_threshold_us,38000);
assert(report.calibration_frames.some(f=>f.phase==='idle'));assert(report.calibration_frames.some(f=>f.phase==='render'));assert(report.events.some(e=>e.event==='pause'&&e.reason==='visibility'));
assert(report.browser_frames.some(f=>f.raf_interval_us===41000&&f.absolute_miss_30&&f.cadence_pressure));assert(report.browser_frames.some(f=>!f.status_updated));
const b=fixture();b.holdStart();await b.click('calibrate');await b.hide(true);b.releaseStart();await flush();assert.equal(b.rafs.size,0);assert.equal(b.elements.get('status').dataset.state,'paused');await b.hide(false);assert.equal(b.rafs.size,1);
console.log('PASS calibration phases, pressure telemetry, throttled status, immutable touches, hidden-start race and suspend/resume');
