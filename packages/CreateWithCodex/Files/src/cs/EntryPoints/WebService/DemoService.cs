using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Text;
using System.Text.Json.Serialization;
using System.Web.SessionState;
using Terrasoft.Web.Common;
using Terrasoft.Web.Http.Abstractions;

namespace CreateWithCodexApp.EntryPoints.WebService{

	[ServiceContract]
	[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
	public class DemoService : BaseService, IReadOnlySessionState{
		#region Methods: Public

		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public void DemoGet() {
			HttpRequest request = HttpContextAccessor.GetInstance().Request;
#if NETSTANDARD2_0
			HttpResponse response = HttpContextAccessor.GetInstance().Response;
			response.StatusCode = 204;
#else
			WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.NoContent;
#endif
		}

		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public string DemoGet2() {
			HttpRequest request = HttpContextAccessor.GetInstance().Request;
#if NETSTANDARD2_0
			HttpResponse response = HttpContextAccessor.GetInstance().Response;
			response.StatusCode = 200;
#else
			WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.NoContent;
#endif


			return "Hello World";
		}


		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public void DemoGet3() {
			HttpRequest request = HttpContextAccessor.GetInstance().Request;
#if NETSTANDARD2_0
			HttpResponse response = HttpContextAccessor.GetInstance().Response;
			response.StatusCode = 200;
#else
			WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.NoContent;
#endif

			var responseContent = new Response() {
				Text = "Hello World"
			};
			var jsonContent =  System.Text.Json.JsonSerializer.Serialize(responseContent);
			var bytes = Encoding.UTF8.GetBytes(jsonContent);
			response.OutputStream.Write(bytes, 0, jsonContent.Length);
			response.OutputStream.Flush();
		}

		
		
		
		[OperationContract]
		[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
			ResponseFormat = WebMessageFormat.Json)]
		public Response DemoGet4() {
			HttpRequest request = HttpContextAccessor.GetInstance().Request;
#if NETSTANDARD2_0
			HttpResponse response = HttpContextAccessor.GetInstance().Response;
			response.StatusCode = 200;
#else
			WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.NoContent;
#endif

			var responseContent = new Response() {
				Text = "Hello World"
			};
			return responseContent;
		}

		#endregion
	}


	[DataContract]
	public class Response{

		[JsonPropertyName("text")]
		[DataMember(Name = "text")]
		public string Text { get; set; }
		
	}
	
}
