using MismaCasaApp.Models;
using MismaCasaApp.Services;

namespace MismaCasaApp.Views;

public partial class RegistroPage : ContentPage
{
    private readonly ApiService _apiService = new();

    public RegistroPage()
    {
        InitializeComponent();
        RolPicker.SelectedIndex = 0;
    }

    private async void OnRegistrarClicked(object sender, EventArgs e)
    {
        string nombre = NombreEntry.Text?.Trim() ?? string.Empty;
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;
        string fechaNac = (FechaNacPicker.Date ?? DateTime.Today).ToString("yyyy-MM-dd");
        string rol = RolPicker.SelectedItem?.ToString() ?? "ESTUDIANTE";

        try
        {
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            RegistrarButton.IsEnabled = false;

            await _apiService.RegistrarAsync(new RegistroRequest(nombre, email, password, fechaNac, rol));
            await DisplayAlert("¡Cuenta creada!", "Ya puedes iniciar sesión con tu correo.", "Genial");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error al registrar", ex.Message, "OK");
        }
        finally
        {
            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;
            RegistrarButton.IsEnabled = true;
        }
    }
}