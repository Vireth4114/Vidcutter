using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Celeste.Mod.UI;
using Celeste.Mod.Vidcutter.Models;
using Celeste.Mod.Vidcutter.Progress;
using Celeste.Mod.Vidcutter.Services;
using Celeste.Mod.Vidcutter.Services.FFmpeg;
using Celeste.Mod.Vidcutter.Services.GameplayClips;
using Celeste.Mod.Vidcutter.Services.Logs;
using Celeste.Mod.Vidcutter.Tasks;
using Celeste.Mod.Vidcutter.Utils;
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.Vidcutter.UI;

public class OuiProcessGoldenConfiguration : Oui, OuiModOptions.ISubmenu {
    private const float OnScreenX = 960f;
    private const float OffScreenX = 2880f;
    private float _alpha;
    private TextMenu _menu;
    
    private FFmpegService _ffmpegService;
    private string _videoFolder;
    private float _videoOffset;
    private List<LevelInAVideo> _rows;

    private readonly GoldenClipConfiguration _configuration = new();
    
    private float _delayBefore;
    private float _delayAfterDeath;
    private float _delayAfterGolden;

    public void Configure(FFmpegService ffmpegService, string videoFolder, float videoOffset, List<LevelInAVideo> rows) {
        _ffmpegService = ffmpegService;
        _videoFolder = videoFolder;
        _videoOffset = videoOffset;
        _rows = rows;
    }

    private void ReloadMenu() {
        if (_menu != null) {
            Scene.Remove(_menu);
        }
        _menu = new TextMenu();
        List<string> rooms = GetAllRooms();
        
        _menu.Add(new TextMenuExt.EnumerableSlider<string>(Dialog.Clean("VIDCUTTER_GOLDEN_CUTOFF"), rooms, rooms.LastOrDefault()) {
            OnValueChange = value => _configuration.CutoffRoom = value
        });
        
        TextMenu.Slider enumSlider = new(
            Dialog.Clean("VIDCUTTER_GOLDEN_CLIPMODE"), 
            i => Dialog.Clean("VIDCUTTER_GOLDEN_CLIPMODE_" + Enum.GetName((GoldenClipMode) i)),
            0,
            Enum.GetValues<GoldenClipMode>().Length - 1,
            (int) _configuration.ClipMode
        ) {
            OnValueChange = value => _configuration.ClipMode = (GoldenClipMode) value
        };

        TextMenu.Slider secondsSlider = MenuUtils.GetSecondsSlider("VIDCUTTER_GOLDEN_SECONDS", 0.1f, 0, 100, _configuration.SecondsBeforeEnd, i => _configuration.SecondsBeforeEnd = i);
        secondsSlider.Visible = _configuration.ClipMode == GoldenClipMode.CutLastSeconds;
        enumSlider.OnValueChange += value => secondsSlider.Visible = (GoldenClipMode) value == GoldenClipMode.CutLastSeconds;
        
        _menu.Add(enumSlider);
        _menu.Add(secondsSlider);
        
        
        TextMenu.Slider collectEnumSlider = new(
            Dialog.Clean("VIDCUTTER_GOLDEN_COLLECT_CLIPMODE"), 
            i => Dialog.Clean("VIDCUTTER_GOLDEN_CLIPMODE_" + Enum.GetName((GoldenClipMode) i)),
            0,
            Enum.GetValues<GoldenClipMode>().Length - 1,
            (int) _configuration.CollectClipMode
        ) {
            OnValueChange = value => _configuration.CollectClipMode = (GoldenClipMode) value
        };

        TextMenu.Slider collectSecondsSlider = MenuUtils.GetSecondsSlider("VIDCUTTER_GOLDEN_SECONDS", 0.5f, 0, 100, _configuration.SecondsBeforeCollect, i => _configuration.SecondsBeforeCollect = i);
        collectSecondsSlider.Visible = _configuration.CollectClipMode == GoldenClipMode.CutLastSeconds;
        collectEnumSlider.OnValueChange += value => collectSecondsSlider.Visible = (GoldenClipMode) value == GoldenClipMode.CutLastSeconds;
        
        _menu.Add(collectEnumSlider);
        _menu.Add(collectSecondsSlider);
        
        
        _menu.Add(MenuUtils.GetSecondsSlider("VIDCUTTER_GOLDEN_DELAYBEFORE", 0.2f, -10, 0, _delayBefore, i => _delayBefore = i));
        _menu.Add(MenuUtils.GetSecondsSlider("VIDCUTTER_GOLDEN_DELAYAFTERDEATH", 0.2f, 0, 20, _delayAfterDeath, i => _delayAfterDeath = i));
        _menu.Add(MenuUtils.GetSecondsSlider("VIDCUTTER_GOLDEN_DELAYAFTERGOLDEN", 1, 0, 300, _delayAfterGolden, i => _delayAfterGolden = i));

        
        _menu.Add(new TextMenu.Button(Dialog.Clean("VIDCUTTER_GOLDEN_PROCESS")) {
            AlwaysCenter = true,
            OnPressed = () => {
                GetProcessVideos().Execute(
                    new OuiVidcutterProgress(Dialog.Clean("VIDCUTTER_GOLDEN_PROCESS_TITLE")),
                    onComplete: () => Overworld.Goto<OuiModOptions>()
                );
            }
        });

        Scene.Add(_menu);
    }

    private ProcessVideos GetProcessVideos() {
        return new ProcessVideos(
            _ffmpegService,
            new GoldenClipProcessor(
                _configuration,
                new ClipDelays(_delayBefore, _delayAfterDeath, _delayAfterGolden, _videoOffset)
            ),
            _videoFolder,
            _rows
        );
    }

    private List<string> GetAllRooms() {
        VideoFileRepository videoFileRepository = new(new VideoDurationProvider(_ffmpegService));
        Dictionary<string, int> rooms = []; 
        foreach (LevelInAVideo levelInAVideo in _rows) {
            List<LoggedString> logs = LogService.GetAllLogs(
                videoFileRepository.Get(levelInAVideo.VideoPath),
                levelInAVideo.Level
            );
            bool inGolden = false;
            foreach (LoggedString log in logs) {
                if (log.Event == "GOLDEN GRAB") {
                    inGolden = true;
                }
                if (inGolden) {
                    if (!rooms.ContainsKey(log.Room)) {
                        rooms[log.Room] = rooms.Count;
                    }
                }
                if (log.Event is "GOLDEN DEATH" or "GOLDEN") {
                    inGolden = false;
                }
            }
        }
        List<string> orderedRooms = new(new string[rooms.Count]);
        foreach (KeyValuePair<string, int> pair in rooms) {
            orderedRooms[pair.Value] = pair.Key;
        }
        return orderedRooms;
    }

    public override IEnumerator Enter(Oui from) {
        Visible = true;

        ReloadMenu();

        _menu.Visible = true;
        _menu.Focused = false;

        for (float p = 0f; p < 1f; p += Engine.DeltaTime * 4f) {
            _menu.X = OffScreenX + -1920f * Ease.CubeOut(p);
            _alpha = Ease.CubeOut(p);
            yield return null;
        }

        _menu.Focused = true;
    }

    public override IEnumerator Leave(Oui next) {
        if (_menu != null) {
            Audio.Play(SFX.ui_main_whoosh_large_out);
            _menu.Focused = false;
        }

        for (float p = 0f; p < 1f; p += Engine.DeltaTime * 4f) {
            _menu?.X = OnScreenX + 1920f * Ease.CubeIn(p);
            _alpha = 1f - Ease.CubeIn(p);
            yield return null;
        }

        if (_menu != null) {
            _menu.Visible = Visible = false;
            _menu.RemoveSelf();
            _menu = null;
        }
    }

    public override void Update() {
        if (_menu is { Focused: true } && Selected && Input.MenuCancel.Pressed) {
            Audio.Play(SFX.ui_main_button_back);
            Overworld.Goto<OuiModOptions>();
        }

        base.Update();
    }

    public override void Render() {
        if (_alpha > 0f)
            Draw.Rect(-10f, -10f, 1940f, 1100f, Color.Black * _alpha * 0.4f);

        base.Render();
    }
}