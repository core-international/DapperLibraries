#if NET45

using DapperLibrary.MockSqlServer.SqlServer;
using Microsoft.Extensions.Logging;
using Xunit;

namespace DapperLibrary.Installation.Tests
{
    public class NullLoggerTests
    {
        [Fact]
        public void Instance_ShouldReturnSameInstance()
        {
            // Arrange & Act
            var instance1 = NullLogger.Instance;
            var instance2 = NullLogger.Instance;

            // Assert
            Assert.Same(instance1, instance2);
        }

        [Fact]
        public void Log_ShouldNotThrowException()
        {
            // Arrange
            var logger = NullLogger.Instance;

            // Act & Assert
            var exception = Record.Exception(() => 
            logger.Log(LogLevel.Information, new EventId(1), "Test message", null, (state, ex) => state.ToString())
                );

            Assert.Null(exception);
        }

        [Fact]
        public void IsEnabled_ShouldReturnTrue()
        {
            // Arrange
            var logger = NullLogger.Instance;

            // Act
            var result = logger.IsEnabled(LogLevel.Information);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void BeginScope_ShouldReturnItself()
        {
            // Arrange
            var logger = NullLogger.Instance;
            var state = "Test scope";

            // Act
            var scope = logger.BeginScope(state);

            // Assert
            Assert.Same(logger, scope);
        }

        [Fact]
        public void Dispose_ShouldNotThrowException()
        {
            // Arrange
            var logger = NullLogger.Instance;

            // Act & Assert
            var exception = Record.Exception(() => logger.Dispose());
            Assert.Null(exception);
        }
    }
}
#endif