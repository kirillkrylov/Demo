using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Text.Json.Serialization;
using System.Web.SessionState;
using CreateWithCodexApp.Application.Calculations;
using ErrorOr;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Terrasoft.Web.Common;
using Terrasoft.Web.Http.Abstractions;

namespace CreateWithCodexApp.EntryPoints.WebService {

	[ServiceContract]
	[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
	public class CalculatorService : BaseService, IReadOnlySessionState {
		#region Methods: Public

		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public CalculationResponse Add(decimal left, decimal right) {
			return ExecuteOperation(CalculationOperation.Add, left, right);
		}

		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public CalculationResponse Subtract(decimal left, decimal right) {
			return ExecuteOperation(CalculationOperation.Subtract, left, right);
		}

		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public CalculationResponse Multiply(decimal left, decimal right) {
			return ExecuteOperation(CalculationOperation.Multiply, left, right);
		}

		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public CalculationResponse Divide(decimal left, decimal right) {
			return ExecuteOperation(CalculationOperation.Divide, left, right);
		}

		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public MortgagePaymentResponse CalculateMortgagePayment(decimal principal, decimal annualInterestRate,
			int amortizationYears, string paymentFrequency) {
			var request = new MortgagePaymentRequest {
				Principal = principal,
				AnnualInterestRate = annualInterestRate,
				AmortizationYears = amortizationYears,
				PaymentFrequency = paymentFrequency
			};

			IReadOnlyList<Error> validationErrors = ValidateMortgageRequest(request);
			if (validationErrors.Count > 0) {
				SetStatusCode(MapStatusCode(validationErrors));
				return ToMortgageErrorResponse(validationErrors);
			}

			using (IServiceScope scope = CreateWithCodexApp.Instance.CreateScope()) {
				var handler = scope.ServiceProvider.GetRequiredService<CalculatorHandler>();
				ErrorOr<MortgagePaymentQuote> result =
					handler.CalculateMortgagePayment(principal, annualInterestRate, amortizationYears, paymentFrequency);
				if (result.IsError) {
					SetStatusCode(MapStatusCode(result.Errors));
					return ToMortgageErrorResponse(result.Errors);
				}

				SetStatusCode(HttpStatusCode.OK);
				return new MortgagePaymentResponse {
					PaymentAmount = result.Value.PaymentAmount,
					PaymentFrequency = result.Value.PaymentFrequency,
					PaymentsPerYear = result.Value.PaymentsPerYear,
					Error = string.Empty,
					ErrorCode = string.Empty
				};
			}
		}

		#endregion

		#region Methods: Private

		private CalculationResponse ExecuteOperation(CalculationOperation operation, decimal left, decimal right) {
			using (IServiceScope scope = CreateWithCodexApp.Instance.CreateScope()) {
				var handler = scope.ServiceProvider.GetRequiredService<CalculatorHandler>();
				ErrorOr<decimal> result = handler.Calculate(operation, left, right);
				if (result.IsError) {
					SetStatusCode(MapStatusCode(result.Errors));
					return ToErrorResponse(result.Errors);
				}

				SetStatusCode(HttpStatusCode.OK);
				return new CalculationResponse {
					Result = result.Value,
					Error = string.Empty,
					ErrorCode = string.Empty
				};
			}
		}

		private static CalculationResponse ToErrorResponse(IReadOnlyList<Error> errors) {
			if (errors != null && errors.Count > 0) {
				Error error = errors[0];
				return new CalculationResponse {
					Result = 0m,
					Error = error.Description,
					ErrorCode = error.Code
				};
			}

			return new CalculationResponse {
				Result = 0m,
				Error = "Unexpected error.",
				ErrorCode = "Calculator.Unexpected"
			};
		}

		private static MortgagePaymentResponse ToMortgageErrorResponse(IReadOnlyList<Error> errors) {
			if (errors != null && errors.Count > 0) {
				Error error = errors[0];
				return new MortgagePaymentResponse {
					PaymentAmount = 0m,
					PaymentFrequency = string.Empty,
					PaymentsPerYear = 0,
					Error = error.Description,
					ErrorCode = error.Code
				};
			}

			return new MortgagePaymentResponse {
				PaymentAmount = 0m,
				PaymentFrequency = string.Empty,
				PaymentsPerYear = 0,
				Error = "Unexpected error.",
				ErrorCode = "Mortgage.Unexpected"
			};
		}

		private static IReadOnlyList<Error> ValidateMortgageRequest(MortgagePaymentRequest request) {
			var validator = new MortgagePaymentRequestValidator();
			ValidationResult validationResult = validator.Validate(request);
			if (validationResult.IsValid) {
				return new List<Error>();
			}

			return validationResult.Errors
				.Select(validationError => Error.Validation(validationError.ErrorCode, validationError.ErrorMessage))
				.ToList();
		}

		private static HttpStatusCode MapStatusCode(IReadOnlyList<Error> errors) {
			if (errors == null || errors.Count == 0) {
				return HttpStatusCode.InternalServerError;
			}

			if (errors.Any(error => error.Type == ErrorType.Validation)) {
				return HttpStatusCode.BadRequest;
			}

			if (errors.Any(error => error.Type == ErrorType.NotFound)) {
				return HttpStatusCode.NotFound;
			}

			if (errors.Any(error => error.Type == ErrorType.Unauthorized)) {
				return HttpStatusCode.Unauthorized;
			}

			if (errors.Any(error => error.Type == ErrorType.Forbidden)) {
				return HttpStatusCode.Forbidden;
			}

			if (errors.Any(error => error.Type == ErrorType.Conflict)) {
				return HttpStatusCode.Conflict;
			}

			return HttpStatusCode.InternalServerError;
		}

		private void SetStatusCode(HttpStatusCode statusCode) {
#if NETSTANDARD2_0
			HttpResponse response = HttpContextAccessor.GetInstance().Response;
			response.StatusCode = (int)statusCode;
#else
			WebOperationContext.Current.OutgoingResponse.StatusCode = statusCode;
#endif
		}

		#endregion
	}

	[DataContract]
	public class CalculationResponse {

		[JsonPropertyName("result")]
		[DataMember(Name = "result")]
		public decimal Result { get; set; }

		[JsonPropertyName("error")]
		[DataMember(Name = "error")]
		public string Error { get; set; } = string.Empty;

		[JsonPropertyName("errorCode")]
		[DataMember(Name = "errorCode")]
		public string ErrorCode { get; set; } = string.Empty;
	}

	[DataContract]
	public class MortgagePaymentResponse {

		[JsonPropertyName("paymentAmount")]
		[DataMember(Name = "paymentAmount")]
		public decimal PaymentAmount { get; set; }

		[JsonPropertyName("paymentFrequency")]
		[DataMember(Name = "paymentFrequency")]
		public string PaymentFrequency { get; set; } = string.Empty;

		[JsonPropertyName("paymentsPerYear")]
		[DataMember(Name = "paymentsPerYear")]
		public int PaymentsPerYear { get; set; }

		[JsonPropertyName("error")]
		[DataMember(Name = "error")]
		public string Error { get; set; } = string.Empty;

		[JsonPropertyName("errorCode")]
		[DataMember(Name = "errorCode")]
		public string ErrorCode { get; set; } = string.Empty;
	}
}
