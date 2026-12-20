//-----------------------------------------------------------------------
// <copyright file="SnowflakeSQLControllerTests.cs" company="Microsoft">
//      All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace SnowflakeV2CoreLogic.Controllers.Tests
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Web.Http;
    using Microsoft.Extensions.Logging;
    using Moq;
    using SnowflakeV2CoreLogic.Models.ConnectorModels;
    using SnowflakeV2CoreLogic.Models.SnowflakeAPIModels;
    using SnowflakeV2CoreLogic.Providers;
    using Xunit;

    public class SnowflakeSQLControllerTests : IDisposable
    {
        private readonly Mock<ISnowflakeSQLOperationsProvider> sqlOperations =
            new Mock<ISnowflakeSQLOperationsProvider>(MockBehavior.Strict);
        private readonly HttpConfiguration configuration = new HttpConfiguration();
        private readonly HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://localhost/sql");

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" \t\r\n")]
        public async Task ExecuteSQLStatementAsync_MissingOrBlankStatement_ReturnsBadRequest(string statement)
        {
            using var controller = this.CreateController();

            using var response = await controller.ExecuteSQLStatementAsync(
                new ExecuteSqlStatementModel { statement = statement }, new QueryParameters()).ConfigureAwait(true);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            this.sqlOperations.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ExecuteSQLStatementAsync_ValidStatement_SubmitsWithRequestContext()
        {
            var payload = new ExecuteSqlStatementModel { statement = "SELECT CURRENT_VERSION()" };
            var query = new QueryParameters();
            this.sqlOperations.Setup(p => p.ExecuteSQLStatementAsync(
                this.request,
                payload,
                It.Is<HeaderParameters>(h => h.Instance == "account.snowflakecomputing.com" && h.Accept == "application/json"),
                query)).ReturnsAsync(new SQLOperationsResponseModel());
            using var controller = this.CreateController();

            using var response = await controller.ExecuteSQLStatementAsync(payload, query).ConfigureAwait(true);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        public void Dispose()
        {
            this.sqlOperations.VerifyAll();
            this.request.Dispose();
            this.configuration.Dispose();
        }

        private SnowflakeSQLController CreateController()
        {
            this.request.SetConfiguration(this.configuration);
            this.request.Headers.Add("Instance", "account.snowflakecomputing.com");
            this.request.Headers.Add("Accept", "application/json");
            return new SnowflakeSQLController(this.sqlOperations.Object, Mock.Of<ILogger>())
            {
                Request = this.request,
                Configuration = this.configuration,
            };
        }
    }
}
