using System;
using Xunit; // С NuGet, возможно было бы легче
using LogHound.Core;
namespace LogHound.Tests;

public class LogParserTests
{
    [Fact] // Одиночный тест
    public void TryParse_ValidLogLine_ReturnsTrueAndParsesAllFields()
    {
        string line = "192.168.1.5 - - [01/Dec/2026:10:15:32 +0300] \"GET /index.html HTTP/1.1\" 200 1024";
        var expTime = new DateTimeOffset(2026, 12, 1, 10, 15, 32, TimeSpan.FromHours(3));

        bool result = LogParser.TryParse(line, out LogEntry entry);

        // Проверка пришедшего результата
        Assert.True(result);
        Assert.NotNull(entry);
        Assert.Equal("192.168.1.5", entry.Ip);
        Assert.Equal(expTime, entry.Time);
        Assert.Equal("GET", entry.Method);
        Assert.Equal("/index.html", entry.Path);
        Assert.Equal(200, entry.Status);
    }

    // 2 тест - относительно других строк из набора access.log
    [Theory]
    [InlineData("192.168.1.5 - - [01/Dec/2026:10:15:40 +0300] \"GET /about HTTP/1.1\" 200 512", "192.168.1.5", "GET", "/about", 200)]
    [InlineData("10.0.0.7 - - [01/Dec/2026:10:16:01 +0300] \"POST /login HTTP/1.1\" 401 512", "10.0.0.7", "POST", "/login", 401)]
    [InlineData("172.16.0.3 - - [01/Dec/2026:10:17:11 +0300] \"GET /admin HTTP/1.1\" 404 256", "172.16.0.3", "GET", "/admin", 404)]
    public void TryParse_MultipleValidLinesFromSample_ParsesCorrectly(string line, string expectIp, string expectMethod, string expectPath, int expectStatus)
    {
        bool result = LogParser.TryParse(line, out LogEntry entry);

        Assert.True(result);
        Assert.NotNull(entry);
        Assert.Equal(expectIp, entry.Ip);
        Assert.Equal(expectMethod, entry.Method);
        Assert.Equal(expectPath, entry.Path);
        Assert.Equal(expectStatus, entry.Status);
    }

    // Проверка на пустоту
    // Проверяет несколько строк
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TryParse_EmptyOrWhitespaceLine_ReturnsFalseAndDoesNotThrow(string emptyLine)
    {
        var exception = Record.Exception(() =>
        {
            bool result = LogParser.TryParse(emptyLine, out LogEntry entry);
            Assert.False(result);
            Assert.Null(entry);
        });

        Assert.Null(exception);
    }

    // 3 произвольный текст - тест
    [Fact]
    public void TryParse_RandomText_ReturnsFalseAndDoesNotThrow()
    {
        string randomText = "Ошибка подкл. К серверу: Неизвестный формат строки";

        var exception = Record.Exception(() =>
        {
            bool result = LogParser.TryParse(randomText, out LogEntry entry);
            Assert.False(result);
            Assert.Null(entry);
        });

        Assert.Null(exception);
    }

    // 4 пункт - Строка, оборванная посередине (на базе вашей реальной строки)
    [Fact]
    public void TryParse_TruncatedLogLine_ReturnsFalseAndDoesNotThrow()
    {
        string truncatedLine = "10.0.0.7 - - [01/Dec/2026:10:16:01 +0300] \"POST /log";

        var exception = Record.Exception(() =>
        {
            bool result = LogParser.TryParse(truncatedLine, out LogEntry entry);
            Assert.False(result);
            Assert.Null(entry);
        });

        Assert.Null(exception);
    }
}
