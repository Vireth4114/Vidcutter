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
using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.Vidcutter.UI;

public class OuiProcessGoldenConfiguration : Oui, OuiModOptions.ISubmenu {
    private const float OnScreenX = 960f;
    private const float OffScreenX = 2880f;
    private float _alpha;
    private List<LevelInAVideo> _rows;
    
    private FFmpegService _ffmpegService;
    private string _videoFolder;
    private float _videoOffset;
    private VideoFileRepository _videoFileRepository;

    private float _delayBefore;
    private float _delayAfterDeath;
    private int _delayAfterGolden;

    private string _cutoffRoom;
    private GoldenClipMode _goldenClipMode;
    private TimeSpan _secondsBeforeEnd;
    
    private TextMenu _menu;

    public void Configure(FFmpegService ffmpegService, string videoFolder, float videoOffset, List<LevelInAVideo> rows) {
        _ffmpegService = ffmpegService;
        _videoFolder = videoFolder;
        _videoOffset = videoOffset;
        _rows = rows;
        _videoFileRepository = new VideoFileRepository(new VideoDurationProvider(ffmpegService));
    }

    private void ReloadMenu() {
        TextMenu oldMenu = _menu;
        if (oldMenu != null) {
            Scene.Remove(oldMenu);
        }
        _menu = new TextMenu();
        List<string> rooms = GetAllRooms();

        _menu.Add(new TextMenuExt.EnumerableSlider<string>("Only cut runs from", rooms, rooms.LastOrDefault()) {
            OnValueChange = value => _cutoffRoom = value
        });

        TextMenu.Slider secondsSlider = new("Seconds", i => $"{i/10.0}s", -100, 0, -2) {
            OnValueChange = value => _secondsBeforeEnd = TimeSpan.FromSeconds(-value/10.0)
        };
        
        _menu.Add(
            new TextMenuExt.EnumSlider<GoldenClipMode>("Clip runs") {
                OnValueChange = value => {
                    if (value == GoldenClipMode.CutLastSeconds) {
                        _menu.Insert(2, secondsSlider);
                    } else {
                        _menu.Remove(secondsSlider);
                    }
                    _goldenClipMode = value;
                }
            }
        );
        
        _menu.Add(new TextMenu.Slider("Delay before clip start", i => $"{i/5.0}s", -50, 0, (int)(_delayBefore*5.0)) {
            OnValueChange = value => _delayBefore = value/5.0f
        });
        
        _menu.Add(new TextMenu.Slider("Delay after death", i => $"{i/5.0}s", 0, 100, (int)(_delayAfterDeath*5.0)) {
            OnValueChange = value => _delayAfterDeath = value/5.0f
        });
        
        _menu.Add(new TextMenu.Slider("Delay after golden collect", i => $"{i}s", 0, 300, (int)(_delayAfterGolden*5.0)) {
            OnValueChange = value => _delayAfterGolden = value
        });

        _menu.Add(new TextMenu.Button("Process") {
            AlwaysCenter = true,
            OnPressed = () => {
                new ProcessVideos(
                    _ffmpegService,
                    new GoldenClipProcessor(
                        new GoldenClipConfiguration(
                            _cutoffRoom,
                            _goldenClipMode,
                            _secondsBeforeEnd
                        ),
                        new ClipDelays(
                            _delayBefore,
                            _delayAfterDeath,
                            _delayAfterGolden,
                            _videoOffset
                        )
                    ),
                    _videoFolder,
                    _rows
                ).Execute(
                    new OuiVidcutterProgress(Dialog.Clean("VIDCUTTER_PROCESS_GOLDEN_TITLE")),
                    onComplete: () => Overworld.Goto<OuiModOptions>()
                );
            }
        });

        Scene.Add(_menu);
    }

    private List<string> GetAllRooms() {
        Dictionary<string, int> rooms = []; 
        foreach (LevelInAVideo levelInAVideo in _rows) {
            List<LoggedString> logs = LogService.GetAllLogs(
                _videoFileRepository.Get(levelInAVideo.VideoPath),
                levelInAVideo.Level
            );
            bool inGolden = false;
            foreach (LoggedString log in logs) {
                if (inGolden) {
                    if (!rooms.ContainsKey(log.Room)) {
                        rooms[log.Room] = rooms.Count;
                    }
                }
                if (log.Event == "GOLDEN GRAB") {
                    inGolden = true;
                } else if (log.Event == "GOLDEN DEATH") {
                    inGolden = false;
                }
            }
        }
        List<string> orderedRooms = new(new string[rooms.Count]);
        foreach (KeyValuePair<string, int> pair in rooms) {
            Logger.Info("v", pair.Key+" "+pair.Value);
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