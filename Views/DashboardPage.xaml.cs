using GhorSongsar.ViewModels;

namespace GhorSongsar.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage()
    {
        InitializeComponent();
        _viewModel = MauiProgram.Services.GetRequiredService<DashboardViewModel>();
        BindingContext = _viewModel;

        ToolbarItems.Add(new ToolbarItem("Backup", null, async () => await _viewModel.BackupCommand.ExecuteAsync(null)));

        if (Content is ScrollView scroll && scroll.Content is VerticalStackLayout layout)
        {
            var versionLabel = new Label
            {
                Text = $"Version {AppInfo.Current.VersionString} (build {AppInfo.Current.BuildString}) - backup ready",
                FontSize = 12,
                TextColor = Colors.Gray,
                HorizontalTextAlignment = TextAlignment.Center,
                Margin = new Thickness(4, 0, 4, 0)
            };
            var backupButton = new Button
            {
                Text = "Backup data (save to Google Drive)",
                Command = _viewModel.BackupCommand,
                Margin = new Thickness(4, 0, 4, 0)
            };
            // Insert near top so it's impossible to miss.
            layout.Children.Insert(1, backupButton);
            layout.Children.Insert(1, versionLabel);
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = _viewModel.LoadAsync();
    }
}
