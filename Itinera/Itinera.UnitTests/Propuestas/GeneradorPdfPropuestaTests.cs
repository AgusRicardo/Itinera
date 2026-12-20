using Itinera.Api.Services.Exportacion;
using Itinera.Api.Services.Propuestas;
using Itinera.Application.Propuestas.Dtos;
using Xunit;

namespace Itinera.UnitTests.Propuestas;

public class GeneradorPdfPropuestaTests
{
    [Fact]
    public void Genera_un_pdf_aunque_el_itinerario_ocupe_varias_paginas()
    {
        var propuesta = new PropuestaResponse
        {
            Id = 7,
            EmpresaNombre = "Viajes SA",
            ClienteNombre = "Ana Gomez",
            CantidadViajeros = 2,
            PresupuestoUsado = 1500,
            Destinos =
            [
                new DestinoPropuestaResponse
                {
                    Descripcion = "Roma, Italia",
                    Itinerario = new ItinerarioResponse
                    {
                        Costo = 1500,
                        Actividades = Enumerable.Range(0, 60).Select(indice => new ActividadItinerarioResponse
                        {
                            Nombre = $"Visita {indice}",
                            Descripcion = new string('a', 300),
                            DuracionEstimada = 90,
                            FechaHoraInicio = new DateTime(2027, 1, 1, 9, 0, 0, DateTimeKind.Utc).AddHours(indice * 8)
                        }).ToList()
                    }
                }
            ]
        };

        var contenido = new GeneradorPdfPropuesta().Generar(propuesta);

        Assert.Equal("%PDF"u8.ToArray(), contenido[..4]);
    }

    [Theory]
    [InlineData(45, "45 min")]
    [InlineData(120, "2 h")]
    [InlineData(150, "2 h 30 min")]
    public void La_duracion_se_muestra_en_horas_y_minutos(int minutos, string esperado)
        => Assert.Equal(esperado, FormatoPdf.Duracion(minutos));

    [Fact]
    public void El_dia_se_muestra_en_espanol()
        => Assert.Equal("Miércoles 16/12/2026", FormatoPdf.Dia(new DateOnly(2026, 12, 16)));
}
