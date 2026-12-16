namespace ExploraCostaRica.Models.DTOs
{
    // Un destino con coordenadas en el que el usuario tiene favoritos.
    public class FavoritoDestinoMapaDto
    {
        public int DestinationId { get; set; }

        public string Nombre { get; set; } = "";

        public string Provincia { get; set; } = "";

        public double Latitud { get; set; }

        public double Longitud { get; set; }

        public string? ImageUrl { get; set; }

        // Favoritos del usuario que pertenecen a este destino.
        public List<FavoritoDestinoItemDto> Favoritos { get; set; } = new();

        public int Total => Favoritos.Count;
    }

    public class FavoritoDestinoItemDto
    {
        public long MediaId { get; set; }

        public string Titulo { get; set; } = "";

        public string Tipo { get; set; } = "";

        public string? Url { get; set; }
    }
}
