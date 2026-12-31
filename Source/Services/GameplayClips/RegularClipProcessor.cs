using System.Collections.Generic;
using System.Linq;
using Celeste.Mod.Vidcutter.Models;

namespace Celeste.Mod.Vidcutter.Services.GameplayClips;

public class RegularClipProcessor(ClipDelays delays) : IClipProcessor {
    private readonly GameplayClipFactory _clipFactory = new(delays);

    public RegularClipProcessor() : this(new ClipDelays(0, 0, 0)) { }

    public List<TimedGameplayClip> GetTimedClipsFromLogs(List<LoggedString> logs) {
        return GetClipsFromLogs(logs).Select(clip => clip.ToTimedGameplayClip()).ToList();
    }

    public List<GameplayClip> GetClipsFromLogs(List<LoggedString> logs) {
        List<GameplayClip> processedClips = [];
        List<LoggedString> logsForCurrentClip = [];
        for (int i = 0; i < logs.Count; i++) {
            LoggedString currentLine = logs[i];
            LoggedString nextLine = i < logs.Count - 1 ? logs[i + 1] : null;

            if (currentLine.Event == "RESTART CHAPTER") {
                processedClips = processedClips.Where(clip => clip.Level != currentLine.Level).ToList();
                logsForCurrentClip.Clear();
                continue;
            }

            if (nextLine != null && nextLine.Level == currentLine.Level && nextLine.IsCleared() && nextLine.CountTowardsClear != false) {
                logsForCurrentClip.Add(currentLine);
                continue;
            }

            if (logsForCurrentClip.Count == 0)
                continue;
            
            LoggedString clipEnd = currentLine;

            if (clipEnd.BackToStartOfInterRoom()) {
                clipEnd = LastClearedLogToRoom(logsForCurrentClip, clipEnd.Room);
                if (clipEnd == null) {
                    logsForCurrentClip.Clear();
                    continue;
                }
            }
        
            processedClips.Add(_clipFactory.Create(logsForCurrentClip[0], clipEnd));
            logsForCurrentClip.Clear();
        }
        return processedClips;
    }

    private LoggedString LastClearedLogToRoom(List<LoggedString> logs, string room) {
        return logs.LastOrDefault(log => log.Room == room && log.IsCleared() && !log.BackToStartOfInterRoom());
    }
}