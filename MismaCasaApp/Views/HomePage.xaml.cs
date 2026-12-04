using MismaCasaApp.Models;

namespace MismaCasaApp.Views;

public partial class HomePage : ContentPage
{
    public HomePage(UsuarioResponse usuario)
    {
        InitializeComponent();

        NombreUsuarioLabel.Text = usuario.Nombre;
        string tipoTexto = usuario.Rol.Equals("ESTUDIANTE", StringComparison.OrdinalIgnoreCase)
            ? "Tipo de usuario: Estudiante"
            : "Tipo de usuario: Casero/a";

        RolUsuarioLabel.Text = tipoTexto;
    }

    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}