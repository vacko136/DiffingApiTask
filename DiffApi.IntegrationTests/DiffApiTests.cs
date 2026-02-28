using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace DiffApi.IntegrationTests
{
    public class DiffApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        public DiffApiTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task FullFlow_Should_Return_Equals()
        {
            var payload = new { data = "AAAAAA==" };

            await _client.PutAsJsonAsync("/v1/diff/1/left", payload);
            await _client.PutAsJsonAsync("/v1/diff/1/right", payload);

            var response = await _client.GetAsync("/v1/diff/1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();

            Assert.Contains("Equals", content);
        }

        [Fact]
        public async Task Should_Return_404_When_One_Side_Missing()
        {
            var payload = new { data = "AAAAAA==" };

            await _client.PutAsJsonAsync("/v1/diff/2/left", payload);

            var response = await _client.GetAsync("/v1/diff/2");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Should_Return_SizeDoNotMatch()
        {
            await _client.PutAsJsonAsync("/v1/diff/3/left", new { data = "AAAAAA==" });
            await _client.PutAsJsonAsync("/v1/diff/3/right", new { data = "AAA=" });

            var response = await _client.GetAsync("/v1/diff/3");

            var content = await response.Content.ReadAsStringAsync();

            Assert.Contains("SizeDoNotMatch", content);
        }

        [Fact]
        public async Task Should_Return_400_On_Invalid_Input()
        {
            var response = await _client.PutAsJsonAsync("/v1/diff/4/left", new { data = (string?)null });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task FullFlow_Logger_Should_Record_Expected_Messages()
        {
            var logs = new List<string>();

            var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddProvider(new TestLoggerProvider(logs));
                });
            });

            var client = factory.CreateClient();
            var payload = new { data = "AAAAAA==" };
            var id = "10";

            // PUT left
            await client.PutAsJsonAsync($"/v1/diff/{id}/left", payload);
            // PUT right
            await client.PutAsJsonAsync($"/v1/diff/{id}/right", payload);
            // GET diff
            var response = await client.GetAsync($"/v1/diff/{id}");
            response.EnsureSuccessStatusCode();

            // Assert that expected log messages exist
            Assert.Contains(logs, msg => msg.Contains($"Setting LEFT data for ID {id}"));
            Assert.Contains(logs, msg => msg.Contains($"Setting RIGHT data for ID {id}"));
            Assert.Contains(logs, msg => msg.Contains($"Getting diff for ID {id}"));
            Assert.Contains(logs, msg => msg.Contains($"DiffResult for ID {id}: Equals"));
        }

        [Fact]
        public async Task Logger_Should_Record_ContentDoNotMatch_Diffs()
        {
            var logs = new List<string>();

            // Override WebApplicationFactory to capture debug logs
            var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.ConfigureLogging(logging =>
                {
                    logging.ClearProviders();

                    // Capture all debug logs
                    logging.SetMinimumLevel(LogLevel.Debug);

                    // Ensure DiffService debug logs are not filtered out
                    logging.AddFilter("DiffApi.Application.Services.DiffService", LogLevel.Debug);

                    logging.AddProvider(new TestLoggerProvider(logs));
                });
            });

            var client = factory.CreateClient();
            var id = "20";

            // PUT left
            await client.PutAsJsonAsync($"/v1/diff/{id}/left", new { data = "AAAAAA==" });
            // PUT right
            await client.PutAsJsonAsync($"/v1/diff/{id}/right", new { data = "AQABAQ==" });

            // GET diff
            var response = await client.GetAsync($"/v1/diff/{id}");
            response.EnsureSuccessStatusCode();

            // Check that main log messages exist
            Assert.Contains(logs, msg => msg.Contains($"Setting LEFT data for ID {id}"));
            Assert.Contains(logs, msg => msg.Contains($"Setting RIGHT data for ID {id}"));
            Assert.Contains(logs, msg => msg.Contains($"Getting diff for ID {id}"));
            Assert.Contains(logs, msg => msg.Contains($"DiffResult for ID {id}: ContentDoNotMatch"));

            // Check that diff offsets are logged
            Assert.True(logs.Exists(msg => msg.Contains("Diff at offset")),
                "Expected diff offsets to be logged.");
        }
    }

    public class TestLoggerProvider : Microsoft.Extensions.Logging.ILoggerProvider
    {
        private readonly List<string> _logs;

        public TestLoggerProvider(List<string> logs) => _logs = logs;

        public Microsoft.Extensions.Logging.ILogger CreateLogger(string categoryName) => new TestLogger(_logs);

        public void Dispose() { }

        private class TestLogger : Microsoft.Extensions.Logging.ILogger
        {
            private readonly List<string> _logs;

            public TestLogger(List<string> logs) => _logs = logs;

            public IDisposable BeginScope<TState>(TState state) => null!;

            public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => true;

            public void Log<TState>(Microsoft.Extensions.Logging.LogLevel logLevel, Microsoft.Extensions.Logging.EventId eventId,
                TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                _logs.Add(formatter(state, exception));
            }
        }
    }
}