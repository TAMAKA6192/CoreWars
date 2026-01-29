using System.Windows;

namespace CoreWars;

public class App : Application
{
    [STAThread]
    public static void Main(string[] args)
    {
        var app = new App();
        app.InitializeComponent();
        app.Run();
    }

    public void InitializeComponent()
    {
        StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
    }
}
