using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Moq;

namespace UnitTest
{
    public class SessionFeatureStub : ISessionFeature
    {
        public ISession Session { get; set; } = new Mock<ISession>().Object;
    }
}