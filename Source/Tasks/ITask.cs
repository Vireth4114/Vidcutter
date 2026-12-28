using System;
using Celeste.Mod.Vidcutter.Progress;

namespace Celeste.Mod.Vidcutter.Tasks;

public interface ITask {
    public void Execute(IProgress progress, Action onComplete = null);
}