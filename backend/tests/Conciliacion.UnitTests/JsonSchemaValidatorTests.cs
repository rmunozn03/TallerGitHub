using Conciliacion.Infrastructure.Validation;
using FluentAssertions;

namespace Conciliacion.UnitTests;

public class JsonSchemaValidatorTests
{
    private readonly JsonSchemaValidator _sut = new();

    private const string JsonValido = """
    {
      "metadata": { "versionEstructura": "1.0.0", "sistemaOrigen": "IBS", "proceso": "CONC", "ambiente": "QA", "charset": "UTF-8" },
      "ejecucion": { "idEjecucion": "001", "fechaProceso": "2026-05-19", "fechaHoraInicio": "2026-05-19T10:00:00",
                     "fechaHoraFin": "2026-05-19T10:05:00", "usuario": "USR1", "programa": "GLRPT001",
                     "libreria": "TALLERLIB", "estadoEjecucion": "FINALIZADO" },
      "contexto": { "banco": "01", "sucursal": "001", "moneda": "USD",
                    "periodo": { "anio": 2026, "mes": 5, "fechaCorte": "2026-05-19" },
                    "rangoCuentas": { "desde": "11000000", "hasta": "11999999" } },
      "cuentas": [
        { "cuentaMayor": { "codigoBanco": "01", "codigoSucursal": "001", "codigoMoneda": "USD",
                           "cuentaContable": "11010101", "descripcionCuenta": "CAJA", "naturaleza": "DEUDORA",
                           "nivelCuenta": 4, "centroCosto": "CC001" },
          "saldos": { "saldoInicial": 1000, "debitosPeriodo": 100, "creditosPeriodo": 50,
                      "saldoFinalCalculado": 1050, "saldoFinalFuente": 1050.50, "saldoFinalConciliado": 1050 },
          "resumenMovimientos": { "cantidadMovimientos": 5, "primerMovimiento": "2026-05-01", "ultimoMovimiento": "2026-05-19" },
          "partidasConciliatorias": [],
          "diferencias": { "diferenciaNeta": 0.50, "diferenciaAbsoluta": 0.50, "toleranciaPermitida": 1.0, "excedeTolerancia": false, "motivoPrincipal": "" },
          "estadoConciliacion": { "codigo": "PARCIAL", "descripcion": "Parcial", "severidad": "MEDIA", "requiereRevision": true },
          "trazabilidad": { "hashCuenta": "abc123", "registrosFuente": { "glbln": 1, "trans": 5, "trdsc": 2, "ttran": 3 } }
        }
      ],
      "controlTotales": { "totalCuentasProcesadas": 1, "totalCuentasConciliadas": 0, "totalCuentasConDiferencia": 1,
                          "sumatoriaSaldoFinalFuente": 1050.50, "sumatoriaSaldoFinalConciliado": 1050, "sumatoriaDiferenciaNeta": 0.50 },
      "incidentes": []
    }
    """;

    [Fact]
    public void Validate_JsonValido_RetornaSuccess()
    {
        var resultado = _sut.Validate(JsonValido);
        resultado.IsValid.Should().BeTrue();
        resultado.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_JsonVacio_RetornaError()
    {
        var resultado = _sut.Validate(string.Empty);
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_JsonMalformado_RetornaError()
    {
        var resultado = _sut.Validate("{campo: valor}");
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.Contains("JSON malformado"));
    }

    [Fact]
    public void Validate_FaltaCampoMetadata_RetornaError()
    {
        var json = JsonValido.Replace("\"metadata\"", "\"meta\"");
        var resultado = _sut.Validate(json);
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.Contains("metadata"));
    }

    [Fact]
    public void Validate_FaltaCampoEjecucion_RetornaError()
    {
        var json = JsonValido.Replace("\"ejecucion\"", "\"exec\"");
        var resultado = _sut.Validate(json);
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.Contains("ejecucion"));
    }

    [Fact]
    public void Validate_InconsistenciaTotalCuentas_RetornaError()
    {
        var json = JsonValido.Replace("\"totalCuentasProcesadas\": 1", "\"totalCuentasProcesadas\": 99");
        var resultado = _sut.Validate(json);
        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.Contains("Inconsistencia"));
    }
}
