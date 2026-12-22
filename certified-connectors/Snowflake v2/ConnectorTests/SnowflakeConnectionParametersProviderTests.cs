//-----------------------------------------------------------------------
// <copyright file="SnowflakeConnectionParametersProviderTests.cs" company="Microsoft">
//      All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace SnowflakeV2CoreLogic.Providers.Tests
{
    using Microsoft.Azure.Connectors.SnowflakeV2Contracts.Interfaces;
    using Microsoft.Extensions.Logging;
    using Moq;
    using SnowflakeV2CoreLogic.Models;
    using Xunit;

    public class SnowflakeConnectionParametersProviderTests
    {
        [Theory]
        [InlineData("oauthSP", AuthenticationType.AAD)]
        [InlineData("oauthSPUserDelegated", AuthenticationType.AADUserDelegated)]
        [InlineData("oauthFirstPartyDelegated", AuthenticationType.AADFirstPartyDelegated)]
        [InlineData(null, AuthenticationType.AAD)]
        public void GetAuthenticationType_ParameterSet_ReturnsExpectedType(string parameterSet, AuthenticationType expected)
        {
            var connectionParameters = new Mock<IConnectionParametersProvider>(MockBehavior.Strict);
            connectionParameters.Setup(p => p.TryGetProperty<string>("$parameterSet", out parameterSet))
                .Returns(parameterSet != null);
            var provider = new SnowflakeConnectionParametersProvider(connectionParameters.Object, Mock.Of<ILogger>());

            Assert.Equal(expected, provider.GetAuthenticationType());
            connectionParameters.VerifyAll();
        }
    }
}
