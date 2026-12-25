// Presentation, observed browser timing and operator controls only. All workload/state logic is C#.
export function initialize(dotnet) {
  const stage=document.querySelector('#stage'),ctx=stage.getContext('2d'),status=document.querySelector('#status'),start=document.querySelector('#start'),calibrate=document.querySelector('#calibrate'),pause=document.querySelector('#pause'),exportButton=document.querySelector('#export');
  const phaseTarget={idle:10_000_000,render:10_000_000,live:30_000_000};
  let pending=Promise.resolve(),active=false,started=false,finished=false,hidden=document.hidden,userPaused=false,epoch=0,raf=0,last=null,elapsedTotal=0,phaseElapsed=0,frames=[],calibrationFrames=[],events=[],lastTouch=null;
  let calibrated=false,phase='live',threshold=25_000,preview=null,lastReport=null,lastStatus=-Infinity;
  let source='unavailable';fetch('source-sha.txt',{cache:'no-store'}).then(r=>r.ok?r.text():'unavailable').then(s=>source=s.trim()).catch(()=>{});
  const enqueue=(work)=>{pending=pending.then(work).catch(fail);return pending;};
  function fail(error){active=false;finished=true;epoch++;cancelAnimationFrame(raf);status.textContent='FAILED: '+String(error);status.dataset.state='failed';pause.disabled=true;exportButton.disabled=!started;}
  function render(report){
    ctx.fillStyle='#18282c';ctx.fillRect(0,0,320,160);
    ctx.fillStyle='rgba(219,180,102,.14)';
    for(let i=0;i<report.effects.length;i+=2)ctx.fillRect(32+report.effects[i],8+report.effects[i+1],1,1);
    const palette=['#000000','#61766a','#aa8a5a','#b9a2c6'];
    for(let i=0;i<report.voxels.length;i+=4){ctx.fillStyle=report.voxels[i+3]?'#dc9661':palette[report.voxels[i+2]];ctx.fillRect(12+report.voxels[i]*8,144-report.voxels[i+1]*8,8,8);}
    if(lastTouch){ctx.strokeStyle='#e7c786';ctx.strokeRect(lastTouch[0]-5,lastTouch[1]-5,10,10);}
  }
  function statusUpdate(force=false){
    const now=performance.now();if(!force&&now-lastStatus<250)return false;
    lastStatus=now;
    if(lastReport){const r=lastReport;status.textContent=`Tick ${r.tick} · profile ${r.profile}/2 · ${Math.floor(elapsedTotal/1e6)} / ${calibrated?30:300} s\nDestroyed voxels ${r.destroyed} · fluid ${r.fluidVolume}\nDebt ${r.debtUs} µs · C# ${r.sample.totalUs} µs\nPressure threshold ${threshold/1000} ms; pacing targets 16.7 / 33.3 ms`;
      status.dataset.tick=String(r.tick);}
    return true;
  }
  function schedule(){if(active){const token=epoch;raf=requestAnimationFrame(ts=>enqueue(()=>loop(ts,token)));}}
  function phaseLabel(){status.dataset.phase=phase;status.dataset.state='running';status.textContent=phase==='idle'?'Idle RAF calibration — 10 seconds (no render/workload)':phase==='render'?'Render-only calibration — 10 seconds (fixed C# packet)':`Live workload — ${calibrated?30:300} seconds; pacing targets 16.7 / 33.3 ms`;}
  async function loop(ts,token){
    if(!active||token!==epoch)return;
    const delta=last===null?0:Math.round((ts-last)*1000);last=ts;
    if(delta>2_000_000||delta<0)throw Error('Observed callback gap outside range without suspension event; run is not valid.');
    if(calibrated&&phase!=='live'){
      phaseElapsed+=delta;const t0=performance.now();if(phase==='render')render(preview);
      calibrationFrames.push({phase,raf_interval_us:delta,render_submit_us:phase==='render'?Math.round((performance.now()-t0)*1000):0});
      if(phaseElapsed>=phaseTarget[phase]){
        events.push({event:'phase_complete',phase,active_us:phaseElapsed,at_ms:performance.now()});
        if(phase==='idle'){
          threshold=await dotnet.invokeMethodAsync('CalibratePressure',calibrationFrames.filter(f=>f.phase==='idle'&&f.raf_interval_us>0).map(f=>f.raf_interval_us));
          phase='render';
        }else phase='live';
        phaseElapsed=0;last=null;phaseLabel();
      }
      schedule();return;
    }
    elapsedTotal+=delta;
    // Controlled pressure window is a test stimulus, not a measured thermal condition.
    const second=Math.floor(elapsedTotal/1e6),injected=document.querySelector('#pressure').checked&&(calibrated?(second>=5&&second<10):(second%60>=20&&second%60<40));
    const t0=performance.now();const report=calibrated?await dotnet.invokeMethodAsync('AdvanceCalibrated',delta,injected,threshold):await dotnet.invokeMethodAsync('Advance',delta,injected);const t1=performance.now();
    render(report);const t2=performance.now();lastReport=report;
    const updated=statusUpdate(),t3=performance.now();
    frames.push({frame:report.sample.frame,tick:report.tick,raf_interval_us:delta,interop_round_trip_us:Math.round((t1-t0)*1000),render_submit_us:Math.round((t2-t1)*1000),injected_pressure:injected,cadence_pressure:delta>threshold,debt_pressure:report.debtUs>=33333,absolute_miss_60:delta>16667,absolute_miss_30:delta>33333,status_updated:updated,status_update_us:Math.round((t3-t2)*1000)});
    if(status.dataset.state!=='running')status.dataset.state='running';
    if(elapsedTotal>=(calibrated?phaseTarget.live:300_000_000)){active=false;finished=true;epoch++;await dotnet.invokeMethodAsync('Pause');statusUpdate(true);status.dataset.state='complete';status.textContent+='\nCOLLECTION COMPLETE — export observed evidence (not performance acceptance)';pause.disabled=true;return;}
    schedule();
  }
  function suspend(reason){active=false;epoch++;cancelAnimationFrame(raf);last=null;return enqueue(async()=>{active=false;epoch++;cancelAnimationFrame(raf);last=null;if(started&&!finished){await dotnet.invokeMethodAsync('Pause');statusUpdate(true);events.push({event:'pause',reason,phase,at_ms:performance.now(),last_tick:lastReport?.tick??0});status.dataset.state='paused';status.textContent='Paused — protected tick frozen';}});}
  function resume(reason){return enqueue(async()=>{if(started&&!finished&&!hidden&&!userPaused&&!active){await dotnet.invokeMethodAsync('Resume');events.push({event:'resume',reason,phase,at_ms:performance.now(),last_tick:lastReport?.tick??0});last=null;active=true;epoch++;if(calibrated&&phase!=='live')phaseLabel();schedule();}});}
  function begin(useCalibration){return enqueue(async()=>{
    if(started)return;start.disabled=true;calibrate.disabled=true;calibrated=useCalibration;phase=calibrated?'idle':'live';await dotnet.invokeMethodAsync('Start');
    if(calibrated)preview=await dotnet.invokeMethodAsync('Preview');
    started=true;pause.disabled=false;exportButton.disabled=false;events.push({event:'start',mode:calibrated?'calibrated-v1':'legacy-v1',at_ms:performance.now()});phaseLabel();
    if(!hidden&&!userPaused){active=true;epoch++;schedule();}else{await dotnet.invokeMethodAsync('Pause');status.dataset.state='paused';status.textContent='Paused — protected tick frozen';}
  });}
  start.addEventListener('click',()=>begin(false));calibrate.addEventListener('click',()=>begin(true));
  pause.addEventListener('click',()=>{if(!userPaused){userPaused=true;pause.textContent='Resume';suspend('operator');}else{userPaused=false;pause.textContent='Pause';resume('operator');}});
  document.addEventListener('visibilitychange',()=>{hidden=document.hidden;if(hidden)suspend('visibility');else resume('visibility');});
  stage.addEventListener('pointerdown',e=>{if(!started||phase!=='live'||finished)return;const r=stage.getBoundingClientRect();lastTouch=[Math.round((e.clientX-r.left)*stage.width/r.width),Math.round((e.clientY-r.top)*stage.height/r.height)];events.push({event:'pointerdown',pointer_type:e.pointerType,at_ms:performance.now(),x:lastTouch[0],y:lastTouch[1]});const [x,y]=lastTouch;const pointer=e.pointerType;enqueue(()=>dotnet.invokeMethodAsync('Touch',x,y,pointer));});
  exportButton.addEventListener('click',()=>{
    userPaused=true;pause.textContent='Resume';suspend('export');enqueue(async()=>{
      const evidence={source_sha:source,platform_claim:'unverified_operator_observation',device_observation:document.querySelector('#device').value,user_agent:navigator.userAgent,screen:{width:screen.width,height:screen.height,devicePixelRatio:devicePixelRatio},date:new Date().toISOString(),active_elapsed_us:elapsedTotal,completed_5_min:!calibrated&&finished&&status.dataset.state==='complete',completed_calibration:calibrated&&finished&&status.dataset.state==='complete',pressure_mode:calibrated?'calibrated-v1':'legacy-v1',pressure_threshold_us:threshold,calibration_frames:calibrationFrames,protected_digest:await dotnet.invokeMethodAsync('Digest'),workload_csv:await dotnet.invokeMethodAsync('Samples'),lifecycle_csv:await dotnet.invokeMethodAsync('Lifecycle'),touch_csv:await dotnet.invokeMethodAsync('Touches'),browser_frames:frames,events};
      const url=URL.createObjectURL(new Blob([JSON.stringify(evidence)],{type:'application/json'}));const a=document.createElement('a');a.href=url;a.download='aetherion-p05-combined-device.json';a.click();setTimeout(()=>URL.revokeObjectURL(url),1000);
    });
  });
  status.dataset.ready='true';status.dataset.state='ready';status.textContent='C# ready — choose short calibration or legacy run.\nNo physical-device result is inferred.';
}
