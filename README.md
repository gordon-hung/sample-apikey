# sample-apikey

[![Build & Test](https://github.com/gordon-hung/sample-apikey/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-apikey/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-apikey) [![codecov](https://codecov.io/gh/gordon-hung/sample-apikey/graph/badge.svg?token=UCJmfOS6nI)](https://codecov.io/gh/gordon-hung/sample-apikey) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-apikey&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-apikey) [![OSV-Scanner](https://github.com/gordon-hung/sample-apikey/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-apikey/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A layered ASP.NET Core Web API that demonstrates **API key authorization**. Key validation, authorization logic and configuration are kept separate, which makes the solution easy to extend and test. The API key is sent in an HTTP header and validated by a custom authorization handler.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- ASP.NET Core authorization (custom `IAuthorizationHandler` and requirement)
- MediatR 12
- OpenTelemetry (OTLP, Prometheus) and `prometheus-net`
- Swagger UI with an `ApiKey` security scheme
- xUnit, NSubstitute and `Microsoft.AspNetCore.Mvc.Testing`

## Project structure

| Project | Responsibility |
|---|---|
| `SampleApiKey.Core` | Core interfaces and entities, e.g. `IApiKeyRepository` and `ApiKeyEntity` (`Code`, `Name`, `Description`, `Secret`). |
| `SampleApiKey.Application` | MediatR requests and handlers (weather forecast query stream). |
| `SampleApiKey.Infrastructure` | API key implementation and authorization: `ApiKeyRepository` validates keys against `ApiKeyOptions`; `ApiKeyAuthorizationHandler` reads the key from the HTTP header; `ApiKeyRequirement` marks the requirement. |
| `SampleApiKey.SharedKernel` | Shared constants such as `HttpHeaderConsts.ApiKeyHeaderName` (`X-API-KEY`). |
| `SampleApiKey.WebApi` | Web API entry point: registers authorization services and middleware, and protects controllers. |
| `tests/*` | Unit and integration tests for the authorization flow and key validation. |

## How API key authorization works

1. **Configure keys** - add one or more `ApiKeyEntity` items to `ApiKeyOptions:ApiKeys` in `appsettings.json` (or in code).
2. **Send the key** - the client adds the `X-API-KEY` header (case-insensitive, e.g. `X-Api-Key`) to the request.
3. **Authorize** - `ApiKeyAuthorizationHandler` reads the header and calls `IApiKeyRepository.ValidationAsync`. A known key succeeds; otherwise the request is rejected with `401 Unauthorized`.
4. **Test** - the test projects cover a valid key, a missing key and an invalid key.

```csharp
// Read the header
if (httpContext.Request.Headers.TryGetValue(HttpHeaderConsts.ApiKeyHeaderName, out var extractedApiKey))
{
    if (await apiKeyRepository.ValidationAsync(extractedApiKey!))
    {
        context.Succeed(requirement);
    }
}
```

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/SampleApiKey.WebApi
```

Open Swagger UI, click **Authorize**, enter a key from `ApiKeyOptions:ApiKeys`, then call `GET /api/WeatherForecast`. Prometheus metrics are exposed at `/metrics`.

See `Program.cs` in the WebApi project for the full registration of the authorization services.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
