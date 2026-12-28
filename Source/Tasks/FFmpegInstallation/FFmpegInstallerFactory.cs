using System;
using Celeste.Mod.Vidcutter.Services.FFmpeg;

namespace Celeste.Mod.Vidcutter.Tasks.FFmpegInstallation;

public static class FFmpegInstallerFactory {
    public static FFmpegInstallerBase Create(FFmpegContext ffmpegContext) {
        if (OperatingSystem.IsWindows()) return new WindowsFFmpegInstaller(ffmpegContext);
        if (OperatingSystem.IsLinux()) return new LinuxFFmpegInstaller(ffmpegContext);
        if (OperatingSystem.IsMacOS()) return new MacosFFmpegInstaller(ffmpegContext);
        
        throw new PlatformNotSupportedException("FFmpeg installation is not supported on this platform.");
    }
}