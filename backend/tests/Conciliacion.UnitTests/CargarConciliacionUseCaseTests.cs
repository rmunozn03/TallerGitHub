using Conciliacion.Application.Interfaces;
using Conciliacion.Application.UseCases;
using Conciliacion.Domain.Entities;
using FluentAssertions;
using Moq;

namespace Conciliacion.UnitTests;

public class CargarConciliacionUseCaseTests
{
    private readonly Mock<IJsonValidator> _validatorMock = new();
    private readonly Mock<IConciliacionSession> _sessionMock = new();

    private CargarConciliacionUseCase CreateSut() =>
        new(_validatorMock.Object, _sessionMock.Object);

    private const string JsonValido = """
    {
      "metadata": { "versionEstructura": "1.0.0", "sistemaOrigen": "IBS", "proceso": "CONC", "ambiente": "QA", "charset": "UTF-8" },
      "ejecucion": { "idEjecucion": "TEST-001", "fechaProceso": "2026-05-19", "fechaHoraInicio": "T", "fechaHoraFin": "T",
                     "usuario": "USR", "programa": "PRG", "libreria": "LIB", "estadoEjecucion": "FINALIZADO" },
      "contexto": { "banco": "01", "sucursal": "001", "moneda": "USD",
                    "periodo": { "anio": 2026, "mes": 5, "fechaCorte": "2026-05-19" },
                    "rangoCuentas": { "desde": "11000000", "hasta": "11999999" } },
      "cuentas": [],
      "controlTotales": { "totalCuentasProcesadas": 0, "totalCuentasConciliadas": 0, "totalCuentasConDiferencia": 0,
                          "sumatoriaSaldoFinalFuente": 0, "sumatoriaSaldoFinalConciliado": 0, "sumatoriaDiferenciaNeta": 0 },
      "incidentes": []
    }
    """;

    [Fact]
    public void Execute_JsonValidoYValidadorOk_RetornaSuccess()
    {
        _validatorMock.Setup(v => v.Validate(It.IsAny<string>())).Returns(ValidationResult.Success());
        _sessionMock.Setup(s => s.Cargar(It.IsAny<ConciliacionJson>(), It.IsAny<string>()));

        var resultado = CreateSut().Execute(JsonValido, "session1");

        resultado.IsSuccess.Should().BeTrue();
        resultado.IdEjecucion.Should().Be("TEST-001");
        _sessionMock.Verify(s => s.Cargar(It.IsAny<ConciliacionJson>(), "session1"), Times.Once);
    }

    [Fact]
    public void Execute_ValidadorFalla_RetornaFailureSinLlamarSession()
    {
        _validatorMock.Setup(v => v.Validate(It.IsAny<string>()))
            .Returns(ValidationResult.Failure(["ERR-001: Campo faltante"]));

        var resultado = CreateSut().Execute(JsonValido, "session1");

        resultado.IsSuccess.Should().BeFalse();
        resultado.Errors.Should().Contain("ERR-001: Campo faltante");
        _sessionMock.Verify(s => s.Cargar(It.IsAny<ConciliacionJson>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_JsonMalformado_RetornaFailure()
    {
        _validatorMock.Setup(v => v.Validate(It.IsAny<string>())).Returns(ValidationResult.Success());

        var resultado = CreateSut().Execute("{invalid json !!!}", "session1");

        resultado.IsSuccess.Should().BeFalse();
        resultado.Errors.Should().NotBeEmpty();
    }
}
