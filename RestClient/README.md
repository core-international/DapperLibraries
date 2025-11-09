# RestClient

This project contains generated HTTP client code and a small test harness used to exercise the generated clients against local test servers.

## Contents

- Generated clients:
  - `RestNet6Client` (in `RestNet6` namespace) — NSwag-generated client that targets .NET 6-style code generation. It accepts a base URL and an `HttpClient` instance and exposes typed methods (for example `WeatherForecastAsync`).
  - `RestNet8Client` (in `RestNet8` namespace) — similarly generated client for newer runtimes.
- Test harness: `Program.cs` demonstrates how to exercise both clients by starting lightweight API fixtures and calling `WeatherForecastAsync`.
- OpenAPI spec: `OpenAPIs/RestNet6.v1.json` is used to generate the typed clients (NSwag).

## Key behavior and extension points

- The generated clients are produced by NSwag and include partial methods you can implement to customize behaviour:
  - `PrepareRequest(HttpClient, HttpRequestMessage, string|StringBuilder)` — modify request before sending (add headers, auth, etc.).
  - `ProcessResponse(HttpClient, HttpResponseMessage)` — inspect or log responses.
  - `UpdateJsonSerializerSettings(JsonSerializerSettings)` — tweak JSON (Newtonsoft) serialization settings.
- `ReadResponseAsString` flag: when set to `true` the client will read the full response body as a string before deserializing; useful for logging or diagnostics.
- The clients use `Newtonsoft.Json` for serialization and support JSON date formatting via generated converters.

## Usage

- Programmatic example (see `Program.cs`):

  ```csharp
  // Create HttpClient and generated client
  var httpClient = new HttpClient();
  var client = new RestNet6.RestNet6Client("http://localhost:5002/", httpClient);
  var forecasts = await client.WeatherForecastAsync();
  ```

- For `RestNet8Client` the constructor accepts an `HttpClient` and uses its `BaseAddress` if set.

## Running the demo

- The `Program.Main` in this project starts local API fixtures (`Rest6ApiFixture` and `Rest8ApiFixture`) and performs a simple request to validate responses. Use this for quick manual checks.

## Notes

- The generated code is intended to be regenerated from the OpenAPI/NSwag description when the API changes. Keep `OpenAPIs/RestNet6.v1.json` in sync with the service contract.
- The client code is safe to use in DI scenarios; inject a shared `HttpClient` instance to avoid socket exhaustion.
- The generated `ApiException` type contains response information for non-success status codes and can be used to diagnose server errors.

## Tests

- The test suite under `DapperLibrary.Tests.RestClient` contains fixtures and tests that exercise the generated clients (`Rest6ApiFixture`, `Rest8ApiFixture`, etc.). Refer to those tests for usage patterns and more examples.

## License / Contributing

See repository root for license and contribution guidelines.