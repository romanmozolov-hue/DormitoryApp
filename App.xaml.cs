namespace DormitoryApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new Window(new MainPage()) { Title = "Гуртожиток — обробка XML", Width = 1100, Height = 900 };
}
