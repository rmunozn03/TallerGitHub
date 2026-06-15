# Arquitectura — Dashboard Conciliación GLBLN

## Principios aplicados

- **Clean Architecture**: las dependencias apuntan siempre hacia adentro (Domain ← Application ← Infrastructure ← WebAPI).
- **SOLID**: un caso de uso por responsabilidad; interfaces explícitas (`IConciliacionSession`, `IJsonValidator`).
- **DRY**: lógica de filtrado centralizada en `ObtenerCuentasUseCase`; exportación encapsulada en `ExportService`.
- **KISS / YAGNI**: sin base de datos (sesión en memoria); sin estado global complejo.

## Capas del backend

```
Conciliacion.Domain
  └─ Entities/: ConciliacionJson, Cuenta, PartidaConciliatoria, Incidente, ControlTotales
  └─ (Sin dependencias externas)

Conciliacion.Application
  └─ Interfaces/: IConciliacionSession, IJsonValidator, ValidationResult
  └─ DTOs/: DashboardDto, CuentaResumenDto, CuentaDetalleDto, PagedResult<T>
  └─ UseCases/: CargarConciliacionUseCase, ObtenerDashboardUseCase,
                ObtenerCuentasUseCase, ObtenerDetalleCuentaUseCase
  └─ Depende solo de: Domain

Conciliacion.Infrastructure
  └─ Validation/: JsonSchemaValidator (implementa IJsonValidator)
  └─ Session/: InMemoryConciliacionSession (implementa IConciliacionSession)
  └─ Depende de: Application, Domain, Microsoft.Extensions.Caching.Memory

Conciliacion.WebAPI
  └─ Controllers/: AuthController, ConciliacionController
  └─ Program.cs: DI, JWT, Swagger, Serilog, CORS
  └─ Depende de: Application, Infrastructure
```

## Flujo de datos (upload)

```
Usuario sube archivo JSON
    │
    ▼
ConciliacionController.Cargar()
    │  valida formato y tamaño
    ▼
CargarConciliacionUseCase
    ├─ IJsonValidator.Validate() ─ JsonSchemaValidator
    │     comprueba campos obligatorios y consistencia de totales
    └─ IConciliacionSession.Cargar() ─ InMemoryConciliacionSession
          almacena en IMemoryCache (clave: sub del JWT, TTL 8h)
```

## Flujo de datos (dashboard)

```
GET /api/conciliacion/dashboard
    │
    ▼
ObtenerDashboardUseCase
    └─ IConciliacionSession.Obtener() → ConciliacionJson
    └─ Mapea controlTotales → KpiDto
    └─ Retorna DashboardDto

GET /api/conciliacion/cuentas?estado=PARCIAL&page=1&pageSize=20
    │
    ▼
ObtenerCuentasUseCase
    └─ Filtra cuentas[] en memoria
    └─ Ordena por diferencia absoluta descendente
    └─ Pagina y retorna PagedResult<CuentaResumenDto>
```

## Seguridad

- Autenticación: JWT Bearer (8h de vigencia).
- Roles: `administrador` y `lectura` (extensible).
- Secretos: `JWT_KEY` en variable de entorno, nunca en código.
- Contraseñas: hash BCrypt almacenado en config, no en texto plano.
- HTTPS obligatorio (`UseHttpsRedirection`).
- CORS: solo permite el origen configurado (`AllowedOrigins`).
- Validación estricta de entrada en todos los endpoints.

## Frontend

```
AppComponent (RouterOutlet)
    ├─ /login → LoginComponent
    ├─ /upload → UploadComponent (authGuard)
    └─ /dashboard → DashboardComponent (authGuard)
                        ├─ Toolbar (header sticky)
                        ├─ FiltrosBar
                        ├─ KPI Cards (x4)
                        ├─ Gráficas Chart.js (pie / bar / compare)
                        ├─ TablaCuentas (mat-table + paginator)
                        └─ DetalleCuenta (panel lateral, mat-tab-group)
```

Estado centralizado: `DashboardStore` emite `BehaviorSubject<FiltrosCuentas>`;
`DashboardComponent` suscribe y llama al API en cada cambio.
