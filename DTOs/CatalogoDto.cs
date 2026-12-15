namespace CafeteriaQr.Api.DTOs;

public record CategoriaDto(int Id, string Nombre);

public record ProductoDto(int Id, string Nombre, decimal Precio, int CategoriaId, string Categoria, string? ImagenRuta = null);

public record MesaDto(int Id, int Numero, int Capacidad, string Estado);
