using LocationApp.Core.Services;
using LocationApp.Core.Models;
using System.Windows;

namespace LocationApp.Admin;

public partial class ClientsWindow : Window
{
    private ClientService _service = new ClientService();

    public ClientsWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        ChargerClients();
    }

    private void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        ChargerClients();
    }

    private void BtnAjouter_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNom.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text))
        {
            MessageBox.Show("Veuillez remplir le nom et l'email.");
            return;
        }

        var c = new Client { Nom = TxtNom.Text, Email = TxtEmail.Text };
        _service.AjouterClient(c);
        TxtNom.Clear();
        TxtEmail.Clear();
        ChargerClients();
        MessageBox.Show("Client ajouté !");
    }

    private void ChargerClients()
    {
        DgClients.ItemsSource = _service.ListerClients();
    }
}
