using System;

namespace Celeste.Mod.Vidcutter.Utils;

public class MenuUtils {
    public static TextMenu.Slider GetSecondsSlider(string dialog, float min, float max, float defaultValue, Action<float> setter) {
        return new TextMenu.Slider(Dialog.Clean(dialog), i => $"{ToDisplayedValue(i)}s", ToInternalValue(min), ToInternalValue(max), ToInternalValue(defaultValue)) {
            OnValueChange = value => setter(ToDisplayedValue(value))
        };
    }

    private static float ToDisplayedValue(int internalValue) {
        int n = Math.Abs(internalValue);
        return Math.Sign(internalValue) * n switch {
            < 20 => n / 10f,
            < 36 => (n - 20) / 2f + 2,
            < 56 => (n - 36) + 10,
            < 70 => (n - 56) * 5 + 30,
            _    => (n - 70) * 10 + 100
        };
    }

    private static int ToInternalValue(float displayedValue) {
        float n = Math.Abs(displayedValue);
        return Math.Sign(displayedValue) * n switch {
            < 2   => (int) (n * 10),
            < 10  => (int) ((n - 2) * 2 + 20),
            < 30  => (int) ((n - 10) + 36),
            < 100 => (int) ((n - 30) / 5 + 56),
            _     => (int) ((n - 100) / 10 + 70)
        };
    }
}