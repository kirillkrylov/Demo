using ErrorOr;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CreateWithCodexApp.Application.Calculations {

	public class CalculatorHandler {

		private readonly IValidator<MortgagePaymentRequest> _mortgagePaymentRequestValidator;

		public CalculatorHandler(IValidator<MortgagePaymentRequest> mortgagePaymentRequestValidator = null) {
			_mortgagePaymentRequestValidator =
				mortgagePaymentRequestValidator ?? new MortgagePaymentRequestValidator();
		}

		public ErrorOr<decimal> Calculate(CalculationOperation operation, decimal left, decimal right) {
			switch (operation) {
				case CalculationOperation.Add:
					return left + right;
				case CalculationOperation.Subtract:
					return left - right;
				case CalculationOperation.Multiply:
					return left * right;
				case CalculationOperation.Divide:
					return Divide(left, right);
				default:
					return Error.Unexpected("Calculator.UnsupportedOperation",
						"Calculator operation is not supported.");
			}
		}

		private static ErrorOr<decimal> Divide(decimal left, decimal right) {
			if (right == 0m) {
				return Error.Validation("Calculator.DivideByZero", "Cannot divide by zero.");
			}

			return left / right;
		}

		public ErrorOr<MortgagePaymentQuote> CalculateMortgagePayment(decimal principal, decimal annualInterestRate,
			int amortizationYears, string paymentFrequency) {
			var request = new MortgagePaymentRequest {
				Principal = principal,
				AnnualInterestRate = annualInterestRate,
				AmortizationYears = amortizationYears,
				PaymentFrequency = paymentFrequency
			};

			FluentValidation.Results.ValidationResult validationResult =
				_mortgagePaymentRequestValidator.Validate(request);
			if (!validationResult.IsValid) {
				List<Error> errors = validationResult.Errors
					.Select(validationError => Error.Validation(validationError.ErrorCode, validationError.ErrorMessage))
					.ToList();
				return errors;
			}

			string normalizedPaymentFrequency = NormalizeFrequency(request.PaymentFrequency);
			int paymentsPerYear = ResolvePaymentsPerYear(normalizedPaymentFrequency);
			if (paymentsPerYear <= 0) {
				return Error.Unexpected("Mortgage.UnsupportedPaymentFrequency",
					"Payment frequency is not supported.");
			}

			int totalPayments = amortizationYears * paymentsPerYear;
			if (totalPayments <= 0) {
				return Error.Validation("Mortgage.InvalidAmortizationYears",
					"Amortization years must be greater than zero.");
			}

			double principalValue = Convert.ToDouble(principal);
			double annualRate = Convert.ToDouble(annualInterestRate) / 100d;
			double paymentRate = annualRate / paymentsPerYear;

			if (paymentRate == 0d) {
				return new MortgagePaymentQuote {
					PaymentAmount = principal / totalPayments,
					PaymentFrequency = normalizedPaymentFrequency,
					PaymentsPerYear = paymentsPerYear
				};
			}

			double numerator = principalValue * paymentRate;
			double denominator = 1d - Math.Pow(1d + paymentRate, -totalPayments);
			double paymentAmount = numerator / denominator;
			return new MortgagePaymentQuote {
				PaymentAmount = Convert.ToDecimal(paymentAmount),
				PaymentFrequency = normalizedPaymentFrequency,
				PaymentsPerYear = paymentsPerYear
			};
		}

		private static int ResolvePaymentsPerYear(string paymentFrequency) {
			switch (paymentFrequency) {
				case "yearly":
					return 1;
				case "quarterly":
					return 4;
				case "monthly":
					return 12;
				case "biweekly":
					return 26;
				case "weekly":
					return 52;
				default:
					return 0;
			}
		}

		private static string NormalizeFrequency(string paymentFrequency) {
			return string.IsNullOrWhiteSpace(paymentFrequency)
				? string.Empty
				: paymentFrequency.Trim().ToLowerInvariant();
		}
	}

	public class MortgagePaymentRequest {
		public decimal Principal { get; set; }
		public decimal AnnualInterestRate { get; set; }
		public int AmortizationYears { get; set; }
		public string PaymentFrequency { get; set; } = string.Empty;
	}

	public class MortgagePaymentRequestValidator : AbstractValidator<MortgagePaymentRequest> {

		public MortgagePaymentRequestValidator() {
			RuleFor(request => request.Principal)
				.GreaterThan(0m)
				.WithErrorCode("Mortgage.InvalidPrincipal")
				.WithMessage("Principal must be greater than zero.");

			RuleFor(request => request.AnnualInterestRate)
				.GreaterThanOrEqualTo(0m)
				.WithErrorCode("Mortgage.InvalidAnnualInterestRate")
				.WithMessage("Annual interest rate cannot be negative.");

			RuleFor(request => request.AmortizationYears)
				.GreaterThan(0)
				.WithErrorCode("Mortgage.InvalidAmortizationYears")
				.WithMessage("Amortization years must be greater than zero.");

			RuleFor(request => request.PaymentFrequency)
				.Must(BeSupportedPaymentFrequency)
				.WithErrorCode("Mortgage.InvalidPaymentFrequency")
				.WithMessage("Payment frequency must be one of: yearly, quarterly, monthly, biweekly, weekly.");
		}

		private static bool BeSupportedPaymentFrequency(string paymentFrequency) {
			string normalizedPaymentFrequency = string.IsNullOrWhiteSpace(paymentFrequency)
				? string.Empty
				: paymentFrequency.Trim().ToLowerInvariant();
			return normalizedPaymentFrequency == "yearly"
				|| normalizedPaymentFrequency == "quarterly"
				|| normalizedPaymentFrequency == "monthly"
				|| normalizedPaymentFrequency == "biweekly"
				|| normalizedPaymentFrequency == "weekly";
		}
	}

	public class MortgagePaymentQuote {
		public decimal PaymentAmount { get; set; }
		public string PaymentFrequency { get; set; } = string.Empty;
		public int PaymentsPerYear { get; set; }
	}

	public enum CalculationOperation {
		Add,
		Subtract,
		Multiply,
		Divide
	}
}
