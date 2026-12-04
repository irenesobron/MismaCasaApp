using MismaCasaApp.Models;
using MismaCasaApp.Services;

namespace MismaCasaApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService = new();
    private bool _esModoRegistro = false;
    private string _rolSeleccionado = "ESTUDIANTE";

    public LoginPage()
    {
        InitializeComponent();
        ActualizarTarjetasRol();
    }

    private void OnTabLoginTapped(object sender, EventArgs e)
    {
        _esModoRegistro = false;

        TabLoginLabel.TextColor = Color.FromArgb("#7C1DF2");
        TabLoginIndicator.IsVisible = true;
        TabRegistroLabel.TextColor = Color.FromArgb("#6B7280");
        TabRegistroIndicator.IsVisible = false;

        NombreContainer.IsVisible = false;
        FechaNacContainer.IsVisible = false;
        TipoUsuarioLabel.IsVisible = false;
        RegisterSubmitButton.IsVisible = false;

        ForgotPasswordLabel.IsVisible = true;
        LoginSubmitButton.IsVisible = true;
        BiometricButtonBorder.IsVisible = true;
        BiometricSwitchRow.IsVisible = true;
        FooterLoginContainer.IsVisible = true;
    }

    private void OnTabRegistroTapped(object sender, EventArgs e)
    {
        _esModoRegistro = true;

        TabRegistroLabel.TextColor = Color.FromArgb("#7C1DF2");
        TabRegistroIndicator.IsVisible = true;
        TabLoginLabel.TextColor = Color.FromArgb("#6B7280");
        TabLoginIndicator.IsVisible = false;

        NombreContainer.IsVisible = true;
        FechaNacContainer.IsVisible = true;
        TipoUsuarioLabel.IsVisible = true;
        RegisterSubmitButton.IsVisible = true;

        ForgotPasswordLabel.IsVisible = false;
        LoginSubmitButton.IsVisible = false;
        BiometricButtonBorder.IsVisible = false;
        BiometricSwitchRow.IsVisible = false;
        FooterLoginContainer.IsVisible = false;
    }

    private void OnSelectEstudianteTapped(object sender, EventArgs e)
    {
        _rolSeleccionado = "ESTUDIANTE";
        ActualizarTarjetasRol();
    }

    private void OnSelectCaseroTapped(object sender, EventArgs e)
    {
        _rolSeleccionado = "CASERO";
        ActualizarTarjetasRol();
    }

    private void ActualizarTarjetasRol()
    {
        bool esEstudiante = _rolSeleccionado == "ESTUDIANTE";
        CardEstudiante.Stroke = esEstudiante ? Color.FromArgb("#7C1DF2") : Colors.Transparent;
        CardCasero.Stroke = !esEstudiante ? Color.FromArgb("#7C1DF2") : Colors.Transparent;
    }

    private void OnTogglePasswordTapped(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        EyeSlashLine.IsVisible = PasswordEntry.IsPassword;
    }

    private async void OnMainActionClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;

        try
        {
            LoginSubmitButton.IsEnabled = false;
            RegisterSubmitButton.IsEnabled = false;

            if (_esModoRegistro)
            {
                string nombre = NombreEntry.Text?.Trim() ?? string.Empty;
                string fechaNac = (FechaNacPicker.Date ?? DateTime.Today).ToString("yyyy-MM-dd");

                await _apiService.RegistrarAsync(new RegistroRequest(nombre, email, password, fechaNac, _rolSeleccionado));
                await DisplayAlert("¡Cuenta creada!", "Tu cuenta se ha registrado correctamente. Ahora inicia sesión.", "OK");
                OnTabLoginTapped(sender, e);
            }
            else
            {
                var usuario = await _apiService.LoginAsync(email, password);

                // Comprobar que el perfil seleccionado (Soy estudiante / Soy casero/a) coincide con la cuenta
                if (!string.Equals(usuario.Rol, _rolSeleccionado, StringComparison.OrdinalIgnoreCase))
                {
                    string perfilCorrecto = usuario.Rol.Equals("ESTUDIANTE", StringComparison.OrdinalIgnoreCase)
                        ? "Soy estudiante"
                        : "Soy casero/a";

                    await DisplayAlert(
                        "Tipo de usuario incorrecto",
                        $"Esta cuenta está registrada con otro perfil. Selecciona \"{perfilCorrecto}\" para entrar.",
                        "Entendido");
                    return;
                }

                await Navigation.PushAsync(new HomePage(usuario));
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Aviso", ex.Message, "OK");
        }
        finally
        {
            LoginSubmitButton.IsEnabled = true;
            RegisterSubmitButton.IsEnabled = true;
        }
    }

    private async void OnForgotPasswordTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Recuperar contraseña", "Te enviaremos un enlace de recuperación a tu correo.", "OK");
    }

    private async void OnBiometricLoginTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Acceso biométrico", "Coloca tu huella o mira a la cámara para entrar.", "OK");
    }
}