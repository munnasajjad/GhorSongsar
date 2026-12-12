using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GhorSongsar;
using GhorSongsar.Services;
using System.Text.Json;

namespace GhorSongsar.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _auth;
    private readonly BackupService _backup;

    public LoginViewModel(AuthService auth, BackupService backup)
    {
        _auth = auth;
        _backup = backup;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ModeHeader))]
    [NotifyPropertyChangedFor(nameof(ButtonText))]
    private bool isSetupMode;

    public string ModeHeader => IsSetupMode ? "Create your household account" : "Welcome back";

    public string ButtonText => IsSetupMode ? "Create Account" : "Log In";

    [ObservableProperty]
    private string mobile = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private string message = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public async Task InitializeAsync()
    {
        try
        {
            IsSetupMode = !await _auth.HasAccountAsync();
            if (!IsSetupMode)
                Mobile = await _auth.GetMobileAsync() ?? Mobile;
            Password = string.Empty;
            ConfirmPassword = string.Empty;
            Message = string.Empty;
        }
        catch (Exception ex)
        {
            Message = "Could not open the app database.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    [RelayCommand]
    private async Task PrimaryActionAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Message = string.Empty;
        try
        {
            var mobile = Mobile.Trim();
            if (mobile.Length < 10 || !mobile.All(char.IsDigit))
            {
                Message = "Please enter a valid mobile number.";
                return;
            }

            if (IsSetupMode)
            {
                if (Password.Length < 4)
                {
                    Message = "Password must be at least 4 characters.";
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    Message = "Passwords do not match.";
                    return;
                }

                await _auth.RegisterAsync(mobile, Password);
            }
            else
            {
                var ok = await _auth.LoginAsync(mobile, Password);
                if (!ok)
                {
                    Message = "Wrong mobile number or password.";
                    return;
                }
            }

            ShowApp();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RestoreBackupAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Message = string.Empty;
        try
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page is not null)
            {
                var confirm = await page.DisplayAlertAsync(
                    "Restore backup",
                    "This will replace the account and data on this phone with the selected backup file. Continue?",
                    "Choose file",
                    "Cancel");
                if (!confirm)
                    return;
            }

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select GhorSongsar backup (.json)"
            });

            if (result is null)
                return;

            var data = await _backup.ReadAsync(result.FullPath);
            if (data?.Account is null)
            {
                Message = "That file is not a valid GhorSongsar backup.";
                return;
            }

            await _backup.RestoreAsync(data);

            // Log in automatically after restore so the user can access their data.
            var restoredMobile = data.Account.Mobile;
            Message = $"Backup restored for {restoredMobile}. Please log in with your password.";
            IsSetupMode = false;
            Mobile = restoredMobile;
            Password = string.Empty;
            ConfirmPassword = string.Empty;
        }
        catch (JsonException)
        {
            Message = "Could not read the backup file.";
        }
        catch (Exception ex)
        {
            Message = "Restore failed. Please try again.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static void ShowApp()
    {
        var window = Application.Current?.Windows.FirstOrDefault();
        if (window is null)
        {
            // App pending; startup will route automatically on next run.
            return;
        }

        window.Page = new AppShell();
    }
}
