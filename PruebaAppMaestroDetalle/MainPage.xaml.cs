using System.Globalization;
using PruebaAppMaestroDetalle.Data;
using PruebaAppMaestroDetalle.Models;

namespace PruebaAppMaestroDetalle
{
    public partial class MainPage : ContentPage
    {
        private enum ModoPagina
        {
            Completo,
            Nuevo,
            Edicion
        }

        private readonly Herbario herbario;
        private readonly ModoPagina _modo;
        private readonly int? _expedicionIdPreseleccionada;

        public MainPage()
        {
            InitializeComponent();
            herbario = new Herbario("herbario.db");
            _modo = ModoPagina.Completo;
            CargarExpedicionesEnPicker();
            CargarEspecimenes();
            ConfigurarVisibilidad();
        }

        public MainPage(int? expedicionIdInicial)
        {
            InitializeComponent();
            herbario = new Herbario("herbario.db");
            _modo = ModoPagina.Nuevo;
            _expedicionIdPreseleccionada = expedicionIdInicial;

            Title = "Nuevo Espécimen";
            lblTitulo.Text = "Nuevo Espécimen";
            lblId.IsVisible = false;
            txtId.IsVisible = false;

            CargarExpedicionesEnPicker(expedicionIdInicial);
            ConfigurarVisibilidad();
        }

        public MainPage(Especimen especimenEditar)
        {
            InitializeComponent();
            herbario = new Herbario("herbario.db");
            _modo = ModoPagina.Edicion;
            _expedicionIdPreseleccionada = especimenEditar.ExpedicionId;

            Title = "Editar Espécimen";
            lblTitulo.Text = "Editar Espécimen";
            txtId.IsReadOnly = true;

            CargarExpedicionesEnPicker(especimenEditar.ExpedicionId);
            CargarEspecimenEnFormulario(especimenEditar);
            ConfigurarVisibilidad();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (_modo == ModoPagina.Completo)
            {
                int? expActual = (ExpedicionPicker.SelectedItem as Expedicion)?.Id ?? _expedicionIdPreseleccionada;
                CargarExpedicionesEnPicker(expActual);
                CargarEspecimenes();
            }
            else
            {
                ConfigurarVisibilidad();
            }
        }

        private void ConfigurarVisibilidad()
        {
            bool esNuevo = _modo == ModoPagina.Nuevo;
            bool esEdicion = _modo == ModoPagina.Edicion;

            cmdCrear.IsVisible = esNuevo || _modo == ModoPagina.Completo;
            Grid.SetColumnSpan(cmdCrear, esNuevo ? 2 : 1);

            cmdActualizar.IsVisible = esEdicion || _modo == ModoPagina.Completo;
            cmdBorrar.IsVisible = esEdicion || _modo == ModoPagina.Completo;
            cmdVolver.IsVisible = _modo != ModoPagina.Completo;
            Grid.SetRow(cmdVolver, esNuevo ? 1 : 2);

            cmdLeer.IsVisible = _modo == ModoPagina.Completo;
            lblResultados.IsVisible = _modo == ModoPagina.Completo;
            ListaEspecimenes.IsVisible = _modo == ModoPagina.Completo;
        }

        private void CargarExpedicionesEnPicker(int? idSeleccionar = null)
        {
            List<Expedicion> expediciones = herbario.ObtenerTodasExpediciones();
            ExpedicionPicker.ItemsSource = expediciones;

            if (idSeleccionar.HasValue)
            {
                Expedicion? match = expediciones.FirstOrDefault(ex => ex.Id == idSeleccionar.Value);
                if (match is not null)
                    ExpedicionPicker.SelectedItem = match;
            }
        }

        private void CargarEspecimenes()
        {
            ListaEspecimenes.ItemsSource = herbario.ObtenerTodosEspecimenes();
        }

        private void CargarEspecimenEnFormulario(Especimen especimen)
        {
            txtId.Text = especimen.Id.ToString();
            txtNombreComun.Text = especimen.NombreComun;
            txtNombreCientifico.Text = especimen.NombreCientifico;
            txtFamilia.Text = especimen.FamiliaBotanica;
            txtAltitud.Text = especimen.Altitud.ToString(CultureInfo.InvariantCulture);
            txtEstado.Text = especimen.Estado;
            txtDescripcion.Text = especimen.Descripcion;

            if (ExpedicionPicker.ItemsSource is List<Expedicion> expediciones)
                ExpedicionPicker.SelectedItem = expediciones.FirstOrDefault(ex => ex.Id == especimen.ExpedicionId);
        }

        private void LimpiarCampos()
        {
            txtId.Text = string.Empty;
            txtNombreComun.Text = string.Empty;
            txtNombreCientifico.Text = string.Empty;
            txtFamilia.Text = string.Empty;
            txtAltitud.Text = string.Empty;
            txtEstado.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            ExpedicionPicker.SelectedIndex = -1;
        }

        private async Task<Especimen?> LeerEspecimenDesdeFormularioAsync(bool requiereId)
        {
            int id = 0;
            if (requiereId && !int.TryParse(txtId.Text?.Trim(), out id))
            {
                await DisplayAlertAsync("Error", "Ingresa un ID numérico válido.", "OK");
                return null;
            }

            if (ExpedicionPicker.SelectedItem is not Expedicion expedicionSeleccionada)
            {
                await DisplayAlertAsync("Falta expedición", "Selecciona una expedición (créala primero en Maestro si no existe).", "OK");
                return null;
            }

            string nombreComun = txtNombreComun.Text?.Trim() ?? string.Empty;
            string nombreCientifico = txtNombreCientifico.Text?.Trim() ?? string.Empty;
            string familia = txtFamilia.Text?.Trim() ?? string.Empty;
            string estado = txtEstado.Text?.Trim() ?? string.Empty;
            string descripcion = txtDescripcion.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombreComun) || string.IsNullOrWhiteSpace(nombreCientifico))
            {
                await DisplayAlertAsync("Campos vacíos", "Completa al menos Nombre Común y Nombre Científico.", "OK");
                return null;
            }

            if (!double.TryParse(
                    txtAltitud.Text?.Trim().Replace(',', '.'),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double altitud))
            {
                await DisplayAlertAsync("Error", "Ingresa una Altitud numérica válida.", "OK");
                return null;
            }

            return new Especimen
            {
                Id = id,
                NombreComun = nombreComun,
                NombreCientifico = nombreCientifico,
                FamiliaBotanica = familia,
                Altitud = altitud,
                Estado = estado,
                Descripcion = descripcion,
                ExpedicionId = expedicionSeleccionada.Id
            };
        }

        private async void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            try
            {
                Especimen? especimen = await LeerEspecimenDesdeFormularioAsync(false);
                if (especimen is null)
                    return;

                herbario.InsertarEspecimen(especimen);
                await DisplayAlertAsync("Éxito", $"Espécimen guardado con ID {especimen.Id}.", "OK");

                if (_modo != ModoPagina.Completo)
                {
                    await Navigation.PopAsync();
                    return;
                }

                CargarEspecimenes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al insertar el espécimen: " + ex.Message, "OK");
            }
        }

        private async void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text?.Trim(), out int id))
                {
                    CargarEspecimenes();
                    return;
                }

                Especimen? encontrado = herbario.ObtenerEspecimenPorId(id);
                if (encontrado is not null)
                {
                    CargarEspecimenEnFormulario(encontrado);
                }
                else
                {
                    await DisplayAlertAsync("Información", "Espécimen no encontrado.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al leer el espécimen: " + ex.Message, "OK");
            }
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                Especimen? especimen = await LeerEspecimenDesdeFormularioAsync(true);
                if (especimen is null)
                    return;

                if (herbario.ActualizarEspecimen(especimen))
                {
                    await DisplayAlertAsync("Éxito", "Espécimen actualizado correctamente.", "OK");
                    if (_modo != ModoPagina.Completo)
                    {
                        await Navigation.PopAsync();
                        return;
                    }

                    CargarEspecimenes();
                    LimpiarCampos();
                }
                else
                {
                    await DisplayAlertAsync("Aviso", "No se encontró un espécimen con ese ID.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al actualizar el espécimen: " + ex.Message, "OK");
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

                if (herbario.EliminarEspecimen(id))
                {
                    await DisplayAlertAsync("Éxito", "Espécimen eliminado correctamente.", "OK");
                    if (_modo != ModoPagina.Completo)
                    {
                        await Navigation.PopAsync();
                        return;
                    }

                    CargarEspecimenes();
                    LimpiarCampos();
                }
                else
                {
                    await DisplayAlertAsync("Aviso", "No se encontró un espécimen con ese ID.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", "Error al borrar el espécimen: " + ex.Message, "OK");
            }
        }

        private async void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void ListaEspecimenes_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Especimen seleccionado)
                return;

            CargarEspecimenEnFormulario(seleccionado);
        }
    }
}
