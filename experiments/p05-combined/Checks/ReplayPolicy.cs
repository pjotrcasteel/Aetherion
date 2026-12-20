using System.Text.Json;
using Aetherion.Experiments.Combined;

// Schema only: never treats a report or replay as physical-device provenance or pacing acceptance.
internal readonly record struct ReplayPolicy(int Threshold,bool Revised,string Collection)
{
    public static ReplayPolicy Read(JsonElement report)
    {
        const string historicalSource="952e236873ef8523bfc18eb6dca0b93dfcac4ae6";
        bool historical=report.GetProperty("source_sha").GetString()==historicalSource;
        if(!report.TryGetProperty("pressure_mode",out var mode))
        {
            if(!historical)throw new InvalidDataException("legacy schema is only supported for the original source");
            return new(0,false,"historical report");
        }
        if(historical)throw new InvalidDataException("revised schema does not originate from the historical source");
        long active=report.GetProperty("active_elapsed_us").GetInt64();
        bool fiveMinute=report.GetProperty("completed_5_min").GetBoolean(),calibration=report.GetProperty("completed_calibration").GetBoolean();
        int threshold=report.GetProperty("pressure_threshold_us").GetInt32();
        var phases=report.GetProperty("calibration_frames");
        if(mode.GetString()=="legacy-v1")
        {
            if(threshold!=25_000||phases.GetArrayLength()!=0||calibration||active<0||active>302_000_000||(fiveMinute&&active<300_000_000))throw new InvalidDataException("legacy mode/duration mismatch");
            return new(0,true,fiveMinute?"legacy collection complete":"legacy collection partial");
        }
        if(mode.GetString()!="calibrated-v1"||fiveMinute||active<0||active>32_000_000||(calibration&&active<30_000_000))throw new InvalidDataException("calibrated mode/duration mismatch");
        var positiveIdle=new List<int>();long idle=0,render=0;bool rendering=false;
        foreach(var f in phases.EnumerateArray())
        {
            var phase=f.GetProperty("phase").GetString();int interval=f.GetProperty("raf_interval_us").GetInt32();int submit=f.GetProperty("render_submit_us").GetInt32();
            if(interval<0||interval>2_000_000||submit<0)throw new InvalidDataException("invalid calibration interval/submission");
            if(phase=="idle"&&!rendering)
            {
                if(submit!=0||idle>=10_000_000)throw new InvalidDataException("idle render or extra sample after phase end");
                idle+=interval;if(interval>0)positiveIdle.Add(interval);
            }
            else if(phase=="render")
            {
                if(idle<10_000_000||render>=10_000_000)throw new InvalidDataException("render phase order or extra sample after phase end");
                rendering=true;render+=interval;
            }
            else throw new InvalidDataException("unknown or out-of-order calibration phase");
        }
        // Replaying live work requires a complete idle/render calibration; partial pre-live exports are retained but not replayable.
        if(idle<10_000_000||idle>12_000_000||render<10_000_000||render>12_000_000||CombinedSession.CalibratePressure(positiveIdle.ToArray())!=threshold)
            throw new InvalidDataException("calibration threshold or phase duration mismatch");
        return new(threshold,true,calibration?"calibration collection complete":"calibration live collection partial");
    }
}
