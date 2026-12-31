namespace Hataori.Monitor.Tests;

public sealed class TempDirectoryTests
{
    private const string Current = @"R:\Temp";
    private const string Fallback = @"C:\Fallback";

    [Fact]
    public void Resolve_uses_the_current_directory_without_waiting_when_it_is_usable()
    {
        var clock = new FakeClock();

        var result = TempDirectory.Resolve(Current, Fallback, TimeSpan.FromSeconds(60), _ => true, () => clock.Now, clock.Wait);

        Assert.Equal(new TempDirectoryResult(Current, TimeSpan.Zero, UsedFallback: false), result);
        Assert.Equal(0, clock.Waits);
    }

    [Fact]
    public void Resolve_waits_until_the_current_directory_becomes_usable()
    {
        var clock = new FakeClock();

        var result = TempDirectory.Resolve(Current, Fallback, TimeSpan.FromSeconds(60), _ => clock.Now >= TimeSpan.FromSeconds(11), () => clock.Now, clock.Wait);

        Assert.Equal(new TempDirectoryResult(Current, TimeSpan.FromSeconds(11), UsedFallback: false), result);
    }

    [Fact]
    public void Resolve_falls_back_when_the_timeout_passes()
    {
        var clock = new FakeClock();

        var result = TempDirectory.Resolve(Current, Fallback, TimeSpan.FromSeconds(60), _ => false, () => clock.Now, clock.Wait);

        Assert.Equal(new TempDirectoryResult(Fallback, TimeSpan.FromSeconds(60), UsedFallback: true), result);
    }

    [Fact]
    public void Resolve_falls_back_immediately_when_no_wait_is_allowed()
    {
        var clock = new FakeClock();

        var result = TempDirectory.Resolve(Current, Fallback, TimeSpan.Zero, _ => false, () => clock.Now, clock.Wait);

        Assert.True(result.UsedFallback);
        Assert.Equal(0, clock.Waits);
    }

    [Fact]
    public void IsWritable_requires_an_existing_directory_and_leaves_no_file()
    {
        var directory = Path.Combine(Path.GetTempPath(), "hataori-monitor-tests", "temp-" + Guid.NewGuid().ToString("N"));
        Assert.False(TempDirectory.IsWritable(directory));

        Directory.CreateDirectory(directory);
        try
        {
            Assert.True(TempDirectory.IsWritable(directory));
            Assert.Empty(Directory.GetFileSystemEntries(directory));
        }
        finally { Directory.Delete(directory, recursive: true); }
    }

    private sealed class FakeClock
    {
        public TimeSpan Now { get; private set; }

        public int Waits { get; private set; }

        public void Wait(TimeSpan duration)
        {
            Waits++;
            Now += duration;
        }
    }
}
