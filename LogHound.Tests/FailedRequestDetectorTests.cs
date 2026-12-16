using LogHound.Core;
using Xunit;

namespace LogHound.Tests;

public class FailedRequestDetectorTests
{
    private static readonly string[] Lines =
    {
        @"192.168.1.5 - - [01/Dec/2026:10:15:32 +0300] ""GET /index.html HTTP/1.1"" 200 1024",
        @"192.168.1.5 - - [01/Dec/2026:10:15:40 +0300] ""GET /about HTTP/1.1"" 200 512",
        @"10.0.0.7 - - [01/Dec/2026:10:16:01 +0300] ""POST /login HTTP/1.1"" 401 512",
        @"10.0.0.7 - - [01/Dec/2026:10:16:03 +0300] ""POST /login HTTP/1.1"" 401 512",
        @"10.0.0.7 - - [01/Dec/2026:10:16:05 +0300] ""POST /login HTTP/1.1"" 401 512",
        @"10.0.0.7 - - [01/Dec/2026:10:16:07 +0300] ""POST /login HTTP/1.1"" 401 512",
        @"10.0.0.7 - - [01/Dec/2026:10:16:09 +0300] ""POST /login HTTP/1.1"" 401 512",
        @"172.16.0.3 - - [01/Dec/2026:10:17:11 +0300] ""GET /admin HTTP/1.1"" 404 256",
        @"192.168.1.9 - - [01/Dec/2026:10:18:45 +0300] ""POST /login HTTP/1.1"" 200 512",
    };

    private readonly FailedRequestDetector _detector = new();

    [Fact]
    public void ExactlyThreshold_InWindow_ReturnsFinding()
    {
        var entries = LogParser.ParseLines(Lines);
        var result = _detector.Detect(entries, new HashSet<int> { 401 }, 5, TimeSpan.FromMinutes(1));

        var f = Assert.Single(result);
        Assert.Equal("10.0.0.7", f.Ip);
        Assert.Equal(5, f.Count);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 10, 16, 1, TimeSpan.FromHours(3)), f.First);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 10, 16, 9, TimeSpan.FromHours(3)), f.Last);
    }

    [Fact]
    public void OneLessThanThreshold_NoFinding()
    {
        var entries = LogParser.ParseLines(Lines);
        var result = _detector.Detect(entries, new HashSet<int> { 401 }, 6, TimeSpan.FromMinutes(1));

        Assert.Empty(result);
    }

    [Fact]
    public void Consecutive_ButWiderThanWindow_NoFinding()
    {
        var entries = LogParser.ParseLines(Lines);
        var result = _detector.Detect(entries, new HashSet<int> { 401 }, 5, TimeSpan.FromSeconds(3));

        Assert.Empty(result);
    }

    [Fact]
    public void TwoIps_OnlyOneAttacked_ReturnsOneFinding()
    {
        var entries = LogParser.ParseLines(Lines);
        var result = _detector.Detect(entries, new HashSet<int> { 401, 404 }, 2, TimeSpan.FromMinutes(1));

        var f = Assert.Single(result);
        Assert.Equal("10.0.0.7", f.Ip);
        Assert.Equal(5, f.Count);
    }

    [Fact]
    public void UnorderedEntries_StillDetects()
    {
        var shuffled = Lines.OrderBy(_ => Guid.NewGuid()).ToArray();
        var entries = LogParser.ParseLines(shuffled);
        var result = _detector.Detect(entries, new HashSet<int> { 401 }, 5, TimeSpan.FromMinutes(1));

        var f = Assert.Single(result);
        Assert.Equal("10.0.0.7", f.Ip);
        Assert.Equal(5, f.Count);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 10, 16, 1, TimeSpan.FromHours(3)), f.First);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 10, 16, 9, TimeSpan.FromHours(3)), f.Last);
    }

    [Fact]
    public void MultipleCodes_CountedTogether()
    {
        var entries1 = LogParser.ParseLines(Lines);
        var both = _detector.Detect(entries1, new HashSet<int> { 401, 404 }, 6, TimeSpan.FromMinutes(2));
        Assert.Single(both);

        var entries2 = LogParser.ParseLines(Lines);
        var only401 = _detector.Detect(entries2, new HashSet<int> { 401 }, 6, TimeSpan.FromMinutes(2));
        Assert.Empty(only401);
    }
}   