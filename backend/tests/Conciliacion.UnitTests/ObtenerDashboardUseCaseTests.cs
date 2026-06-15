using Conciliacion.Application.Interfaces;
using Conciliacion.Application.UseCases;
using Conciliacion.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Conciliacion.UnitTests;

public class ObtenerDashboardUseCaseTests
{
    private readonly Mock<IConciliacionSession> _sessionMock = new();

    private ObtenerDashboardUseCase CreateSut() => new(_sessionMock.Object);

    private static ConciliacionJson CriarConciliacion() => new()
    {
        Metadata = new MetadataInfo { Ambiente = "QA" },
        Ejecucion = new EjecucionInfo
        {
            IdEjecucion = "EJ-001",
            FechaProceso = "2026-05-19",
            FechaHoraInicio = "2026-05-19T10:00:00",
            FechaHoraFin = "2026-05-19T10:03:00",
            EstadoEjecucion = "FINALIZADO",
            Usuario = "USR1",
            Programa = "GLRPT001"
        },
        ControlTotales = new ControlTotales
        {
            TotalCuentasProcesadas = 150,
            TotalCuentasConciliadas = 134,
            TotalCuentasConDiferencia = 16,
            SumatoriaSaldoFinalFuente = 12455000.25m,
            SumatoriaSaldoFinalConciliado = 12454980.75m,
            SumatoriaDiferenciaNeta = 19.50m
        }
    };

    [Fact]
    public void Execute_SesionConDatos_RetornaDashboardConKpisCorrectos()
    {
        var conciliacion = CriarConciliacion();
        _sessionMock.Setup(s => s.Obtener("session1")).Returns(conciliacion);

        var resultado = CreateSut().Execute("session1");

        resultado.Should().NotBeNull();
        resultado!.Kpis.TotalCuentasProcesadas.Should().Be(150);
        resultado.Kpis.TotalCuentasConciliadas.Should().Be(134);
        resultado.Kpis.TotalCuentasConDiferencia.Should().Be(16);
        resultado.Kpis.SumatoriaDiferenciaNeta.Should().Be(19.50m);
        resultado.Ejecucion.IdEjecucion.Should().Be("EJ-001");
        resultado.Ejecucion.Ambiente.Should().Be("QA");
    }

    [Fact]
    public void Execute_SesionVacia_RetornaNull()
    {
        _sessionMock.Setup(s => s.Obtener("session1")).Returns((ConciliacionJson?)null);

        var resultado = CreateSut().Execute("session1");

        resultado.Should().BeNull();
    }
}
