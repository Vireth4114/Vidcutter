using Celeste.Mod.Vidcutter.Exceptions;
using Celeste.Mod.Vidcutter.Models;
using Celeste.Mod.Vidcutter.Progress.Tooltips;
using Celeste.Mod.Vidcutter.Services.FFmpeg;
using Celeste.Mod.Vidcutter.Services.GameplayClips;
using Celeste.Mod.Vidcutter.Tasks;
using Celeste.Mod.Vidcutter.Tasks.FFmpegInstallation;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.Vidcutter.Hooks;

public class HotkeyHooks : IHook {
    private static HookState State => HookManager.State;
    private static ISettings Settings => HookManager.Settings;

    private static void OnUpdate(On.Monocle.Engine.orig_Update orig, Engine self, GameTime gameTime) {
        if (Settings.CutFromLastSaveState.Pressed) {
            CutClipFromLastSaveState();
        }
        orig(self, gameTime);
    }

    private static void CutClipFromLastSaveState() {
        FFmpegContext ffmpegContext = new(Settings.Crf);
        if (!ffmpegContext.IsFFmpegInstalled) {
            FFmpegInstallerFactory.Create(ffmpegContext).Execute(
                TooltipWithProgress.Get(),
                onComplete: CutClipFromLastSaveState
            );
            return;
        }

        try {
            if (State.LastState == null)
                throw new VideoProcessingException("VIDCUTTER_TOOLTIP_STATE_NOT_FOUND");
                
            GameplayClipFactory clipFactory = new(Settings.GetClipDelays());
            GameplayClip clip = clipFactory.Create(State.LastState, State.LastEvent);
                
            FFmpegService ffmpegService = new(ffmpegContext);

            CutClipFromLastVideo cutClipFromLastVideo = new(ffmpegService, Settings.VideoFolder, clip);

            cutClipFromLastVideo.Execute(
                progress: TooltipWithProgress.Get(),
                onComplete: () =>
                SimpleTooltip.Show(
                    $"{cutClipFromLastVideo.GetOutputFileName()} {Dialog.Clean("VIDCUTTER_TOOLTIP_PROCESSED_VIDEO")}"
                )
            );
        } catch (VideoProcessingException exception) {
            SimpleTooltip.Show(Dialog.Clean(exception.DialogId));
        }
    }

    public void Load() {
        On.Monocle.Engine.Update += OnUpdate;
    }

    public void Unload() {
        On.Monocle.Engine.Update -= OnUpdate;
    }
}