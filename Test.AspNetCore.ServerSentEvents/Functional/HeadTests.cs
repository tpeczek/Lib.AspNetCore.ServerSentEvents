using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Test.AspNetCore.ServerSentEvents.Functional.Infrastructure;

namespace Test.AspNetCore.ServerSentEvents.Functional
{
    public class HeadTests
    {
        #region Tests
#if !NET462
        [Fact]
        public async Task ServerSentEventsServer_HeadRequest_CompletesOnceHeadersAreSent()
        {
            using FakeServerSentEventsServerrApplicationFactory<DummyServerSentEventsServerStartup> serverSentEventsServerApplicationFactory = new();
            
            HttpClient serverSentEventsClient = serverSentEventsServerApplicationFactory.CreateClient();
            serverSentEventsClient.DefaultRequestHeaders.Add("Accept", "text/event-stream");

            using CancellationTokenSource timeoutTokenSource = new CancellationTokenSource(TimeSpan.FromMilliseconds(1000));
            using HttpRequestMessage serverSentEventsHeadRequest = new HttpRequestMessage(HttpMethod.Head, FakeServerSentEventsServerStartup.SERVER_SENT_EVENTS_ENDPOINT);


            byte[] serverSentEventsResponseContent = [];
            Exception exception = await Record.ExceptionAsync(async () =>
            {
                using HttpResponseMessage serverSentEventsResponse = await serverSentEventsClient.SendAsync(serverSentEventsHeadRequest, HttpCompletionOption.ResponseContentRead, timeoutTokenSource.Token);

                serverSentEventsResponse.EnsureSuccessStatusCode();
                serverSentEventsResponseContent = await serverSentEventsResponse.Content.ReadAsByteArrayAsync(timeoutTokenSource.Token);
            });

            Assert.Null(exception);
            Assert.Empty(serverSentEventsResponseContent);
        }
#endif
        #endregion
    }
}
