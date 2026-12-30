using System;

namespace Celeste.Mod.Vidcutter.Models;

public record GameplayClip(LoggedString Start, LoggedString End, float StartDelay = 0, float EndDelay = 0) {
    public DateTime StartTimeWithDelay => Start.Time + TimeSpan.FromSeconds(StartDelay);

    public DateTime EndTimeWithDelay => End.Time + TimeSpan.FromSeconds(EndDelay);

    public double Duration => (EndTimeWithDelay - StartTimeWithDelay).TotalSeconds;

    public string Level => Start.Level;

    public bool IsInVideo(VideoFile video) {
        return video.IsDuringVideo(StartTimeWithDelay) || video.IsDuringVideo(EndTimeWithDelay);
    }

    public override string ToString() {
        return $"Start: {Start:hh:mm:ss.fff}, End: {End:hh:mm:ss.fff}";
    }

    public TimedGameplayClip ToTimedGameplayClip() {
        return new TimedGameplayClip(StartTimeWithDelay, EndTimeWithDelay);
    }
}