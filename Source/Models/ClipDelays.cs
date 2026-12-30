namespace Celeste.Mod.Vidcutter.Models;

public record ClipDelays(
    float Start,
    float End,
    float Complete
) {
    public ClipDelays(
        float start,
        float end,
        float complete,
        float videoOffset
    ) : this(
        start + videoOffset,
        end + videoOffset,
        complete + videoOffset
    ) {}
};