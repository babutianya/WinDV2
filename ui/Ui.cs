using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace WinDV;

/// <summary>Small helpers for x:Bind function bindings in XAML.</summary>
public static class Ui
{
    public static Visibility Show(bool value) => value ? Visibility.Visible : Visibility.Collapsed;

    public static Visibility ShowText(string value) =>
        string.IsNullOrEmpty(value) ? Visibility.Collapsed : Visibility.Visible;

    /// <summary>A transport button lights up (accent fill) while its mode is active.</summary>
    public static Style TransportStyle(bool active) =>
        (Style)Application.Current.Resources[active ? "TransportActiveButtonStyle" : "TransportButtonStyle"];

    public static Style RecStyle(bool capturing) =>
        (Style)Application.Current.Resources[capturing ? "RecActiveButtonStyle" : "RecButtonStyle"];

    public static Brush RecDot(bool capturing) => capturing
        ? new SolidColorBrush(Microsoft.UI.Colors.White)
        : (Brush)Application.Current.Resources["RecBrush"];

    public static string RecLabel(bool capturing) => capturing ? "停止采集" : "REC";

    public static Brush DiskBrush(bool low) => (Brush)Application.Current.Resources[
        low ? "SystemFillColorCautionBrush" : "TextFillColorSecondaryBrush"];

    public static Brush SignalBrush(bool hasSignal) => (Brush)Application.Current.Resources[
        hasSignal ? "SystemFillColorSuccessBrush" : "SystemFillColorCautionBrush"];

    public static string VolumeGlyph(bool muted) => muted ? "" : "";

    public static string MuteButtonName(bool muted) => muted ? "取消静音" : "静音";

    public static string UpdateNowLabel(bool isUpdating) => isUpdating ? "正在下载…" : "立即更新";

    public static string UpdateBarMessage(bool isInstalledCopy, bool isUpdating, string installError)
    {
        if (installError.Length > 0)
        {
            return installError;
        }

        if (isUpdating)
        {
            return "正在下载更新…";
        }

        return isInstalledCopy
            ? "WinDV 可以为您下载并安装更新，您也可以自行前往发布页面获取。"
            : "请前往发布页面获取更新。您的设置会保留。";
    }
}
