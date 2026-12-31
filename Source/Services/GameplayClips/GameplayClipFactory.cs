
using System;
using Celeste.Mod.Vidcutter.Models;

namespace Celeste.Mod.Vidcutter.Services.GameplayClips;

public class GameplayClipFactory(ClipDelays delays) {
    public GameplayClip Create(LoggedString start, LoggedString end) {
        return new GameplayClip(
            start,
            end,
            delays.Start,
            GetEndDelay(end.Event)
        );
    }

    public TimedGameplayClip CreateTimedFromEndLog(TimeSpan secondsBeforeEnd, LoggedString end) {
        return new TimedGameplayClip(
            end.Time + TimeSpan.FromSeconds(GetEndDelay(end.Event)) - secondsBeforeEnd,
            end.Time + TimeSpan.FromSeconds(GetEndDelay(end.Event))
        );
    }

    private float GetEndDelay(string endEvent) {
        return endEvent is "LEVEL COMPLETE" or "GOLDEN" ? delays.Complete : delays.End;
    }
}