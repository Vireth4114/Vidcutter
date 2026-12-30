using System;
using System.Collections.Generic;
using System.Linq;
using Celeste.Mod.Vidcutter.Models;

namespace Celeste.Mod.Vidcutter.Services.GameplayClips;

public class GoldenClipProcessor(GoldenClipConfiguration configuration, ClipDelays clipDelays) : IClipProcessor {
    private readonly GameplayClipFactory _clipFactory = new(clipDelays);
    public List<TimedGameplayClip> GetTimedClipsFromLogs(List<LoggedString> logs) {
        List<TimedGameplayClip> processedClips = [];
        List<LoggedString> logsInRun = [];
        bool inGolden = false;
        foreach (LoggedString log in logs) {
            if (log.Event == "GOLDEN GRAB") {
                inGolden = true;
            }
            if (log.Event == "GOLDEN DEATH" || log.Event == "GOLDEN") {
                logsInRun.Add(log with { Time = log.Time + TimeSpan.FromSeconds(1)});
                TimedGameplayClip timedGameplayClip = GetGameplayClip(logsInRun);
                if (timedGameplayClip != null) {
                    processedClips.Add(timedGameplayClip);
                }
                logsInRun.Clear();
                inGolden = false;
            }
            if (inGolden) {
                logsInRun.Add(log);
            }
        }
        return processedClips;
    }

    private TimedGameplayClip GetGameplayClip(List<LoggedString> logsInRun) {
        if (logsInRun.Count == 0) {
            return null;
        }
        LoggedString lastLog = logsInRun.Last();
        if (configuration.ClipMode == GoldenClipMode.CutLastSeconds) {
            return _clipFactory.CreateTimedFromEndLog(configuration.SecondsBeforeEnd, lastLog);
        }
        LoggedString startLog;
        switch (configuration.ClipMode) {
            case GoldenClipMode.FromStartOfRun:
                startLog = logsInRun.FirstOrDefault(); break;
            case GoldenClipMode.FromCutoff:
                startLog = logsInRun.FirstOrDefault(value => value.Room == configuration.CutoffRoom); break;
            case GoldenClipMode.FromLastRoom:
                startLog = logsInRun.FirstOrDefault(value => value.Room == lastLog.Room); break;
            default:
                throw new InvalidOperationException("Unauthorized golden clip mode");
        }
        return startLog != null ? _clipFactory.Create(startLog, lastLog).ToTimedGameplayClip() : null;
    }
}