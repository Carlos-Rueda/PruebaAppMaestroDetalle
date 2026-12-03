using MauiAppUTNSQLITE001.Data;
using MauiAppUTNSQLITE001.Models;

namespace MauiAppUTNSQLITE001;

public partial class Maestro : ContentPage
{
    Productos productos;

    public Maestro()
	{
		InitializeComponent();
        productos = new Productos("tienda.db");
    }

    private void cmdLeerPorClasificacion_Clicked(object sender, EventArgs e)
    {
        // leer un registro de Clasificaciones
        // PERO eso no lo haremos por tiempo, solo vamos a simular la lectura de un registro de Clasificaciones

        // lo que si vamos a leer es un registro de Productos por Clasificacion
        List<Producto> listProductos = productos.LeerPorClasificacion(ClasificacionEntry.Text);
        ProductosCollectionView.ItemsSource = listProductos;
        if (listProductos.Count == 0)
        {
            DisplayAlertAsync("Información", "No se encontraron productos con la clasificación especificada", "OK");
        }
    }

    private void cmdCrear_Clicked(object sender, EventArgs e)
    {

    }

    private void cmdActualizar_Clicked(object sender, EventArgs e)
    {

    }

    private void cmdBorrar_Clicked(object sender, EventArgs e)
    {

    }

    private void ProductosCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Producto productoSeleccionado = (Producto) e.CurrentSelection.FirstOrDefault();
        Navigation.PushAsync(new MainPage(productoSeleccionado));
        
    }

    private void cmdNuevoProducto_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new MainPage(null));
    }
}