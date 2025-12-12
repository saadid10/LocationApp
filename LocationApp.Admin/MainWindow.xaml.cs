using System.Windows;

namespace LocationApp.Admin;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtVehicules_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var win = new VehiculesWindow();
            win.Show();
        }
        catch (Exception ex)
        {
             MessageBox.Show($"Erreur lors de l'ouverture de la fenêtre Véhicules : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnClients_Click(object sender, RoutedEventArgs e)
    {
        try 
        {
            // Debug: MessageBox.Show("Ouverture de la fenêtre clients...");
            var win = new ClientsWindow();
            win.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur ouverture Clients: {ex.Message}\n\n{ex.StackTrace}");
        }
    }

    private void BtnLocations_Click(object sender, RoutedEventArgs e)
    {
         var win = new LocationsWindow();
         win.Show();
    }

    private void BtnQuitter_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
}