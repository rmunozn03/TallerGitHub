using Conciliacion.Application.Interfaces;
using Conciliacion.Application.UseCases;
using Conciliacion.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Conciliacion.UnitTests;

public class ObtenerCuentasUseCaseTests
{
    private readonly Mock<IConciliacionSession> _sessionMock = new();

    private ObtenerCuentasUseCase CreateSut() => new(_sessionMock.Object);

    private static ConciliacionJson CriarConciliacionConCuentas()
    {
        var cuentas = new List<Cuenta>
        {
            CriarCuenta("11010101", "CONCILIADA", "BAJA", 0m),
            CriarCuenta("11010200", "PARCIAL", "MEDIA", 0.50m),
            CriarCuenta("11010300", "NO_CONCILIADA", "ALTA", 100m)
        };
        return new ConciliacionJson { Cuentas = cuentas };
    }

    private static Cuenta CriarCuenta(string cuenta, string estado, string severidad, decimal diferencia) => new()
    {
        CuentaMayor = new CuentaMayor { CuentaContable = cuenta, CodigoBanco = "01", CodigoSucursal = "001", CodigoMoneda = "USD" },
        Saldos = new Saldos { SaldoFinalFuente = 1000m + diferencia, SaldoFinalConciliado = 1000m },
        ResumenMovimientos = new ResumenMovimientos(),
        Diferencias = new Diferencias { DiferenciaNeta = diferencia, DiferenciaAbsoluta = Math.Abs(diferencia), ToleranciaPermitida = 1m, ExcedeTolerancia = Math.Abs(diferencia) > 1m },
        EstadoConciliacion = new EstadoConciliacion { Codigo = estado, Severidad = severidad },
        PartidasConciliatorias = [],
        Trazabilidad = new Trazabilidad { RegistrosFuente = new RegistrosFuente() }
    };

    [Fact]
    public void Execute_SinFiltros_RetornaTodasLasCuentas()
    {
        _sessionMock.Setup(s => s.Obtener("s1")).Returns(CriarConciliacionConCuentas());
        var filtros = new FiltrosCuentas { Page = 1, PageSize = 20 };

        var resultado = CreateSut().Execute("s1", filtros);

        resultado.Should().NotBeNull();
        resultado!.Total.Should().Be(3);
        resultado.Items.Should().HaveCount(3);
    }

    [Fact]
    public void Execute_FiltroEstado_RetornaSoloCuentasConEseEstado()
    {
        _sessionMock.Setup(s => s.Obtener("s1")).Returns(CriarConciliacionConCuentas());
        var filtros = new FiltrosCuentas { Estado = "CONCILIADA", Page = 1, PageSize = 20 };

        var resultado = CreateSut().Execute("s1", filtros);

        resultado!.Total.Should().Be(1);
        resultado.Items.Single().EstadoCodigo.Should().Be("CONCILIADA");
    }

    [Fact]
    public void Execute_Paginacion_RetornaPaginaCorrecta()
    {
        _sessionMock.Setup(s => s.Obtener("s1")).Returns(CriarConciliacionConCuentas());
        var filtros = new FiltrosCuentas { Page = 1, PageSize = 2 };

        var resultado = CreateSut().Execute("s1", filtros);

        resultado!.Items.Should().HaveCount(2);
        resultado.TotalPages.Should().Be(2);
    }

    [Fact]
    public void Execute_SesionVacia_RetornaNull()
    {
        _sessionMock.Setup(s => s.Obtener("s1")).Returns((ConciliacionJson?)null);

        var resultado = CreateSut().Execute("s1", new FiltrosCuentas());

        resultado.Should().BeNull();
    }

    [Fact]
    public void Execute_OrdenadoPorDiferenciaDescendente()
    {
        _sessionMock.Setup(s => s.Obtener("s1")).Returns(CriarConciliacionConCuentas());
        var filtros = new FiltrosCuentas { Page = 1, PageSize = 20 };

        var resultado = CreateSut().Execute("s1", filtros);

        resultado!.Items.First().DiferenciaNeta.Should().BeGreaterThanOrEqualTo(resultado.Items.Last().DiferenciaNeta);
    }
}
