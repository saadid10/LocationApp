using LocationApp.Core.Models;
using LocationApp.Core.Services;
using System;
using System.Linq;
using System.Windows;

namespace LocationApp.Admin;

public partial class AddLocationWindow : Window
{
    private ClientService _clientService = new ClientService();
    private VehiculeService _vehiculeService = new VehiculeService();
    private LocationService _locationService = new LocationService();
    private PdfService _pdfService = new PdfService();
    private EmailService _emailService = new EmailService();

    public AddLocationWindow()
    {
        InitializeComponent();
        DpDate.SelectedDate = DateTime.Now;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        CmbClients.ItemsSource = _clientService.ListerClients();
        CmbVehicules.ItemsSource = _vehiculeService.ListerVehicules().Where(v => v.Disponible).ToList();
    }

    private void BtnValider_Click(object sender, RoutedEventArgs e)
    {
        if (CmbClients.SelectedItem == null || CmbVehicules.SelectedItem == null || DpDate.SelectedDate == null)
        {
            MessageBox.Show("Veuillez tout sélectionner.");
            return;
        }

        var client = (Client)CmbClients.SelectedItem;
        var vehicule = (Vehicule)CmbVehicules.SelectedItem;

        if (!int.TryParse(TxtDuree.Text, out int nbJours) || nbJours < 1)
        {
            MessageBox.Show("Durée jour invalide");
            return;
        }

        var loc = new Location
        {
            ClientId = client.Id,
            VehiculeId = vehicule.Id,
            DateLocation = DpDate.SelectedDate.Value,
            NombreJours = nbJours
        };

        try
        {
            // 1. Save Location
            _locationService.AjouterLocation(loc);

            // 2. Generate PDF
            _pdfService.GenererBonLocation(client.Nom, $"{vehicule.Marque} {vehicule.Modele}", loc.DateLocation, loc.NombreJours);
            MessageBox.Show("Location enregistrée et PDF généré (bon_location.pdf).");

            // 3. Send Email (Async fire and forget for UI responsiveness, or simple try catch)
            try
            {
               _emailService.EnvoyerEmail(client.Email, "Confirmation Location", $"Bonjour {client.Nom}, votre location pour {vehicule.Marque} {vehicule.Modele} est confirmée.");
               MessageBox.Show("Email de confirmation envoyé !");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur envoi email: {ex.Message}");
            }

            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur: {ex.Message}");
        }
    }
}
