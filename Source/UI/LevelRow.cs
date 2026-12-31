using System;
using System.Linq;
using System.Text.RegularExpressions;
using Celeste.Mod.Vidcutter.Models;
using Microsoft.Xna.Framework;
using static Celeste.TextMenu;

namespace Celeste.Mod.Vidcutter.UI;

public class LevelRow : Button {
    public int Index { get; set; }
    private string LabelIndex => Index >= 0 ? $"{Index + 1}." : "";
    private bool Colored => Index >= 0;
    
    public LevelInAVideo Data { get; }
    public CustomEaseInSubHeader SubHeader { get; }

    public override float Height() => ActiveFont.HeightOf(Label);

    public LevelRow(LevelInAVideo levelInAVideo) : base(GetLabel(levelInAVideo)) {
        Index = -1;
        Data = levelInAVideo;
        SubHeader = new CustomEaseInSubHeader(levelInAVideo.VideoName);
        OnEnter += () => SubHeader.FadeVisible = true;
        OnLeave += () => SubHeader.FadeVisible = false;
    }

    private static string GetLabel(LevelInAVideo levelInAVideo) {
        LoggedString lastLog = levelInAVideo.Logs.Last();
        string completion;
        int goldenRunsCount = levelInAVideo.Logs.Count(log => log.Event == "GOLDEN GRAB");
        if (goldenRunsCount != 0) {
            if (levelInAVideo.Logs.Any(log => log.Event == "GOLDEN")) {
                completion = Dialog.Clean("VIDCUTTER_GOLDEN_COLLECTED");
            } else {
                completion = $"{goldenRunsCount} " + Dialog.Clean("VIDCUTTER_GOLDEN_RUNS");
            }
        } else {
            if (lastLog.Event == "LEVEL COMPLETE") {
                completion = Dialog.Clean("VIDCUTTER_LEVEL_CLEARED");
            } else {
                completion = Dialog.Clean("VIDCUTTER_LEVEL_UNTIL") + $" {lastLog.Room}";
            }
        }
        return WordWrap($"{levelInAVideo.Level} ({completion})");
    }

    private static string WordWrap(string text) {
        return string.Join(
            Environment.NewLine,
            Regex.Matches(text, @"(.{1,60})(\s+|$)").Select(m => m.Groups[1].Value)
        );
    }
    
    public override void Render(Vector2 position, bool highlighted) {
        float alpha = Container.Alpha;
        Color color;
        if (highlighted) {
            color = Container.HighlightColor;
        } else if (Colored) {
            color = Color.Goldenrod;
        } else {
            color = Color.White;
        }
        color *= alpha;
        Color strokeColor = Color.Black * (alpha * alpha * alpha);
        Vector2 justify = new(0f, 0.5f);
        Vector2 positionIndex = position + new Vector2(-100f, 0f);
        ActiveFont.DrawOutline(LabelIndex, positionIndex, justify, Vector2.One, color, 2f, strokeColor);
        ActiveFont.DrawOutline(Label, position, justify, Vector2.One, color, 2f, strokeColor);
    }
}