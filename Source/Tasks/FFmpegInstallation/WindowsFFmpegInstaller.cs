using System.IO.Compression;
using Celeste.Mod.Vidcutter.Services.FFmpeg;

namespace Celeste.Mod.Vidcutter.Tasks.FFmpegInstallation;

public class WindowsFFmpegInstaller(FFmpegContext ffmpegContext) : FFmpegInstallerBase(ffmpegContext) {
    protected override string DownloadUrl => "https://github.com/BtbN/FFmpeg-Builds/releases/latest/download/ffmpeg-master-latest-win64-gpl.zip";

    protected override void ExtractArchive(string downloadPath, string extractedPath) {
        ZipFile.ExtractToDirectory(downloadPath, extractedPath);
    }
}