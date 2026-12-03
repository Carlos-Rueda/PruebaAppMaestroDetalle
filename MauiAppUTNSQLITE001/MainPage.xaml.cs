using MauiAppUTNSQLITE001.Data;
using MauiAppUTNSQLITE001.Models;

namespace MauiAppUTNSQLITE001
{
    public partial class MainPage : ContentPage
    {
        private Productos productos;

        public MainPage()
        {
            InitializeComponent();
            productos = new Productos("tienda.db");
        }

        public MainPage(Producto producto) 
        {
            InitializeComponent();
            productos = new Productos("tienda.db");
            if (producto != null)
            {
                // modo edicion
                IdEntry.Text = producto.Id.ToString();
                NombreEntry.Text = producto.Nombre;
                DescripcionEntry.Text = producto.Descripcion;
                PrecioEntry.Text = producto.Precio.ToString();
                StockEntry.Text = producto.Stock.ToString();
                IVAEntry.Text = producto.IVA.ToString();
                ClasificacionEntry.Text = producto.Clasificacion;
            }
            else
            {
                // modo creacion
                IdEntry.Text = "";
                NombreEntry.Text = "";
                DescripcionEntry.Text = "";
                PrecioEntry.Text = "";
                StockEntry.Text = "";
                IVAEntry.Text = "";
                ClasificacionEntry.Text = "";
            }
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevoProducto = productos.Insertar(
                    new Producto
                    {
                        Nombre = NombreEntry.Text,
                        Descripcion = DescripcionEntry.Text,
                        Precio = Convert.ToDouble(PrecioEntry.Text),
                        Stock = Convert.ToDouble(StockEntry.Text),
                        IVA = Convert.ToDouble(IVAEntry.Text),
                        Clasificacion = ClasificacionEntry.Text
                    }
                );
                IdEntry.Text = nuevoProducto.Id.ToString();
                DisplayAlertAsync("Éxito", "Producto creado con éxito", "OK");
            }
            catch (Exception ex)
            { 
                DisplayAlertAsync("Error", "Error al crear el producto. " + ex.Message, "OK");
            }
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                Producto producto = productos.LeerPorId(Convert.ToInt32(IdEntry.Text));
                if (producto != null)
                {
                    NombreEntry.Text = producto.Nombre;
                    DescripcionEntry.Text = producto.Descripcion;
                    PrecioEntry.Text = producto.Precio.ToString();
                    StockEntry.Text = producto.Stock.ToString();
                    IVAEntry.Text = producto.IVA.ToString();
                    ClasificacionEntry.Text = producto.Clasificacion;
                }
                else
                {
                    DisplayAlertAsync("Información", "Producto no encontrado", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al leer los productos. " + ex.Message, "OK");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool actualizado = productos.Actualizar(new Producto
                {
                    Id = Convert.ToInt32(IdEntry.Text),
                    Nombre = NombreEntry.Text,
                    Descripcion = DescripcionEntry.Text,
                    Precio = Convert.ToDouble(PrecioEntry.Text),
                    Stock = Convert.ToDouble(StockEntry.Text),
                    IVA = Convert.ToDouble(IVAEntry.Text),
                    Clasificacion = ClasificacionEntry.Text
                });

                if (actualizado)
                    DisplayAlertAsync("Éxito", "Producto actualizado con éxito", "OK");
                else
                    DisplayAlertAsync("Información", "No se pudo actualizar el producto", "OK");
            }
            catch (Exception ex)
            {
              DisplayAlertAsync("Error", "Error al actualizar el producto. " + ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool eliminado = productos.Eliminar(Convert.ToInt32(IdEntry.Text));
                if (eliminado)
                {
                    IdEntry.Text = string.Empty;
                    NombreEntry.Text = string.Empty;
                    DescripcionEntry.Text = string.Empty;
                    PrecioEntry.Text = string.Empty;
                    StockEntry.Text = string.Empty;
                    IVAEntry.Text = string.Empty;
                    ClasificacionEntry.Text = string.Empty;
                    DisplayAlertAsync("Éxito", "Producto eliminado con éxito", "OK");
                }
                else
                    DisplayAlertAsync("Información", "No se pudo eliminar el producto", "OK");
            }
            catch(Exception ex)
            {
               DisplayAlertAsync("Error", "Error al borrar el producto. " + ex.Message, "OK");
            }
        }

        private void cmdVolver_Clicked(object sender, EventArgs e)
        {
            // regresar a la página maestro
            Navigation.PopAsync();
        }
    }
}
