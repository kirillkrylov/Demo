# Workspace Diary

Purpose: capture durable decisions, discoveries, and patterns so future agents can execute faster with less rediscovery.

Usage rules:
- Read recent relevant entries before non-trivial work.
- Append new entries after non-trivial work.
- Keep entries short and concrete.
- Reference exact file paths when possible.

## Entries

## 2026-02-09 - Diary initialized
Context: Established a workspace-level diary policy for future agents.
Decision: Use `./.codex/workspace-diary.md` as the single canonical diary file.
Discovery: Path-level and root `AGENTS.md` can enforce repeatable agent behavior.
Files: AGENTS.md, .codex/workspace-diary.md
Impact: Reduces repeated discovery effort across sessions and agents.
## 2026-02-10 - Added mortgage payment endpoint
Context: Needed a Creatio endpoint to compute monthly mortgage payments from interest, compounding period, and amortization period.
Decision: Extended existing `CalculatorService` with `CalculateMortgagePayment(principal, annualInterestRate, compoundingPeriodsPerYear, amortizationYears)` and added application-layer calculation in `CalculatorHandler` using ErrorOr validation.
Discovery: Existing service/test infrastructure already maps ErrorOr validation to HTTP 400 and supports endpoint-level testing through `HttpContextAccessor` stubs.
Files: packages/CreateWithCodex/Files/src/cs/EntryPoints/WebService/CalculatorService.cs, packages/CreateWithCodex/Files/src/cs/Application/Calculations/CalculatorHandler.cs, tests/CreateWithCodex/EntryPoints/WebService/CalculatorServiceTestFixture.cs, tests/CreateWithCodex/Application/Calculations/CalculatorHandlerTestFixture.cs
Impact: Provides reusable monthly mortgage calculation endpoint with deterministic validation/error payloads and regression coverage.
## 2026-02-10 - Refactored mortgage endpoint to human-friendly frequency contract
Context: Endpoint required `compoundingPeriodsPerYear` while returning monthly payment, which was confusing for users.
Decision: Changed `CalculateMortgagePayment` contract to `principal, annualInterestRate, amortizationYears, paymentFrequency` and return `paymentAmount` + `paymentFrequency` + `paymentsPerYear`.
Discovery: Most user-friendly behavior is mapping payment frequency directly to periods/year (`yearly`, `quarterly`, `monthly`, `biweekly`, `weekly`) and using nominal annual rate divided by periods per year.
Files: packages/CreateWithCodex/Files/src/cs/Application/Calculations/CalculatorHandler.cs, packages/CreateWithCodex/Files/src/cs/EntryPoints/WebService/CalculatorService.cs, tests/CreateWithCodex/Application/Calculations/CalculatorHandlerTestFixture.cs, tests/CreateWithCodex/EntryPoints/WebService/CalculatorServiceTestFixture.cs
Impact: Endpoint now aligns input semantics with output cadence and avoids asking users for compounding details.
## 2026-02-10 - Switched mortgage validation to FluentValidation
Context: Needed mortgage input validation to use FluentValidation instead of manual checks in handler logic.
Decision: Added `MortgagePaymentRequestValidator : AbstractValidator<MortgagePaymentRequest>` and updated `CalculatorHandler` to validate request model and map validation errors to `Error.Validation` values.
Discovery: DI registration for `IValidator<MortgagePaymentRequest>` in `CreateWithCodexApp` keeps runtime/service behavior unchanged while enabling validator replacement in tests.
Files: packages/CreateWithCodex/Files/src/cs/Application/Calculations/CalculatorHandler.cs, packages/CreateWithCodex/Files/src/cs/CreateWithCodexApp.cs, packages/CreateWithCodex/Files/CreateWithCodex.csproj
Impact: Centralized declarative validation rules and removed hand-written field checks from mortgage payment flow.
## 2026-02-10 - Added dedicated validator unit tests for mortgage request
Context: Mortgage validation had been moved to FluentValidation but lacked direct tests for validator rules.
Decision: Added `MortgagePaymentRequestValidatorTestFixture` with focused tests for valid request and each invalid field/rule.
Discovery: Direct validator tests complement handler/service tests and make rule regressions easier to spot.
Files: tests/CreateWithCodex/Application/Calculations/MortgagePaymentRequestValidatorTestFixture.cs
Impact: Ensures FluentValidation contract is explicitly covered, not only indirectly through handler/service behavior.
## 2026-02-10 - Added entrypoint-level early validation for mortgage endpoint
Context: Endpoint validation happened only in handler; user requested early argument validation at entrypoint to avoid heavy handler resolution for invalid requests.
Decision: `CalculatorService.CalculateMortgagePayment` now validates request with `MortgagePaymentRequestValidator` before creating DI scope/handler.
Discovery: Added a regression test that injects a handler throwing on resolution and confirms invalid request returns 400 without invoking handler.
Files: packages/CreateWithCodex/Files/src/cs/EntryPoints/WebService/CalculatorService.cs, tests/CreateWithCodex/EntryPoints/WebService/CalculatorServiceTestFixture.cs
Impact: Invalid mortgage requests now short-circuit at transport layer and avoid unnecessary handler work.
