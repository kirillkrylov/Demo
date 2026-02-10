using CreateWithCodexApp.Application.Calculations;
using FluentAssertions;
using FluentValidation.Results;
using NUnit.Framework;

namespace CreateWithCodex.Tests.Application.Calculations {

	[TestFixture(Category = "PreCommit")]
	public class MortgagePaymentRequestValidatorTestFixture {

		[Test]
		[Description("Returns valid result for a correct mortgage payment request")]
		public void Validate_ReturnsValidResult_ForValidRequest() {
			// Arrange
			var validator = new MortgagePaymentRequestValidator();
			var request = new MortgagePaymentRequest {
				Principal = 300000m,
				AnnualInterestRate = 5m,
				AmortizationYears = 25,
				PaymentFrequency = "monthly"
			};

			// Act
			ValidationResult result = validator.Validate(request);

			// Assert
			result.IsValid.Should().BeTrue("because all request values are valid");
		}

		[Test]
		[Description("Returns invalid principal error when principal is not greater than zero")]
		public void Validate_ReturnsInvalidPrincipalError() {
			// Arrange
			var validator = new MortgagePaymentRequestValidator();
			var request = new MortgagePaymentRequest {
				Principal = 0m,
				AnnualInterestRate = 5m,
				AmortizationYears = 25,
				PaymentFrequency = "monthly"
			};

			// Act
			ValidationResult result = validator.Validate(request);

			// Assert
			result.IsValid.Should().BeFalse("because principal must be greater than zero");
			result.Errors.Should().ContainSingle(error => error.ErrorCode == "Mortgage.InvalidPrincipal");
		}

		[Test]
		[Description("Returns invalid annual interest rate error when annual rate is negative")]
		public void Validate_ReturnsInvalidAnnualInterestRateError() {
			// Arrange
			var validator = new MortgagePaymentRequestValidator();
			var request = new MortgagePaymentRequest {
				Principal = 300000m,
				AnnualInterestRate = -1m,
				AmortizationYears = 25,
				PaymentFrequency = "monthly"
			};

			// Act
			ValidationResult result = validator.Validate(request);

			// Assert
			result.IsValid.Should().BeFalse("because annual interest rate cannot be negative");
			result.Errors.Should().ContainSingle(error => error.ErrorCode == "Mortgage.InvalidAnnualInterestRate");
		}

		[Test]
		[Description("Returns invalid amortization years error when amortization years are not greater than zero")]
		public void Validate_ReturnsInvalidAmortizationYearsError() {
			// Arrange
			var validator = new MortgagePaymentRequestValidator();
			var request = new MortgagePaymentRequest {
				Principal = 300000m,
				AnnualInterestRate = 5m,
				AmortizationYears = 0,
				PaymentFrequency = "monthly"
			};

			// Act
			ValidationResult result = validator.Validate(request);

			// Assert
			result.IsValid.Should().BeFalse("because amortization years must be greater than zero");
			result.Errors.Should().ContainSingle(error => error.ErrorCode == "Mortgage.InvalidAmortizationYears");
		}

		[Test]
		[Description("Returns invalid payment frequency error when payment frequency is unsupported")]
		public void Validate_ReturnsInvalidPaymentFrequencyError() {
			// Arrange
			var validator = new MortgagePaymentRequestValidator();
			var request = new MortgagePaymentRequest {
				Principal = 300000m,
				AnnualInterestRate = 5m,
				AmortizationYears = 25,
				PaymentFrequency = "daily"
			};

			// Act
			ValidationResult result = validator.Validate(request);

			// Assert
			result.IsValid.Should().BeFalse("because daily is not a supported payment frequency");
			result.Errors.Should().ContainSingle(error => error.ErrorCode == "Mortgage.InvalidPaymentFrequency");
		}
	}
}
