using System;

namespace Celeste.Mod.Vidcutter.Utils;

public class MenuUtils {
    public static TextMenu.Slider GetSecondsSlider(string dialog, float increment, float min, float max, float defaultValue, Action<float> setter) {
        return new TextMenu.Slider(Dialog.Clean(dialog), i => $"{i*increment:0.0}s", (int)(min/increment), (int)(max/increment), (int)(defaultValue/increment)) {
            OnValueChange = value => setter(value*increment)
        };
    }
}