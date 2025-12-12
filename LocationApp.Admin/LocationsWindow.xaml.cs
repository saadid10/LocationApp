using LocationApp.Core.Services;
using System.Windows;
using LocationApp.Core.Models;
using System.Data.SqlClient;
using LocationApp.Core.Data;
using System;

namespace LocationApp.Admin;

public partial class LocationsWindow : Window
{
    private LocationService _service = new LocationService();

    public LocationsWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        ChargerLocations();
    }

    private void ChargerLocations()
    {
        DgLocations.ItemsSource = _service.ListerLocations();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        ChargerLocations();
    }
    
    private void BtnNewLocation_Click(object sender, RoutedEventArgs e)
    {
         var win = new AddLocationWindow();
         win.ShowDialog();
         ChargerLocations();
    }

    private void BtnEmail_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button btn && btn.CommandParameter is LocationApp.Core.Models.LocationViewModel loc)
        {
             try
             {
                var emailService = new LocationApp.Core.Services.EmailService();
                emailService.EnvoyerEmail(loc.ClientEmail, "Confirmation Location", $"Bonjour {loc.NomClient}, votre location pour {loc.NomVehicule} du {loc.DateLocation} est confirmée.");
                MessageBox.Show("Email envoyé avec succès !");
             }
             catch(Exception ex)
             {
                 MessageBox.Show($"Erreur: {ex.Message}");
             }
        }
    }

    private void BtnPDF_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button btn && btn.CommandParameter is LocationApp.Core.Models.LocationViewModel loc)
        {
             try
             {
                var pdfService = new LocationApp.Core.Services.PdfService();
                pdfService.GenererBonLocation(loc.NomClient, loc.NomVehicule, loc.DateLocation, loc.NombreJours);
                MessageBox.Show($"Bon de location généré pour {loc.NomClient} !");
             }
             catch(Exception ex)
             {
                 MessageBox.Show($"Erreur: {ex.Message}");
             }
        }
    }
}
