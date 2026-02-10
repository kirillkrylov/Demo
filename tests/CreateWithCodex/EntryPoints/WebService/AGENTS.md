## WebService tests

Skill trigger:
- Always use `$creatio-config-webservice` when creating, updating, or reviewing files in:
  - `packages/<PACKAGE_NAME>/src/cs/EntryPoints/WebService`
  - `packages/<PACKAGE_NAME>/Files/src/cs/EntryPoints/WebService`
  - `tests/<PACKAGE_NAME>/EntryPoints/WebService`
- Treat this as mandatory for any new endpoint, endpoint refactor, or endpoint test change.

These tests validate entry point behavior, not business logic. Keep them fast and deterministic.

Guidelines:
- Use `BaseMarketplaceTestFixture` and `MockSettings(RequireMock.All)` for service tests.
- Stub `HttpContext` via `NSubstitute` and inject `HttpContextAccessor` into the service.
- Use a `MemoryStream` for `Response.OutputStream` and rewind before reading.
- Assert both `StatusCode` and response content (string or JSON) for each method.
- Add error-path tests when a handler returns `ErrorOr` errors and verify HTTP status mapping.
- All tests must include a `[Description("...")]` attribute explaining intent.
- Do not call the network or real Creatio services.

Fixture setup example:
```csharp
[MockSettings(RequireMock.All)]
[TestFixture(Category = "PreCommit")]
public class <ServiceName>TestFixture : BaseMarketplaceTestFixture{
	private readonly HttpContext _context = Substitute.For<HttpContext>();
	private IHttpContextAccessor _httpContextAccessor;
	private System.IO.MemoryStream _outputStream;

	protected override void SetUp() {
		base.SetUp();
		_outputStream = new System.IO.MemoryStream();
		_context.Response.OutputStream.Returns(_outputStream);
		_httpContextAccessor = CustomSetupHttpContextAccessor(_context, UserConnection);
	}

	protected override void TearDown() {
		base.TearDown();
		_outputStream.Dispose();
	}
}
```

Status code assertion example:
```csharp
[Description("Returns No Content for a successful void response")]
SampleService sut = new SampleService() { HttpContextAccessor = _httpContextAccessor };
sut.GetNoContent();
_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(204,
	"because the entry point should return No Content for a successful void response");
```

JSON response assertion example:
```csharp
[Description("Returns OK and a serialized DTO payload")]
SampleService sut = new SampleService() { HttpContextAccessor = _httpContextAccessor };
sut.GetPayload();

HttpResponse responseInstance = _httpContextAccessor.GetInstance().Response;
responseInstance.StatusCode.Should().Be(200,
	"because the entry point should return OK when a payload is produced");

using (var reader = new System.IO.StreamReader(responseInstance.OutputStream)) {
	reader.BaseStream.Seek(0, System.IO.SeekOrigin.Begin);
	var result = reader.ReadToEnd();
	result.Should().Be("{\"text\":\"Hello World\"}",
		"because the response payload should match the serialized DTO");
}
```
