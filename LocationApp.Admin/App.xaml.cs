using System.Configuration;
using System.Data;
using System.Windows;

namespace LocationApp.Admin;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
    public partial class App : Application
    {
        public App()
        {
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            try {
                new LocationApp.Core.Data.Database().Initialize();
            } catch (Exception ex) {
                MessageBox.Show($"Erreur connexion BDD: {ex.Message}");
            }
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Une erreur inattendue est survenue : {e.Exception.Message}\n\nStack Trace: {e.Exception.StackTrace}", "Erreur Critique", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }

