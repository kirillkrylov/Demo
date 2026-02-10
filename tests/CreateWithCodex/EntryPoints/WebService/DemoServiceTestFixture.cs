using CreateWithCodexApp.EntryPoints.WebService;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using Terrasoft.Configuration.Tests;
using Terrasoft.Web.Http.Abstractions;

namespace CreateWithCodex.Tests.EntryPoints.WebService{

	[MockSettings(RequireMock.All)]
	[TestFixture(Category = "PreCommit")]
	public class DemoServiceTestFixture : BaseMarketplaceTestFixture{
	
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


		[Test]
		public void DemoGet() {
			// Arrange
			DemoService sut = new DemoService() {
				HttpContextAccessor = _httpContextAccessor
			};

			// Act
			sut.DemoGet();

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(204);
		}
	
		[Test]
		public void DemoGet2() {
			// Arrange
			DemoService sut = new DemoService() {
				HttpContextAccessor = _httpContextAccessor
			};

			// Act
			string result = sut.DemoGet2();

			// Assert
			_httpContextAccessor.GetInstance().Response.StatusCode.Should().Be(200);
			result.Should().Be("Hello World");
		}
	
		[Test]
		public void DemoGet3() {
			// Arrange
			DemoService sut = new DemoService() {
				HttpContextAccessor = _httpContextAccessor
			};

			// Act
			sut.DemoGet3();

			// Assert
			HttpResponse responseInstance = _httpContextAccessor.GetInstance().Response;
			responseInstance.StatusCode.Should().Be(200);

			using (var reader = new System.IO.StreamReader(responseInstance.OutputStream)) {
				reader.BaseStream.Seek(0, System.IO.SeekOrigin.Begin);
				var result = reader.ReadToEnd();
			
				var expected = "{\"text\":\"Hello World\"}";
				result.Should().Be(expected);
			}
		
		}
	
		[Test]
		public void DemoGet4() {
			// Arrange
			DemoService sut = new DemoService() {
				HttpContextAccessor = _httpContextAccessor
			};
			const string expectedValue = "Hello World";

			// Act
			Response result = sut.DemoGet4();

			// Assert
			// HttpResponse responseInstance = _httpContextAccessor.GetInstance().Response;
			// responseInstance.StatusCode.Should().Be(200);
		
			result.Should().NotBeNull("because the result should not be null");
			result.Text.Should().Be(expectedValue, "because the text value should be the same as the expectedValue");
		}
	}

}
