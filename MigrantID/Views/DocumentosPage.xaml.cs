
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using MigrantID.Models;
using MigrantID.Services;

namespace MigrantID.Views;

public partial class DocumentosPage : ContentPage
{
    private readonly MigrantIDService _servicio =
        MigrantIDService.Instancia;

    private readonly ObservableCollection<Documento>
        _documentosFiltrados = new();

    private string _busquedaActual = string.Empty;
    private string _tipoSeleccionado = "Todos los tipos";
    private string _estadoSeleccionado = "Todos los estados";

    public DocumentosPage()
    {
        InitializeComponent();

        DocumentosCollection.ItemsSource =
            _documentosFiltrados;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _servicio.InicializarAsync();

        AplicarFiltros();
    }

    private void OnBuscarTextChanged(
        object? sender, TextChangedEventArgs e)
    {
        _busquedaActual =
            e.NewTextValue?.Trim() ?? string.Empty;

        AplicarFiltros();
    }

    private void OnTipoSeleccionado(
        object? sender, EventArgs e)
    {
        if (sender is Picker picker)
        {
            _tipoSeleccionado =
                picker.SelectedItem?.ToString()
                ?? "Todos los tipos";

            AplicarFiltros();
        }
    }

    private void OnEstadoSeleccionado(
        object? sender, EventArgs e)
    {
        if (sender is Picker picker)
        {
            _estadoSeleccionado =
                picker.SelectedItem?.ToString()
                ?? "Todos los estados";

            AplicarFiltros();
        }
    }

    private void AplicarFiltros()
    {
        IEnumerable<Documento> documentos =
            _servicio.ObtenerDocumentos();

        if (!string.IsNullOrWhiteSpace(_busquedaActual))
        {
            documentos = documentos.Where(
                x => x.NumeroDocumento.Contains(
                    _busquedaActual,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (_tipoSeleccionado != "Todos los tipos")
        {
            documentos = documentos.Where(
                x => x.TipoDocumento == _tipoSeleccionado);
        }

        if (_estadoSeleccionado != "Todos los estados")
        {
            documentos = documentos.Where(
                x => x.Estado == _estadoSeleccionado);
        }

        _documentosFiltrados.Clear();

        foreach (var documento in documentos)
        {
            _documentosFiltrados.Add(documento);
        }
    }

    private async void OnAgregarClicked(
        object? sender, EventArgs e)
    {
        _servicio.DocumentoEnEdicion = null;

        await Shell.Current.GoToAsync(
            "//documento-form");
    }

    private async void OnDocumentoSeleccionado(
        object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is not Documento documento)
        {
            return;
        }

        DocumentosCollection.SelectedItem = null;

        _servicio.DocumentoEnEdicion = documento;

        await Shell.Current.GoToAsync(
            "//documento-form");
    }

    private async void OnEditarClicked(
        object? sender, EventArgs e)
    {
        if (sender is not Button boton ||
            boton.CommandParameter is not Documento documento)
        {
            return;
        }

        DocumentosCollection.SelectedItem = null;

        _servicio.DocumentoEnEdicion = documento;

        await Shell.Current.GoToAsync(
            "//documento-form");
    }

    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (sender is not Button boton ||
            boton.CommandParameter is not Documento documento)
        {
            return;
        }

        DocumentosCollection.SelectedItem = null;

        bool confirmar = await DisplayAlertAsync(
            "Eliminar documento",
            $"¿Deseas eliminar el documento {documento.NumeroDocumento}?",
            "Sí, eliminar",
            "Cancelar");

        if (!confirmar)
        {
            return;
        }

        bool eliminado =
            await _servicio.EliminarDocumentoAsync(
                documento.IdDocumento);

        if (eliminado)
        {
            AplicarFiltros();

            await DisplayAlertAsync(
                "Documento eliminado",
                "El documento se ha eliminado correctamente.",
                "Aceptar");
        }
        else
        {
            await DisplayAlertAsync(
                "Error",
                "No se encontró el documento seleccionado.",
                "Aceptar");
        }
    }
}
