const int PrimerId = 1;
const int FechaMinima = 1;
const int GolesMinimos = 0;
const string RutaPartidos = "/partidos";
const string RutaPartidosDeEquipo = "/equipos/{id}/partidos";
const string ErrorFechaInvalida = "La fecha debe ser mayor a cero";
const string ErrorEquipoInvalido = "El equipo local o visitante no existe";
const string ErrorEquiposIguales = "El equipo local y el visitante deben ser distintos";
const string ErrorGolesInvalidos = "Los goles deben ser obligatorios y mayores o iguales a cero";
const string ErrorEquipoNoEncontrado = "Equipo no encontrado";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Equipo[] equipos =
[
    new Equipo("camba-cua", "Camba Cuá FC"),
    new Equipo("mandiyu", "Deportivo Mandiyú"),
    new Equipo("boca-unidos", "Boca Unidos"),
    new Equipo("alvear", "Alvear"),
    new Equipo("curupay", "Curupay"),
    new Equipo("sportivo", "Sportivo"),
    new Equipo("river", "River Plate"),
    new Equipo("boca", "Boca Juniors"),
];

// Partidos en memoria: se reinician al reiniciar la API.
List<Partido> partidos =
[
    new(1, 1, "camba-cua", "river", 2, 1),
    new(2, 1, "mandiyu", "boca", 1, 1),
    new(3, 1, "boca-unidos", "alvear", 3, 0),
    new(4, 1, "curupay", "sportivo", 0, 2),
    new(5, 2, "river", "mandiyu", 0, 1),
    new(6, 2, "boca", "camba-cua", 2, 2),
    new(7, 2, "alvear", "curupay", 1, 0),
    new(8, 2, "sportivo", "boca-unidos", 1, 1),
    new(9, 3, "camba-cua", "mandiyu", null, null),
    new(10, 3, "boca-unidos", "river", null, null),
    new(11, 3, "boca", "alvear", null, null),
    new(12, 3, "sportivo", "curupay", null, null),
];
object bloqueoPartidos = new();

app.MapGet("/equipos", () => equipos);

app.MapPost(RutaPartidos, (NuevoPartido pedido) =>
{
    var mensajeError = ValidarNuevoPartido(pedido);
    if (mensajeError is not null)
        return Results.BadRequest(new ErrorRespuesta(mensajeError));

    var creado = CrearPartido(pedido);
    return Results.Created($"{RutaPartidos}/{creado.Id}", creado);
});

app.MapGet(RutaPartidosDeEquipo, (string id) =>
{
    if (!EsEquipoValido(id))
        return Results.NotFound(new ErrorRespuesta(ErrorEquipoNoEncontrado));

    return Results.Ok(ObtenerPartidosDeEquipo(id));
});

app.Run();

bool EsEquipoValido(string? id) =>
    !string.IsNullOrWhiteSpace(id) && equipos.Any(e => e.Id == id);

bool EsGolValido(int? goles) =>
    goles.HasValue && goles.Value >= GolesMinimos;

string? ValidarNuevoPartido(NuevoPartido pedido)
{
    if (pedido.Fecha < FechaMinima)
        return ErrorFechaInvalida;
    if (!EsEquipoValido(pedido.Local) || !EsEquipoValido(pedido.Visitante))
        return ErrorEquipoInvalido;
    if (pedido.Local == pedido.Visitante)
        return ErrorEquiposIguales;
    if (!EsGolValido(pedido.GolesLocal) || !EsGolValido(pedido.GolesVisitante))
        return ErrorGolesInvalidos;
    return null;
}

Partido CrearPartido(NuevoPartido pedido)
{
    lock (bloqueoPartidos)
    {
        var siguienteId = partidos.Count == 0 ? PrimerId : partidos.Max(p => p.Id) + 1;
        var partido = new Partido(siguienteId, pedido.Fecha, pedido.Local!, pedido.Visitante!, pedido.GolesLocal, pedido.GolesVisitante);
        partidos.Add(partido);
        return partido;
    }
}

Partido[] ObtenerPartidosDeEquipo(string idEquipo)
{
    lock (bloqueoPartidos)
    {
        return partidos
            .Where(p => p.Local == idEquipo || p.Visitante == idEquipo)
            .OrderBy(p => p.Fecha)
            .ThenBy(p => p.Id)
            .ToArray();
    }
}

public record Equipo(string Id, string Nombre);

public record Partido(int Id, int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante);

internal record NuevoPartido(int Fecha, string? Local, string? Visitante, int? GolesLocal, int? GolesVisitante);

internal record ErrorRespuesta(string Error);

public partial class Program;
