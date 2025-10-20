using System.Windows;
using XmlComparator.Presenters;

namespace XmlComparator
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Create the main window and the presenter
            MainWindow view = new MainWindow();
            ComparePresenter presenter = new ComparePresenter(view);

            // Show the main window
            view.Show();
        }
    }
}
