using System;

namespace Celeste.Mod.Vidcutter.Models;

public record TimedGameplayClip(DateTime StartTime, DateTime EndTime) {
    public double Duration => (EndTime - StartTime).TotalSeconds;

    public override string ToString() {
        return $"Start: {StartTime:hh:mm:ss.fff}, End: {EndTime:hh:mm:ss.fff}";
    }
}