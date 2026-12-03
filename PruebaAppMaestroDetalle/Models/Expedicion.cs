namespace PruebaAppMaestroDetalle.Models
{
    public class Expedicion
    {
        public int Id { get; set; }
        public string TituloRuta { get; set; } = string.Empty;
        public string ZonaEcologica { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;

        public override string ToString() => TituloRuta;
    }
}
