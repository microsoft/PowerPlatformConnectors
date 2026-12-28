//-----------------------------------------------------------------------
// <copyright file="SnowflakeTestConnectionProviderTests.cs" company="Microsoft">
//      All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace SnowflakeV2CoreLogic.Providers.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.Azure.Connectors.SnowflakeV2Contracts.Interfaces;
    using Microsoft.Azure.Connectors.SnowflakeV2Contracts.Models;
    using Microsoft.Extensions.Logging;
    using Moq;
    using SnowflakeV2CoreLogic.Models;
    using SnowflakeV2CoreLogic.Models.SnowflakeAPIModels;
    using SnowflakeV2CoreLogic.Utilities;
    using Xunit;

    public class SnowflakeTestConnectionProviderTests : IDisposable
    {
        private readonly Mock<IConnectionParametersProvider> connectionParameters =
            new Mock<IConnectionParametersProvider>(MockBehavior.Strict);
        private readonly Mock<ISnowflakeClient> snowflakeClient = new Mock<ISnowflakeClient>(MockBehavior.Strict);
        private readonly HttpClient httpClient = new HttpClient();

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task TestConnectionAsync_FirstPartyDelegated_ProbesWithoutOptionalContext(bool withContext)
        {
            this.SetupConnection("oauthFirstPartyDelegated", "server.snowflakecomputing.com", withContext);
            this.snowflakeClient.Setup(c => c.CallAPIAsync(
                this.httpClient,
                "SELECT CURRENT_VERSION()",
                "GET testconnection",
                null,
                It.Is<SnowflakeConnectionParameters>(p =>
                    p.Server == "server.snowflakecomputing.com"
                    && p.Database == null && p.Warehouse == null && p.Role == null && p.Schema == null),
                null,
                false)).ReturnsAsync(new SnowflakeTableData());
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/testconnection");

            using var response = await this.CreateProvider(this.snowflakeClient.Object)
                .TestConnectionAsync(request).ConfigureAwait(true);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Theory]
        [InlineData("oauthSP")]
        [InlineData(null)]
        public async Task TestConnectionAsync_ServicePrincipalOrLegacy_StillValidatesSchema(string parameterSet)
        {
            this.SetupConnection(parameterSet, "server.snowflakecomputing.com", true);
            this.snowflakeClient.Setup(c => c.CallAPIAsync(
                this.httpClient,
                It.Is<string>(s => s.StartsWith("USE ROLE \"ROLE\";") && s.Contains("INFORMATION_SCHEMA.TABLES")),
                "GET testconnection - GetInformationSchemaValidation",
                It.IsAny<SnowflakeRequestBindings>(),
                null,
                It.Is<RequestParameters>(p => p.MULTI_STATEMENT_COUNT == 5),
                true)).ReturnsAsync(new SnowflakeTableData());
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/testconnection");

            using var response = await this.CreateProvider(this.snowflakeClient.Object)
                .TestConnectionAsync(request).ConfigureAwait(true);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task TestConnectionAsync_ExistingUserDelegated_DoesNotQuerySnowflake()
        {
            this.SetupConnection("oauthSPUserDelegated", null, false);
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/testconnection");

            using var response = await this.CreateProvider(this.snowflakeClient.Object)
                .TestConnectionAsync(request).ConfigureAwait(true);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task TestConnectionAsync_FirstPartyProbeFails_PropagatesFailure()
        {
            this.SetupConnection("oauthFirstPartyDelegated", "server.snowflakecomputing.com", false);
            var failure = new HttpRequestException("Snowflake rejected the connection");
            this.snowflakeClient.Setup(c => c.CallAPIAsync(
                It.IsAny<HttpClient>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<SnowflakeRequestBindings>(),
                It.IsAny<SnowflakeConnectionParameters>(),
                It.IsAny<RequestParameters>(),
                It.IsAny<bool>())).ThrowsAsync(failure);
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/testconnection");

            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                this.CreateProvider(this.snowflakeClient.Object).TestConnectionAsync(request)).ConfigureAwait(true);

            Assert.Same(failure, exception.InnerException);
        }

        [Fact]
        public async Task TestConnectionAsync_FirstPartyWithoutRequiredServer_Fails()
        {
            this.SetupConnection("oauthFirstPartyDelegated", null, false);
            var parametersProvider = new SnowflakeConnectionParametersProvider(this.connectionParameters.Object, Mock.Of<ILogger>());
            var client = new SnowflakeClient(parametersProvider, Mock.Of<ILogger>());
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/testconnection");

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                this.CreateProvider(client).TestConnectionAsync(request)).ConfigureAwait(true);
        }

        public void Dispose()
        {
            this.connectionParameters.VerifyAll();
            this.snowflakeClient.VerifyAll();
            this.httpClient.Dispose();
        }

        private SnowflakeTestConnectionProvider CreateProvider(ISnowflakeClient client)
        {
            var dbOperations = new SnowflakeDBOperations(client, this.httpClient, Mock.Of<ILogger>());
            var parametersProvider = new SnowflakeConnectionParametersProvider(this.connectionParameters.Object, Mock.Of<ILogger>());
            return new SnowflakeTestConnectionProvider(dbOperations, parametersProvider, Mock.Of<ILogger>());
        }

        private void SetupConnection(string parameterSet, string server, bool withContext)
        {
            var values = new Dictionary<string, string>
            {
                ["server"] = server,
                ["database"] = withContext ? "DB" : null,
                ["warehouse"] = withContext ? "WH" : null,
                ["role"] = withContext ? "ROLE" : null,
                ["schema"] = withContext ? "SCHEMA" : null,
                ["useCaseInsensitiveFilters"] = null,
            };
            foreach (var pair in values)
            {
                this.connectionParameters.Setup(p => p.PropertyExists(pair.Key)).Returns(pair.Value != null);
                if (pair.Value != null)
                {
                    this.connectionParameters.Setup(p => p.GetProperty<string>(pair.Key)).Returns(pair.Value);
                }
            }

            this.connectionParameters.Setup(p => p.TryGetProperty<string>("$parameterSet", out parameterSet))
                .Returns(parameterSet != null);
            this.connectionParameters.Setup(p => p.GetToken()).Returns(Mock.Of<IToken>());
        }
    }
}
