namespace PruebaAppMaestroDetalle.Models
{
    public class Especimen
    {
        public int Id { get; set; }
        public string NombreComun { get; set; } = string.Empty;
        public string NombreCientifico { get; set; } = string.Empty;
        public string FamiliaBotanica { get; set; } = string.Empty;
        public double Altitud { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int ExpedicionId { get; set; }
    }
}
