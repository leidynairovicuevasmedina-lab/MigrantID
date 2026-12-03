
using System;
using System.Linq;
using Microsoft.Maui.Controls;
using MigrantID.Services;

namespace MigrantID.Views;

public partial class PrincipalPage : ContentPage
{
    private readonly MigrantIDService _servicio =
        MigrantIDService.Instancia;

    public PrincipalPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _servicio.InicializarAsync();

        ActualizarDashboard();
    }

    private void ActualizarDashboard()
    {
        ContadorDocumentos.Text =
            _servicio.Documentos.Count.ToString();

        ContadorUsuarios.Text =
            _servicio.Usuarios.Count.ToString();

        ContadorVerificaciones.Text =
            _servicio.Verificaciones.Count.ToString();

        ContadorSolicitudes.Text =
            _servicio.Solicitudes.Count.ToString();

        int vencidos = _servicio.Documentos.Count(
            x => x.DiasParaVencer < 0);

        int proximos = _servicio.Documentos.Count(
            x => x.DiasParaVencer >= 0 &&
                 x.DiasParaVencer <= 30);

        int vigentes = _servicio.Documentos.Count(
            x => x.DiasParaVencer > 30);

        ContadorVencidos.Text = vencidos.ToString();

        ContadorProximos.Text = proximos.ToString();

        ContadorVigentes.Text = vigentes.ToString();
    }

    private async void OnDocumentosClicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//documentos");
    }

    private async void OnUsuariosClicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//usuarios");
    }

    private async void OnVerificacionesClicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//verificaciones");
    }

    private async void OnSolicitudesClicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//solicitudes");
    }
}
