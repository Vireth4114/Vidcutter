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
        bool takeRun = false;
        foreach (LoggedString log in logs) {
            if (log.Event == "GOLDEN GRAB") {
                inGolden = true;
            }
            if (inGolden) {
                logsInRun.Add(log);
                takeRun |= log.Room == configuration.CutoffRoom;
            }
            if (log.Event is "GOLDEN DEATH" or "GOLDEN") {
                bool isGoldenCollect = log.Event == "GOLDEN";
                if (isGoldenCollect || takeRun) {
                    TimedGameplayClip timedGameplayClip = GetGameplayClip(logsInRun, isGoldenCollect);
                    if (timedGameplayClip != null) {
                        processedClips.Add(timedGameplayClip);
                    }
                }
                logsInRun.Clear();
                inGolden = false;
                takeRun = false;
            }
        }
        return processedClips;
    }

    private TimedGameplayClip GetGameplayClip(List<LoggedString> logsInRun, bool goldenCollect) {
        GoldenClipMode clipMode = goldenCollect ? configuration.CollectClipMode : configuration.ClipMode;
        if (logsInRun.Count == 0 || clipMode == GoldenClipMode.NoClip) {
            return null;
        }
        LoggedString lastLog = logsInRun.Last();
        if (clipMode == GoldenClipMode.CutLastSeconds) {
            float secondsBefore = goldenCollect ? configuration.SecondsBeforeCollect : configuration.SecondsBeforeEnd;
            return _clipFactory.CreateTimedFromEndLog(TimeSpan.FromSeconds(secondsBefore), lastLog);
        }
        LoggedString startLog = clipMode switch {
            GoldenClipMode.FromStartOfRun => logsInRun.FirstOrDefault(),
            GoldenClipMode.FromCutoff => logsInRun.FirstOrDefault(value => value.Room == configuration.CutoffRoom),
            GoldenClipMode.FromLastRoom => logsInRun.FirstOrDefault(value => value.Room == lastLog.Room),
            _ => throw new InvalidOperationException("Unauthorized golden clip mode")
        };
        return startLog != null ? _clipFactory.Create(startLog, lastLog).ToTimedGameplayClip() : null;
    }
}