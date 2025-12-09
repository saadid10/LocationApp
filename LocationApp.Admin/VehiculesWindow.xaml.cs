using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using LocationApp.Core.Models;
using LocationApp.Core.Services;

namespace LocationApp.Admin;

public partial class VehiculesWindow : Window
{
    private VehiculeService _service = new VehiculeService();

    public VehiculesWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        ChargerVehicules();
    }

    private void ChargerVehicules()
    {
        DgVehicules.ItemsSource = _service.ListerVehicules();
    }

    private string? _selectedPhotoPath;

    private void BtnBrowse_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dlg = new OpenFileDialog();
        dlg.Filter = "Images (*.jpg;*.png)|*.jpg;*.png";
        if (dlg.ShowDialog() == true)
        {
            _selectedPhotoPath = dlg.FileName;
            TxtPhotoPath.Text = System.IO.Path.GetFileName(_selectedPhotoPath);
        }
    }

    private void BtnAjouter_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtMarque.Text) || string.IsNullOrWhiteSpace(TxtModele.Text))
        {
            MessageBox.Show("Veuillez remplir marque et modèle.");
            return;
        }

        if (!decimal.TryParse(TxtTarif.Text, out decimal tarif)) tarif = 0;

        string? finalFileName = null;
        if (_selectedPhotoPath != null)
        {
            string webRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "LocationApp.Web", "wwwroot", "images");
            if (!Directory.Exists(webRoot)) Directory.CreateDirectory(webRoot);
            
            finalFileName = Path.GetFileName(_selectedPhotoPath);
            string destPath = Path.Combine(webRoot, finalFileName);
            File.Copy(_selectedPhotoPath, destPath, true);
        }

        var v = new Vehicule
        {
            Marque = TxtMarque.Text,
            Modele = TxtModele.Text,
            Disponible = ChkDisponible.IsChecked == true,
            Photo = finalFileName,
            TarifJournalier = tarif
        };

        _service.AjouterVehicule(v);
        ChargerVehicules();
        BtnEffacer_Click(sender, e);
        MessageBox.Show("Véhicule ajouté !");
    }

    private void BtnModifier_Click(object sender, RoutedEventArgs e)
    {
        if (DgVehicules.SelectedItem is Vehicule v)
        {
            if (!decimal.TryParse(TxtTarif.Text, out decimal tarif)) tarif = 0;

            v.Marque = TxtMarque.Text;
            v.Modele = TxtModele.Text;
            v.Disponible = ChkDisponible.IsChecked == true;
            v.TarifJournalier = tarif;

            if (_selectedPhotoPath != null)
            {
                string webRoot = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "LocationApp.Web", "wwwroot", "images");
                 if (!Directory.Exists(webRoot)) Directory.CreateDirectory(webRoot);
                string finalFileName = Path.GetFileName(_selectedPhotoPath);
                string destPath = Path.Combine(webRoot, finalFileName);
                File.Copy(_selectedPhotoPath, destPath, true);
                v.Photo = finalFileName;
            }

            _service.ModifierVehicule(v);
            ChargerVehicules();
            BtnEffacer_Click(sender, e);
            MessageBox.Show("Véhicule Modifié !");
        }
    }

    private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
    {
        if (DgVehicules.SelectedItem is Vehicule v)
        {
             if (MessageBox.Show("Voulez-vous vraiment supprimer ce véhicule ?", "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
             {
                 try
                 {
                     _service.SupprimerVehicule(v.Id);
                     ChargerVehicules();
                     BtnEffacer_Click(sender, e);
                     MessageBox.Show("Véhicule Supprimé !");
                 }
                 catch
                 {
                     MessageBox.Show("Impossible de supprimer ce véhicule car il est lié à des locations.");
                 }
             }
        }
    }

    private void DgVehicules_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DgVehicules.SelectedItem is Vehicule v)
        {
            TxtMarque.Text = v.Marque;
            TxtModele.Text = v.Modele;
            ChkDisponible.IsChecked = v.Disponible;
            TxtPhotoPath.Text = v.Photo ?? "Aucune";
            TxtTarif.Text = v.TarifJournalier.ToString();
            
            BtnAjouter.IsEnabled = false;
            BtnModifier.IsEnabled = true;
            BtnSupprimer.IsEnabled = true;
            _selectedPhotoPath = null; // Reset selection unless explicitly browsed again
        }
    }

    private void BtnEffacer_Click(object sender, RoutedEventArgs e)
    {
        TxtMarque.Clear();
        TxtModele.Clear();
        ChkDisponible.IsChecked = true;
        _selectedPhotoPath = null;
        TxtPhotoPath.Text = "Aucune";
        TxtTarif.Clear();
        DgVehicules.SelectedItem = null;
        
        BtnAjouter.IsEnabled = true;
        BtnModifier.IsEnabled = false;
        BtnSupprimer.IsEnabled = false;
    }
}
