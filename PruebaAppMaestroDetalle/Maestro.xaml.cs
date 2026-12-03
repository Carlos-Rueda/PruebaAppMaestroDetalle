using PruebaAppMaestroDetalle.Data;
using PruebaAppMaestroDetalle.Models;

namespace PruebaAppMaestroDetalle
{
    public partial class Maestro : ContentPage
    {
        private readonly Herbario herbario;

        public Maestro()
        {
            InitializeComponent();
            herbario = new Herbario("herbario.db");
            CargarExpediciones();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarExpediciones();
            CargarEspecimenesDeExpedicionActual();
        }

        private void CargarExpediciones()
        {
            ListaExpediciones.ItemsSource = herbario.ObtenerTodasExpediciones();
        }

        private void CargarEspecimenesDeExpedicionActual()
        {
            if (int.TryParse(txtId.Text?.Trim(), out int idExpedicion))
            {
                ListaEspecimenes.ItemsSource = herbario.ObtenerEspecimenesPorExpedicion(idExpedicion);
            }
            else
            {
                ListaEspecimenes.ItemsSource = new List<Especimen>();
            }
        }

        private async void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTituloRuta.Text) ||
                    string.IsNullOrWhiteSpace(txtZonaEcologica.Text) ||
                    string.IsNullOrWhiteSpace(txtFecha.Text))
                {
                    await DisplayAlertAsync("Campos vacíos", "Completa Título de la Ruta, Zona Ecológica y Fecha.", "OK");
                    return;
                }

                var nuevaExpedicion = herbario.InsertarExpedicion(
                    new Expedicion
                    {
                        TituloRuta = txtTituloRuta.Text.Trim(),
                        ZonaEcologica = txtZonaEcologica.Text.Trim(),
                        Fecha = txtFecha.Text.Trim()
                    }
                );
                txtId.Text = nuevaExpedicion.Id.ToString();
                CargarExpediciones();
                CargarEspecimenesDeExpedicionActual();
                await DisplayAlertAsync("Éxito", "Expedición creada con éxito", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al crear la expedición. " + ex.Message, "OK");
            }
        }

        private async void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text?.Trim(), out int id))
                {
                    CargarExpediciones();
                    await DisplayAlertAsync("Información", "Se cargaron todas las expediciones. Ingresa un ID numérico para buscar una ruta específica.", "OK");
                    return;
                }

                Expedicion? expedicion = herbario.ObtenerExpedicionPorId(id);
                if (expedicion != null)
                {
                    txtTituloRuta.Text = expedicion.TituloRuta;
                    txtZonaEcologica.Text = expedicion.ZonaEcologica;
                    txtFecha.Text = expedicion.Fecha;
                    ListaEspecimenes.ItemsSource = herbario.ObtenerEspecimenesPorExpedicion(expedicion.Id);
                }
                else
                {
                    ListaEspecimenes.ItemsSource = new List<Especimen>();
                    await DisplayAlertAsync("Información", "Expedición no encontrada", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al leer las expediciones. " + ex.Message, "OK");
            }
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text?.Trim(), out int id))
                {
                    await DisplayAlertAsync("Error", "Ingresa un ID numérico válido para actualizar.", "OK");
                    return;
                }

                bool actualizado = herbario.ActualizarExpedicion(new Expedicion
                {
                    Id = id,
                    TituloRuta = txtTituloRuta.Text?.Trim() ?? string.Empty,
                    ZonaEcologica = txtZonaEcologica.Text?.Trim() ?? string.Empty,
                    Fecha = txtFecha.Text?.Trim() ?? string.Empty
                });

                if (actualizado)
                {
                    CargarExpediciones();
                    CargarEspecimenesDeExpedicionActual();
                    await DisplayAlertAsync("Éxito", "Expedición actualizada con éxito", "OK");
                }
                else
                {
                    await DisplayAlertAsync("Información", "No se pudo actualizar la expedición", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al actualizar la expedición. " + ex.Message, "OK");
            }
        }

        private async void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text?.Trim(), out int id))
                {
                    await DisplayAlertAsync("Error", "Ingresa un ID numérico válido para borrar.", "OK");
                    return;
                }

                bool eliminado = herbario.EliminarExpedicion(id);
                if (eliminado)
                {
                    txtId.Text = string.Empty;
                    txtTituloRuta.Text = string.Empty;
                    txtZonaEcologica.Text = string.Empty;
                    txtFecha.Text = string.Empty;
                    CargarExpediciones();
                    CargarEspecimenesDeExpedicionActual();
                    await DisplayAlertAsync("Éxito", "Expedición eliminada con éxito", "OK");
                }
                else
                {
                    await DisplayAlertAsync("Información", "No se pudo eliminar la expedición", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al borrar la expedición. " + ex.Message, "OK");
            }
        }

        private void ListaExpediciones_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Expedicion seleccionada)
                return;

            txtId.Text = seleccionada.Id.ToString();
            txtTituloRuta.Text = seleccionada.TituloRuta;
            txtZonaEcologica.Text = seleccionada.ZonaEcologica;
            txtFecha.Text = seleccionada.Fecha;
            ListaEspecimenes.ItemsSource = herbario.ObtenerEspecimenesPorExpedicion(seleccionada.Id);
        }

        private async void ListaEspecimenes_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Especimen seleccionado)
                return;

            ListaEspecimenes.SelectedItem = null;
            await Navigation.PushAsync(new MainPage(seleccionado));
        }

        private async void cmdNuevoEspecimen_Clicked(object? sender, EventArgs e)
        {
            int? idExpedicion = int.TryParse(txtId.Text?.Trim(), out int id) ? id : null;
            await Navigation.PushAsync(new MainPage(idExpedicion));
        }
    }
}
