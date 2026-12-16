namespace ExploraCostaRica.Models.DTOs
{
    // Datos mínimos de un destino para consultar APIs externas.
    // Evita cargar todo el detalle cuando solo hacen falta las coordenadas.
    public class UbicacionDestinoDto
    {
        public int DestinoId { get; set; }
        public string Nombre { get; set; } = "";
        public double? Latitud { get; set; }
        public double? Longitud { get; set; }

        public bool TieneCoordenadas => Latitud.HasValue && Longitud.HasValue;
    }
}