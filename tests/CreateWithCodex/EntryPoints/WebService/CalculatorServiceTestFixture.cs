using System;
using System.IO;
using AppHost = CreateWithCodexApp.CreateWithCodexApp;
using CreateWithCodexApp.Application.Calculations;
using CreateWithCodexApp.EntryPoints.WebService;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NUnit.Framework;
using Terrasoft.Configuration.Tests;
using Terrasoft.Web.Http.Abstractions;

namespace CreateWithCodex.Tests.EntryPoints.WebService {

	[MockSettings(RequireMock.All)]
	[TestFixture(Category = "PreCommit")]
	public class CalculatorServiceTestFixture : BaseMarketplaceTestFixture {

		private readonly HttpContext _context = Substitute.For<HttpContext>();
		private IHttpContextAccessor _httpContextAccessor;
		private MemoryStream _outputStream;

		protected override void SetUp() {
			base.SetUp();
			_outputStream = new MemoryStream();
			_context.Response.OutputStream.Returns(_outputStream);
			_httpContextAccessor = CustomSetupHttpContextAccessor(_context, UserConnection);
		}

		protected override void TearDown() {
			base.TearDown();
			_outputStream.Dispose();
		}

		[Test]
		[Description("Adds two numbers and returns OK with the result")]
		public void Add() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			CalculationResponse result = sut.Add(10m, 5m);

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(200,
				"because successful calculations should return OK");
			result.Result.Should().Be(15m, "because 10 plus 5 equals 15");
			result.Error.Should().BeEmpty("because no error is expected for a valid add operation");
			result.ErrorCode.Should().BeEmpty("because no error code is expected for a valid add operation");
		}

		[Test]
		[Description("Subtracts two numbers and returns OK with the result")]
		public void Subtract() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			CalculationResponse result = sut.Subtract(10m, 3m);

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(200,
				"because successful calculations should return OK");
			result.Result.Should().Be(7m, "because 10 minus 3 equals 7");
			result.Error.Should().BeEmpty("because no error is expected for a valid subtract operation");
			result.ErrorCode.Should().BeEmpty("because no error code is expected for a valid subtract operation");
		}

		[Test]
		[Description("Multiplies two numbers and returns OK with the result")]
		public void Multiply() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			CalculationResponse result = sut.Multiply(6m, 7m);

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(200,
				"because successful calculations should return OK");
			result.Result.Should().Be(42m, "because 6 times 7 equals 42");
			result.Error.Should().BeEmpty("because no error is expected for a valid multiply operation");
			result.ErrorCode.Should().BeEmpty("because no error code is expected for a valid multiply operation");
		}

		[Test]
		[Description("Divides two numbers and returns OK with the result")]
		public void Divide() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			CalculationResponse result = sut.Divide(20m, 4m);

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(200,
				"because successful calculations should return OK");
			result.Result.Should().Be(5m, "because 20 divided by 4 equals 5");
			result.Error.Should().BeEmpty("because no error is expected for a valid divide operation");
			result.ErrorCode.Should().BeEmpty("because no error code is expected for a valid divide operation");
		}

		[Test]
		[Description("Returns Bad Request and an error payload when dividing by zero")]
		public void DivideByZero() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			CalculationResponse result = sut.Divide(10m, 0m);

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(400,
				"because divide by zero is a validation error");
			result.Result.Should().Be(0m, "because no result is produced when division fails");
			result.Error.Should().Be("Cannot divide by zero.",
				"because the handler reports a divide-by-zero validation error");
			result.ErrorCode.Should().Be("Calculator.DivideByZero",
				"because the error code identifies the validation failure");
		}

		[Test]
		[Description("Calculates monthly mortgage payment and returns OK with the result")]
		public void CalculateMortgagePayment() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			MortgagePaymentResponse result = sut.CalculateMortgagePayment(300000m, 5m, 25, "monthly");

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(200,
				"because successful mortgage calculations should return OK");
			result.PaymentAmount.Should().BeApproximately(1753.77m, 0.01m,
				"because payment should follow the amortized-loan formula");
			result.PaymentFrequency.Should().Be("monthly",
				"because the response should contain selected payment frequency");
			result.PaymentsPerYear.Should().Be(12,
				"because monthly payments occur 12 times per year");
			result.Error.Should().BeEmpty("because no error is expected for valid mortgage inputs");
			result.ErrorCode.Should().BeEmpty("because no error code is expected for valid mortgage inputs");
		}

		[Test]
		[Description("Returns Bad Request and an error payload when amortization years are invalid")]
		public void CalculateMortgagePayment_InvalidAmortizationYears() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			MortgagePaymentResponse result = sut.CalculateMortgagePayment(300000m, 5m, 0, "monthly");

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(400,
				"because amortization years must be greater than zero");
			result.PaymentAmount.Should().Be(0m,
				"because no payment is produced when validation fails");
			result.Error.Should().Be("Amortization years must be greater than zero.",
				"because the handler reports a validation error for invalid amortization");
			result.ErrorCode.Should().Be("Mortgage.InvalidAmortizationYears",
				"because the error code identifies the validation failure");
		}

		[Test]
		[Description("Returns Bad Request and an error payload when payment frequency is unsupported")]
		public void CalculateMortgagePayment_InvalidPaymentFrequency() {
			// Arrange
			CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

			// Act
			MortgagePaymentResponse result = sut.CalculateMortgagePayment(300000m, 5m, 25, "daily");

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(400,
				"because unsupported payment frequency is a validation error");
			result.PaymentAmount.Should().Be(0m, "because no payment is produced when validation fails");
			result.ErrorCode.Should().Be("Mortgage.InvalidPaymentFrequency",
				"because the error code identifies unsupported payment frequency");
		}

		[Test]
		[Description("Validates request at entrypoint and returns before resolving handler for invalid arguments")]
		public void CalculateMortgagePayment_InvalidArguments_EarlyExitsBeforeHandlerResolution() {
			// Arrange
			AppHost.InjectedServices = new[] {
				new Func<IServiceCollection, IServiceCollection>(services => {
					services.AddScoped<CalculatorHandler>(_ => {
						throw new InvalidOperationException("Handler should not be resolved for invalid request.");
					});
					return services;
				})
			};
			AppHost.Instance.Reset();

			try {
				CalculatorService sut = new CalculatorService { HttpContextAccessor = _httpContextAccessor };

				// Act
				MortgagePaymentResponse result = sut.CalculateMortgagePayment(0m, 5m, 25, "monthly");

				// Assert
				_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(400,
					"because invalid principal should be rejected by entrypoint validation");
				result.ErrorCode.Should().Be("Mortgage.InvalidPrincipal",
					"because principal validation should fail before handler invocation");
			}
			finally {
				AppHost.InjectedServices = null;
				AppHost.Instance.Reset();
			}
		}
	}
}
