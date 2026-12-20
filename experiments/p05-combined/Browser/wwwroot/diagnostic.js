// Presentation, observed browser timing and operator controls only. All workload/state logic is C#.
export function initialize(dotnet) {
  const stage=document.querySelector('#stage'),ctx=stage.getContext('2d'),status=document.querySelector('#status'),start=document.querySelector('#start'),pause=document.querySelector('#pause'),exportButton=document.querySelector('#export');
  const targetUs=300_000_000;
  let pending=Promise.resolve(),active=false,started=false,finished=false,hidden=false,userPaused=false,epoch=0,raf=0,last=null,elapsedTotal=0,frames=[],events=[],lastTouch=null;
  let source='unavailable';fetch('source-sha.txt',{cache:'no-store'}).then(r=>r.ok?r.text():'unavailable').then(s=>source=s.trim()).catch(()=>{});
  const enqueue=(work)=>{pending=pending.then(work).catch(fail);return pending;};
  function fail(error){active=false;finished=true;epoch++;cancelAnimationFrame(raf);status.textContent='FAILED: '+String(error);status.dataset.state='failed';pause.disabled=true;exportButton.disabled=!started;}
  function render(report){
    ctx.fillStyle='#18282c';ctx.fillRect(0,0,320,160);
    for(let i=0;i<report.effects.length;i+=2){ctx.fillStyle='rgba(219,180,102,.14)';ctx.fillRect(32+report.effects[i],8+report.effects[i+1],1,1);}
    const palette=['#000000','#61766a','#aa8a5a','#b9a2c6'];
    for(let i=0;i<report.voxels.length;i+=4){ctx.fillStyle=report.voxels[i+3]?'#dc9661':palette[report.voxels[i+2]];ctx.fillRect(12+report.voxels[i]*8,144-report.voxels[i+1]*8,8,8);}
    if(lastTouch){ctx.strokeStyle='#e7c786';ctx.strokeRect(lastTouch[0]-5,lastTouch[1]-5,10,10);}
  }
  function schedule(){if(active){const token=epoch;raf=requestAnimationFrame(ts=>enqueue(()=>loop(ts,token)));}}
  async function loop(ts,token){
    if(!active||token!==epoch)return;
    const delta=last===null?0:Math.round((ts-last)*1000);last=ts;
    if(delta>2_000_000)throw Error('Observed callback gap >2 s without suspension event; run is not valid.');
    elapsedTotal+=delta;
    // Controlled pressure window is a test stimulus, not a measured thermal condition.
    const injected=document.querySelector('#pressure').checked&&(Math.floor(elapsedTotal/1e6)%60>=20)&&(Math.floor(elapsedTotal/1e6)%60<40);
    const t0=performance.now();const report=await dotnet.invokeMethodAsync('Advance',delta,injected);const t1=performance.now();
    render(report);const t2=performance.now();
    frames.push({frame:report.sample.frame,tick:report.tick,raf_interval_us:delta,interop_round_trip_us:Math.round((t1-t0)*1000),render_submit_us:Math.round((t2-t1)*1000),injected_pressure:injected});
    status.textContent=`Tick ${report.tick} · profile ${report.profile}/2 · ${Math.floor(elapsedTotal/1e6)} / 300 s\nDestroyed voxels ${report.destroyed} · fluid ${report.fluidVolume}\nDebt ${report.debtUs} µs · C# ${report.sample.totalUs} µs`;
    status.dataset.tick=String(report.tick);status.dataset.state='running';
    if(elapsedTotal>=targetUs){active=false;finished=true;epoch++;await dotnet.invokeMethodAsync('Pause');status.dataset.state='complete';status.textContent+='\nCOMPLETE — export observed evidence';pause.disabled=true;return;}
    schedule();
  }
  function suspend(reason){active=false;epoch++;cancelAnimationFrame(raf);last=null;return enqueue(async()=>{active=false;epoch++;cancelAnimationFrame(raf);last=null;if(started&&!finished){await dotnet.invokeMethodAsync('Pause');events.push({event:'pause',reason,at_ms:performance.now(),last_tick:Number(status.dataset.tick||0)});status.dataset.state='paused';status.textContent='Paused — protected tick frozen';}});}
  function resume(reason){return enqueue(async()=>{if(started&&!finished&&!hidden&&!userPaused&&!active){await dotnet.invokeMethodAsync('Resume');events.push({event:'resume',reason,at_ms:performance.now(),last_tick:Number(status.dataset.tick||0)});last=null;active=true;epoch++;schedule();}});}
  start.addEventListener('click',()=>enqueue(async()=>{
    if(started)return;start.disabled=true;await dotnet.invokeMethodAsync('Start');started=true;pause.disabled=false;exportButton.disabled=false;events.push({event:'start',at_ms:performance.now()});
    if(!hidden&&!userPaused){active=true;epoch++;schedule();}else{await dotnet.invokeMethodAsync('Pause');status.dataset.state='paused';status.textContent='Paused — protected tick frozen';}
  }));
  pause.addEventListener('click',()=>{if(!userPaused){userPaused=true;pause.textContent='Resume';suspend('operator');}else{userPaused=false;pause.textContent='Pause';resume('operator');}});
  document.addEventListener('visibilitychange',()=>{hidden=document.hidden;if(hidden)suspend('visibility');else resume('visibility');});
  stage.addEventListener('pointerdown',e=>{if(!started)return;const r=stage.getBoundingClientRect();lastTouch=[Math.round((e.clientX-r.left)*stage.width/r.width),Math.round((e.clientY-r.top)*stage.height/r.height)];events.push({event:'pointerdown',pointer_type:e.pointerType,at_ms:performance.now(),x:lastTouch[0],y:lastTouch[1]});const [x,y]=lastTouch;const pointer=e.pointerType;enqueue(()=>dotnet.invokeMethodAsync('Touch',x,y,pointer));});
  exportButton.addEventListener('click',()=>{
    userPaused=true;pause.textContent='Resume';suspend('export');enqueue(async()=>{
      const evidence={source_sha:source,platform_claim:'unverified_operator_observation',device_observation:document.querySelector('#device').value,user_agent:navigator.userAgent,screen:{width:screen.width,height:screen.height,devicePixelRatio:devicePixelRatio},date:new Date().toISOString(),active_elapsed_us:elapsedTotal,completed_5_min:finished&&status.dataset.state==='complete',protected_digest:await dotnet.invokeMethodAsync('Digest'),workload_csv:await dotnet.invokeMethodAsync('Samples'),lifecycle_csv:await dotnet.invokeMethodAsync('Lifecycle'),touch_csv:await dotnet.invokeMethodAsync('Touches'),browser_frames:frames,events};
      const url=URL.createObjectURL(new Blob([JSON.stringify(evidence)],{type:'application/json'}));const a=document.createElement('a');a.href=url;a.download='aetherion-p05-combined-device.json';a.click();setTimeout(()=>URL.revokeObjectURL(url),1000);
    });
  });
  status.dataset.ready='true';status.dataset.state='ready';status.textContent='C# ready — press Start.\nNo physical-device result is inferred.';
}
