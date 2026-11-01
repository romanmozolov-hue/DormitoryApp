namespace DormitoryApp;


public static class ExitGuard
{
    private static bool _confirmed;

    public static bool IsConfirmed => _confirmed;

    public static async Task<bool> ConfirmAndQuitAsync()
    {
        Page? page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page == null) return false;

        bool yes = await page.DisplayAlert(
            "Підтвердження виходу",
            "Чи дійсно ви хочете завершити роботу з програмою?",
            "Так", "Ні");

        if (yes)
        {
            _confirmed = true;
            Application.Current?.Quit();
        }
        return yes;
    }
}
