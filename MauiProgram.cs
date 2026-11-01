using Microsoft.Maui.LifecycleEvents;

namespace DormitoryApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

#if WINDOWS
        
        builder.ConfigureLifecycleEvents(events =>
        {
            events.AddWindows(windows => windows.OnWindowCreated(window =>
            {
                IntPtr handle = WinRT.Interop.WindowNative.GetWindowHandle(window);
                var id = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(handle);
                var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(id);

                appWindow.Closing += async (sender, args) =>
                {
                    if (ExitGuard.IsConfirmed) return;
                    args.Cancel = true;                
                    await ExitGuard.ConfirmAndQuitAsync();
                };
            }));
        });
#endif

        return builder.Build();
    }
}
