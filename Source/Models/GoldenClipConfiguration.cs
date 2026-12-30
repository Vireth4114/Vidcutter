using System;

namespace Celeste.Mod.Vidcutter.Models;

public record GoldenClipConfiguration(
    string CutoffRoom,
    GoldenClipMode ClipMode,
    TimeSpan SecondsBeforeEnd
);