namespace DXBlazorServer.Models.Dto
{
    // DTO representa un egreso junto con sus valores de clave foránea
    public class EgresoDto
    {
        public int Id { get; set; }
        public decimal CantidadEgreso { get; set; }
        public DateTime Fecha { get; set; }
        public int IdUsuario { get; set; }
        public int IdCategoria { get; set; }

        // Campos de conveniencia opcionales (se rellenan si se une/busca)
        public string? UsuarioNombre { get; set; }
        public string? CategoriaNombre { get; set; }
    }

        public static class EgresoDtoMapper
    {
        public static EgresoDto ToDto(this Egreso egreso, Usuario? usuario = null, catEgreso? categoria = null)
        {
            if (egreso == null) throw new ArgumentNullException(nameof(egreso));
            return new EgresoDto
            {
                Id = egreso.Id,
                CantidadEgreso = egreso.CantidadEgreso,
                Fecha = egreso.Fecha,
                IdUsuario = egreso.IdUsuario,
                IdCategoria = egreso.IdCategoria,
                UsuarioNombre = usuario?.Nombre,
                CategoriaNombre = categoria?.CategoriaEgreso
            };
        }
    }

}
