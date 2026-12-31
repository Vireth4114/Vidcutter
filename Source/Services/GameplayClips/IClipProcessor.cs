using System.Collections.Generic;
using Celeste.Mod.Vidcutter.Models;

namespace Celeste.Mod.Vidcutter.Services.GameplayClips;

public interface IClipProcessor {
    public List<TimedGameplayClip> GetTimedClipsFromLogs(List<LoggedString> logs);
}