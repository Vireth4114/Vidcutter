using System;

namespace Celeste.Mod.Vidcutter.Models;

public class GoldenClipConfiguration {
    public string CutoffRoom { get; set; }
    public GoldenClipMode ClipMode { get; set; } = GoldenClipMode.FromCutoff;
    public float SecondsBeforeEnd { get; set; } = 5;
    public GoldenClipMode CollectClipMode { get; set; } = GoldenClipMode.FromStartOfRun;
    public float SecondsBeforeCollect { get; set; } = 10;
}