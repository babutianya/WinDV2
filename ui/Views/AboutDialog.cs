using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;

namespace WinDV.Views;

internal static class AboutDialog
{
    public const string ProjectUrl = "https://github.com/mak0t0san/WinDV2";
    private const string OriginalUrl = "http://windv.mourek.cz/";

    public static ContentDialog Create()
    {
        var text = new RichTextBlock { TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true };

        var intro = new Paragraph();
        intro.Inlines.Add(new Run { Text = "通过 FireWire 从摄像机采集 DV 视频，也可以将视频录制回磁带。" });
        text.Blocks.Add(intro);

        var version = new Paragraph { Margin = new Thickness(0, 12, 0, 0) };
        version.Inlines.Add(new Run
        {
            Text = $"WinDV {typeof(AboutDialog).Assembly.GetName().Version?.ToString(3)} " +
                   $"({(Environment.Is64BitProcess ? "64 位" : "32 位")})，Makoto 制作，2026 年",
        });
        version.Inlines.Add(new LineBreak());
        version.Inlines.Add(Link(ProjectUrl, "github.com/mak0t0san/WinDV2"));
        text.Blocks.Add(version);

        var thanks = new Paragraph { Margin = new Thickness(0, 12, 0, 0) };
        thanks.Inlines.Add(new Run
        {
            Text = "感谢 Petr Mourek 编写了最初的 WinDV（2002–2003 年）并慷慨公开源代码。 " +
                   "他的采集引擎至今仍是此版本的核心。 ",
        });
        thanks.Inlines.Add(Link(OriginalUrl, "windv.mourek.cz"));
        text.Blocks.Add(thanks);

        var tips = new Paragraph { Margin = new Thickness(0, 12, 0, 0) };
        tips.Inlines.Add(new Run
        {
            Text = "提示：请将摄像机切换到 VCR（磁带）模式。同一时间只能有一个程序使用摄像机。",
        });
        text.Blocks.Add(tips);

        return new ContentDialog
        {
            Title = "关于 WinDV",
            Content = text,
            CloseButtonText = "关闭",
            DefaultButton = ContentDialogButton.Close,
        };
    }

    private static Hyperlink Link(string url, string label)
    {
        var link = new Hyperlink { NavigateUri = new Uri(url) };
        link.Inlines.Add(new Run { Text = label });
        return link;
    }
}
