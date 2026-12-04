using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Lib.AspNetCore.ServerSentEvents;
using Lib.AspNetCore.ServerSentEvents.Internals;
using Xunit;
using Moq;
using Test.AspNetCore.ServerSentEvents.Unit.Middleware.Infrastructure;

namespace Test.AspNetCore.ServerSentEvents.Unit.Middleware
{
    public class HeadTests
    {
        #region Fields
        private const string SSE_CONTENT_TYPE = "text/event-stream";
        #endregion

        #region Tests
        [Fact]
        public async Task Invoke_SseRequestWithHeadRequestMethod_DoesNotCallOnConnectAsync()
        {
            Mock<TestServerSentEventsService> serverSentEventsServiceMock = new Mock<TestServerSentEventsService>();
            ServerSentEventsMiddleware<ServerSentEventsService> serverSentEventsMiddleware = SubjectUnderTestHelper.PrepareServerSentEventsMiddleware(serverSentEventsService: serverSentEventsServiceMock.Object);
            HttpContext context = SubjectUnderTestHelper.PrepareHttpContext(requestMethod: HttpMethods.Head, acceptHeaderValue: SSE_CONTENT_TYPE);

            await serverSentEventsMiddleware.Invoke(context, null);

            serverSentEventsServiceMock.Verify(m => m.OnConnectAsync(It.IsAny<HttpRequest>(), It.IsAny<IServerSentEventsClient>()), Times.Never);
        }
        #endregion
    }
}
