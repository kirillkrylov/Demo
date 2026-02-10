## Custom Configuration WebServices

Skill trigger:
- Always use `$creatio-config-webservice` when creating, updating, or reviewing files in:
  - `packages/<PACKAGE_NAME>/src/cs/EntryPoints/WebService`
  - `packages/<PACKAGE_NAME>/Files/src/cs/EntryPoints/WebService`
  - `tests/<PACKAGE_NAME>/EntryPoints/WebService`
- Treat this as mandatory for any new endpoint, endpoint refactor, or endpoint test change.

This folder contains custom configuration web services for Creatio CRM. Treat each service as an entry point only.

Endpoint format:
`http(s)://<creatioUrl>/rest/<ServiceName>/<MethodName>`
Example: `/rest/<ServiceName>/<MethodName>`

Responsibilities:
- Validate request data and permissions.
- Resolve and invoke application-layer handlers.
- Translate `ErrorOr` results into HTTP responses.
- Return a response payload when needed.

Authorization note:
- Authorization is handled by the main Creatio application. Unless otherwise stated, `/rest/<ServiceName>/<MethodName>` should not concern itself with auth.

Non negotiable:
- Never throw. Always return an error value using `ErrorOr`.

Implementation guidance:
- Use `HttpContextAccessor` from `BaseService` to access request/response.
- Keep business logic in the application layer; web service methods should be thin.
- Resolve handlers via `CreateWithCodexApp.Instance.CreateScope()` and `GetRequiredService<T>()`.
- For response DTOs, use `[DataContract]` and `[JsonPropertyName]` to keep JSON stable.
- For status codes, support both targets:
  - `NETSTANDARD2_0`: `HttpContextAccessor.GetInstance().Response.StatusCode`
  - Legacy: `WebOperationContext.Current.OutgoingResponse.StatusCode`

Minimal handler pattern:
```csharp
[OperationContract]
[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
	ResponseFormat = WebMessageFormat.Json)]
public ResponseDto DoWork(RequestDto request) {
	using (IServiceScope scope = CreateWithCodexApp.Instance.CreateScope()) {
		var handler = scope.ServiceProvider.GetRequiredService<DoWorkHandler>();
		ErrorOr<ResponseDto> result = handler.Execute(request);
		if (result.IsError) {
			SetStatusCodeFromError(result.Errors);
			return default;
		}
		return result.Value;
	}
}
```

Error mapping guidance:
- Validation -> 400
- Not found -> 404
- Unauthorized or forbidden -> 401/403
- Conflict -> 409
- Unexpected -> 500

Use embedded examples in `$creatio-config-webservice` skill; do not rely on repository-specific demo classes.
