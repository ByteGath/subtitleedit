using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using Nikse.SubtitleEdit;
using Nikse.SubtitleEdit.Features.Main;
using Nikse.SubtitleEdit.Logic.Config;

namespace UITests.Features.Main;

public class BookmarkHeaderTests
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void BookmarkUsesTheSpaceBeforeTheReadingSpeed(bool showOriginal)
    {
        using var settings = new FreshSettings();
        Se.Settings.Appearance.ShowHints = true;
        var services = new ServiceCollection();
        services.AddSubtitleEditServices();
        using var provider = services.BuildServiceProvider();
        Locator.Services = provider;

        using var windows = new TestWindows();
        var window = windows.Track(new Window { Width = 1430, Height = 760 });
        MainView.NextHostWindow = window;
        var view = new MainView();
        window.Content = view;
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var vm = (MainViewModel)view.DataContext!;
        window.SuppressSaveChangesPromptOnClose(vm);

        const string note = "Check the timing before the next camera cut";
        var line = new SubtitleLineViewModel
        {
            Text = "I will meet you at the station.",
            OriginalText = "See you at the station.",
            Bookmark = note,
            StartTime = TimeSpan.FromSeconds(1),
            EndTime = TimeSpan.FromSeconds(3),
        };
        vm.Subtitles.Add(line);
        vm.SubtitleGrid.SelectedItem = line;
        vm.ShowColumnOriginalText = showOriginal;
        Dispatcher.UIThread.RunJobs();
        Assert.NotEmpty(vm.EditTextCharactersPerSecond);

        var grid = Assert.Single(window.GetLogicalDescendants().OfType<Grid>(), g => g.Name == "SubtitleTextEditGrid");
        var labels = grid.GetVisualDescendants().OfType<TextBlock>().ToList();
        var preview = Assert.Single(labels, t => t.Text?.StartsWith("Check the") == true);
        var speed = Assert.Single(labels, t => t.Text == vm.EditTextCharactersPerSecond);
        var right = preview.TranslatePoint(new Point(preview.Bounds.Width, 0), grid)!.Value.X;
        Assert.True(right <= speed.TranslatePoint(default, grid)!.Value.X);
        Assert.Equal(note, preview.Text);
        Assert.Equal(showOriginal, Assert.Single(preview.TextLayout.TextLines).HasCollapsed);
        Assert.False(Assert.Single(speed.TextLayout.TextLines).HasCollapsed);
        Assert.Equal(note, ToolTip.GetTip(preview));
    }
}
