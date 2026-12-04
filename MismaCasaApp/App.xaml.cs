using MismaCasaApp.Views;

namespace MismaCasaApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navPage = new NavigationPage(new LoginPage())
        {
            BarBackgroundColor = Color.FromArgb("#2563EB"),
            BarTextColor = Colors.White
        };
        return new Window(navPage);
    }
}