# ai-project

Repositorio de la **demo-app "Store"**: una solución .NET 10 de ejemplo con una API mínima de ASP.NET Core, un frontend Blazor, orquestación con .NET Aspire y un proyecto de pruebas xUnit.

> Estado actual: es un **esqueleto** generado a partir de las plantillas estándar de .NET. Todavía no tiene lógica de tienda; los proyectos exponen el contenido de ejemplo de las plantillas (pronóstico del tiempo, contador) y aún no están conectados entre sí.

## Estructura

```
demo-app/
├── Store.slnx                      # Solución (formato .slnx)
├── src/
│   ├── Store.Api/                  # API mínima ASP.NET Core + OpenAPI
│   ├── Store.Web/                  # Frontend Blazor Web App (Interactive Server)
│   ├── Store.AppHost/              # Host de orquestación .NET Aspire
│   └── Store.ServiceDefaults/      # Configuración compartida de Aspire (OpenTelemetry, health checks, resiliencia, service discovery)
└── tests/
    └── Store.Api.Tests/            # Pruebas xUnit para Store.Api
```

### Proyectos

| Proyecto | Tipo | Qué contiene hoy |
| --- | --- | --- |
| `Store.Api` | ASP.NET Core Minimal API | `GET /weatherforecast` (datos aleatorios de ejemplo, con caché de salida de 60 s). En entorno Development publica el documento OpenAPI en `/openapi/v1.json`. |
| `Store.Web` | Blazor Web App (render interactivo en servidor) | Páginas `/` (Home), `/counter` (Counter) y `/weather` (Weather, con datos generados localmente; no llama a la API). Usa Bootstrap. |
| `Store.AppHost` | .NET Aspire AppHost (`Aspire.Hosting.AppHost` 17.0.1) | Arranca el dashboard de Aspire. Aún no registra `Store.Api` ni `Store.Web` como recursos. |
| `Store.ServiceDefaults` | Librería compartida de Aspire | Extensiones `AddServiceDefaults()` y `MapDefaultEndpoints()` (`/health`, `/alive`, OpenTelemetry, resiliencia HTTP). Aún no está referenciada por ningún proyecto. |
| `Store.Api.Tests` | xUnit | Pruebas de integración (`WebApplicationFactory`) de la caché de `/weatherforecast`. |

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download) (todos los proyectos usan `net10.0`).
- Opcional: la CLI de Aspire (`aspire`) para ejecutar el AppHost; también puede ejecutarse con `dotnet run`.

## Cómo compilar y ejecutar

Todos los comandos se ejecutan desde la carpeta `demo-app/`.

```bash
cd demo-app

# Restaurar y compilar toda la solución
dotnet build Store.slnx

# Ejecutar las pruebas
dotnet test Store.slnx
```

### Ejecutar cada proyecto

```bash
# API  -> http://localhost:5220 (perfil https: https://localhost:7016)
dotnet run --project src/Store.Api

# Web  -> http://localhost:5072 (perfil https: https://localhost:7284)
dotnet run --project src/Store.Web

# Aspire AppHost / dashboard -> https://localhost:17008 (perfil http: http://localhost:15198)
dotnet run --project src/Store.AppHost
```

Los puertos vienen de los `Properties/launchSettings.json` de cada proyecto. Por defecto `dotnet run` usa el primer perfil (`http` para API y Web, `https` para el AppHost); usa `--launch-profile https` o `--launch-profile http` para elegir otro.

### Probar la API

El archivo `src/Store.Api/Store.Api.http` sirve para lanzar peticiones desde Visual Studio / VS Code / Rider. También con curl:

```bash
curl http://localhost:5220/weatherforecast
curl http://localhost:5220/openapi/v1.json
```

### Caché de la API

`Store.Api` usa el *output caching* integrado de ASP.NET Core (en memoria, por instancia):

- `GET /weatherforecast` se cachea 60 s; las respuestas servidas desde caché incluyen la cabecera `Age`.
- Las duraciones se configuran en `appsettings.json`, sección `OutputCache` (`DefaultExpirationSeconds`, `WeatherExpirationSeconds`).
- Solo en Development: `DELETE /weatherforecast/cache` invalida la caché del pronóstico.

```bash
curl -i http://localhost:5220/weatherforecast            # segunda llamada -> cabecera Age
curl -X DELETE http://localhost:5220/weatherforecast/cache
```

## Próximos pasos

- Registrar `Store.Api` y `Store.Web` en `Store.AppHost` y referenciar `Store.ServiceDefaults` desde ambos.
- Sustituir el ejemplo del tiempo por los endpoints y páginas reales de la tienda.
- Hacer que `Store.Web` consuma `Store.Api` y ampliar las pruebas de `Store.Api.Tests`.
- Si la API escala a varias instancias, mover la caché a un store distribuido (p. ej. Redis vía Aspire).
