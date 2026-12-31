using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Celeste.Mod.Vidcutter.Models;

public class LevelInAVideo(string videoPath, string level) {
    public readonly string VideoPath = videoPath;
    public readonly string Level = level;
    public string VideoName => Path.GetFileName(VideoPath);
    public List<LoggedString> Logs { get; init; }
    
    public bool HasLog(LoggedString log) {
        return log.Level == Level && log.Time >= Logs.First().Time && log.Time <= Logs.Last().Time;
    }
}