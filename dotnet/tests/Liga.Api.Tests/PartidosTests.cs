using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

public class PartidosTests : IDisposable
{
    private const string RutaPartidos = "/partidos";
    private const string EquipoLocal = "camba-cua";
    private const string EquipoRival = "river";
    private const string EquipoAlvear = "alvear";
    private const string EquipoInexistente = "inexistente";
    private const string JsonMediaType = "application/json";
    private const int CantidadPartidosInicialesCambaCua = 3;

    private readonly WebApplicationFactory<Program> _factory = new();

    public void Dispose() => _factory.Dispose();

    public static TheoryData<object> PedidosInvalidos =>
    [
        new { fecha = 4, local = EquipoInexistente, visitante = EquipoLocal, golesLocal = (int?)1, golesVisitante = (int?)0 },
        new { fecha = 4, local = EquipoLocal, visitante = EquipoInexistente, golesLocal = (int?)1, golesVisitante = (int?)0 },
        new { fecha = 4, local = EquipoLocal, visitante = EquipoLocal, golesLocal = (int?)1, golesVisitante = (int?)0 },
        new { fecha = 0, local = EquipoLocal, visitante = EquipoRival, golesLocal = (int?)1, golesVisitante = (int?)0 },
        new { fecha = 4, local = EquipoLocal, visitante = EquipoRival, golesLocal = (int?)-1, golesVisitante = (int?)0 },
        new { fecha = 4, local = EquipoLocal, visitante = EquipoRival, golesLocal = (int?)1, golesVisitante = (int?)-2 },
        new { fecha = 4, local = EquipoLocal, visitante = EquipoRival, golesLocal = (int?)null, golesVisitante = (int?)0 },
        new { fecha = 4, local = EquipoLocal, visitante = EquipoRival, golesLocal = (int?)1, golesVisitante = (int?)null },
    ];

    [Fact]
    public async Task CA1_crea_un_partido_valido_y_devuelve_201()
    {
        var cliente = _factory.CreateClient();
        var pedido = new { fecha = 4, local = EquipoLocal, visitante = EquipoAlvear, golesLocal = 3, golesVisitante = 1 };

        var respuesta = await cliente.PostAsJsonAsync(RutaPartidos, pedido);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.Equal(new Partido(13, 4, EquipoLocal, EquipoAlvear, 3, 1), creado);
    }

    [Theory]
    [MemberData(nameof(PedidosInvalidos))]
    public async Task CA2_devuelve_400_con_error_si_los_datos_son_invalidos(object pedido)
    {
        var cliente = _factory.CreateClient();

        var respuesta = await cliente.PostAsJsonAsync(RutaPartidos, pedido);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal(JsonMediaType, respuesta.Content.Headers.ContentType?.MediaType);
        var error = await respuesta.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.False(string.IsNullOrWhiteSpace(error?.Error));
        var partidos = await cliente.GetFromJsonAsync<Partido[]>($"/equipos/{EquipoLocal}/partidos");
        Assert.Equal(CantidadPartidosInicialesCambaCua, partidos!.Length);
    }

    [Fact]
    public async Task CA3_devuelve_partidos_de_un_equipo_ordenados_por_fecha_e_id()
    {
        var cliente = _factory.CreateClient();

        var respuesta = await cliente.GetAsync($"/equipos/{EquipoLocal}/partidos");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var partidos = await respuesta.Content.ReadFromJsonAsync<Partido[]>();
        Assert.Equal([1, 6, 9], partidos!.Select(p => p.Id));
        Assert.Null(partidos![2].GolesLocal);
        Assert.Null(partidos[2].GolesVisitante);
    }

    [Fact]
    public async Task CA4_devuelve_404_con_error_si_el_equipo_no_existe()
    {
        var cliente = _factory.CreateClient();

        var respuesta = await cliente.GetAsync($"/equipos/{EquipoInexistente}/partidos");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal(JsonMediaType, respuesta.Content.Headers.ContentType?.MediaType);
        var error = await respuesta.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.False(string.IsNullOrWhiteSpace(error?.Error));
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task HU1_cargar_resultado_de_un_partido_lo_registra_en_memoria()
    {
        var cliente = _factory.CreateClient();
        var pedido = new { fecha = 4, local = EquipoLocal, visitante = EquipoAlvear, golesLocal = 3, golesVisitante = 1 };

        var respuesta = await cliente.PostAsJsonAsync(RutaPartidos, pedido);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await respuesta.Content.ReadFromJsonAsync<Partido>();
        var partidosAlvear = await cliente.GetFromJsonAsync<Partido[]>($"/equipos/{EquipoAlvear}/partidos");
        Assert.Contains(partidosAlvear!, p => p == creado);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task HU2_consultar_partidos_de_un_equipo_muestra_el_nuevo_resultado_ordenado()
    {
        var cliente = _factory.CreateClient();
        var pedido = new { fecha = 1, local = EquipoLocal, visitante = EquipoAlvear, golesLocal = 2, golesVisitante = 0 };

        var creado = await (await cliente.PostAsJsonAsync(RutaPartidos, pedido)).Content.ReadFromJsonAsync<Partido>();
        var respuesta = await cliente.GetAsync($"/equipos/{EquipoLocal}/partidos");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var partidos = await respuesta.Content.ReadFromJsonAsync<Partido[]>();
        Assert.Equal([1, creado!.Id, 6, 9], partidos!.Select(p => p.Id));
    }

    private sealed record ErrorDto(string Error);
}
