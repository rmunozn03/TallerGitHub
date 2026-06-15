# Dashboard de Conciliación GLBLN — Sistemas Abiertos

Solución web para visualización del JSON de conciliación contable generado por IBM i (proceso GLBLN).

## Arquitectura

```
┌─────────────────────────────────────────────────────────────┐
│  Angular 17 Frontend                                         │
│  login → upload JSON → dashboard (KPIs + gráficas + tabla)  │
└────────────────────┬────────────────────────────────────────┘
                     │ HTTPS / JWT Bearer
┌────────────────────▼────────────────────────────────────────┐
│  ASP.NET Core 8 WebAPI (Clean Architecture)                  │
│  ┌─────────────┐ ┌─────────────────┐ ┌────────────────────┐ │
│  │  Domain     │ │  Application    │ │  Infrastructure    │ │
│  │  Entities   │ │  Use Cases      │ │  JsonValidator     │ │
│  │  Contracts  │ │  DTOs           │ │  InMemorySession   │ │
│  └─────────────┘ └─────────────────┘ └────────────────────┘ │
│  IMemoryCache (sesión en memoria)    Serilog (JSON logs)     │
└─────────────────────────────────────────────────────────────┘
```

## Prerequisitos

- .NET 8 SDK
- Node.js 20 + npm 9+
- Angular CLI 17 (`npm install -g @angular/cli@17`)

## Setup y ejecución local

### Backend

```bash
cd backend/src/Conciliacion.WebAPI
dotnet run
# API disponible en https://localhost:7001
# Swagger en https://localhost:7001/swagger
```

Credenciales de desarrollo (definidas en `appsettings.Development.json`):
- Usuario: `admin` | Contraseña: `admin123` | Rol: administrador
- Usuario: `lector` | Contraseña: `lector123` | Rol: lectura

### Frontend

```bash
cd frontend
npm install
ng serve
# App en http://localhost:4200
```

## Pruebas

```bash
# Backend (xUnit)
cd backend
dotnet test --collect:"XPlat Code Coverage"

# Frontend (Karma)
cd frontend
ng test --watch=false --code-coverage
```

## Variables de entorno (producción)

| Variable | Descripción |
|---|---|
| `JWT_KEY` | Clave secreta para firma de tokens JWT (mínimo 32 caracteres) |
| `USUARIOS_JSON` | JSON con array de usuarios y hashes BCrypt |
| `ASPNETCORE_URLS` | URL de escucha del servidor (ej. `https://+:443`) |

## Flujo de uso

1. Login en `/login` con credenciales del sistema.
2. En `/upload`, arrastrar o seleccionar el archivo JSON de conciliación IBM i.
3. El sistema valida la estructura (campos obligatorios, consistencia de totales).
4. Al éxito, navegar a `/dashboard` para ver KPIs, gráficas, tabla y panel de detalle.
5. Usar filtros combinables para acotar la vista.
6. Hacer clic en una fila para abrir el detalle (saldos, partidas, incidentes, trazabilidad).
7. Exportar CSV desde el botón en la cabecera de la tabla.

## Catálogo de errores

| Código | Descripción | Acción |
|---|---|---|
| `ERR-JSON-000` | Archivo vacío o formato incorrecto | Verificar que sea un archivo .json válido |
| `ERR-JSON-001` | Estructura JSON inválida | Revisar campos obligatorios: metadata, ejecucion, contexto, cuentas, controlTotales, incidentes |
| `ERR-SES-001` | Sesión sin datos | Volver a `/upload` y cargar el JSON |
| `ERR-CTA-001` | Cuenta no encontrada | La cuenta no existe en el JSON cargado |
| `401 Unauthorized` | Token expirado o inválido | Re-autenticarse en `/login` |

## Estructura del proyecto

```
TallerGitHub/
├── backend/
│   ├── src/
│   │   ├── Conciliacion.Domain/          # Entidades y contratos
│   │   ├── Conciliacion.Application/     # Casos de uso y DTOs
│   │   ├── Conciliacion.Infrastructure/  # Validador JSON, sesión en memoria
│   │   └── Conciliacion.WebAPI/          # Controllers, JWT, Swagger
│   └── tests/
│       ├── Conciliacion.UnitTests/
│       └── Conciliacion.IntegrationTests/
├── frontend/
│   └── src/app/
│       ├── core/      # Auth, interceptor, dashboard store
│       ├── shared/    # ExportService
│       ├── models/    # Interfaces TypeScript del JSON
│       └── features/  # auth / upload / dashboard
├── .github/workflows/ # CI/CD GitHub Actions
└── docs/              # Arquitectura y manual de despliegue
```
