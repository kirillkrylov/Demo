using CreateWithCodexApp.Application.Calculations;
using ErrorOr;
using FluentAssertions;
using NUnit.Framework;

namespace CreateWithCodex.Tests.Application.Calculations {

	[TestFixture(Category = "PreCommit")]
	public class CalculatorHandlerTestFixture {

		[Test]
		[Description("Adds two numbers and returns a successful result")]
		public void Add_ReturnsSum() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<decimal> result = handler.Calculate(CalculationOperation.Add, 10m, 5m);

			// Assert
			result.IsError.Should().BeFalse("because add should succeed for valid inputs");
			result.Value.Should().Be(15m, "because 10 plus 5 equals 15");
		}

		[Test]
		[Description("Subtracts two numbers and returns a successful result")]
		public void Subtract_ReturnsDifference() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<decimal> result = handler.Calculate(CalculationOperation.Subtract, 10m, 3m);

			// Assert
			result.IsError.Should().BeFalse("because subtract should succeed for valid inputs");
			result.Value.Should().Be(7m, "because 10 minus 3 equals 7");
		}

		[Test]
		[Description("Multiplies two numbers and returns a successful result")]
		public void Multiply_ReturnsProduct() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<decimal> result = handler.Calculate(CalculationOperation.Multiply, 6m, 7m);

			// Assert
			result.IsError.Should().BeFalse("because multiply should succeed for valid inputs");
			result.Value.Should().Be(42m, "because 6 times 7 equals 42");
		}

		[Test]
		[Description("Divides two numbers and returns a successful result")]
		public void Divide_ReturnsQuotient() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<decimal> result = handler.Calculate(CalculationOperation.Divide, 20m, 4m);

			// Assert
			result.IsError.Should().BeFalse("because division should succeed when the divisor is not zero");
			result.Value.Should().Be(5m, "because 20 divided by 4 equals 5");
		}

		[Test]
		[Description("Returns a validation error when dividing by zero")]
		public void Divide_ReturnsValidationErrorWhenDividingByZero() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<decimal> result = handler.Calculate(CalculationOperation.Divide, 10m, 0m);

			// Assert
			result.IsError.Should().BeTrue("because divide by zero is not allowed");
			result.Errors.Count.Should().Be(1, "because a single validation error should be returned");
			Error error = result.Errors[0];
			error.Type.Should().Be(ErrorType.Validation, "because divide by zero is a validation error");
			error.Code.Should().Be("Calculator.DivideByZero",
				"because the error code should identify the divide-by-zero condition");
			error.Description.Should().Be("Cannot divide by zero.",
				"because the error message should explain the failure");
		}

		[Test]
		[Description("Calculates monthly mortgage payment for valid input")]
		public void CalculateMortgagePayment_ReturnsExpectedMonthlyPayment() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<MortgagePaymentQuote> result = handler.CalculateMortgagePayment(300000m, 5m, 25, "monthly");

			// Assert
			result.IsError.Should().BeFalse("because all mortgage inputs are valid");
			result.Value.PaymentAmount.Should().BeApproximately(1753.77m, 0.01m,
				"because payment should follow the amortized-loan formula");
			result.Value.PaymentFrequency.Should().Be("monthly",
				"because the response should preserve normalized payment frequency");
			result.Value.PaymentsPerYear.Should().Be(12, "because monthly payments have 12 periods per year");
		}

		[Test]
		[Description("Returns principal divided by periods when annual interest rate is zero")]
		public void CalculateMortgagePayment_ZeroInterest_ReturnsLinearPayment() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<MortgagePaymentQuote> result = handler.CalculateMortgagePayment(120000m, 0m, 10, "monthly");

			// Assert
			result.IsError.Should().BeFalse("because zero interest is a valid input");
			result.Value.PaymentAmount.Should().Be(1000m, "because 120000 over 120 months is 1000 per period");
		}

		[Test]
		[Description("Returns validation error when payment frequency is not supported")]
		public void CalculateMortgagePayment_InvalidPaymentFrequency_ReturnsValidationError() {
			// Arrange
			CalculatorHandler handler = new CalculatorHandler();

			// Act
			ErrorOr<MortgagePaymentQuote> result = handler.CalculateMortgagePayment(300000m, 5m, 25, "daily");

			// Assert
			result.IsError.Should().BeTrue("because only supported payment frequencies are accepted");
			result.Errors.Count.Should().Be(1, "because a single validation error should be returned");
			Error error = result.Errors[0];
			error.Type.Should().Be(ErrorType.Validation, "because input validation should return validation errors");
			error.Code.Should().Be("Mortgage.InvalidPaymentFrequency",
				"because the error code should identify unsupported payment frequency");
		}
	}
}
