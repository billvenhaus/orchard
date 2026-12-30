using Orchard.Core.Drivers;

namespace Orchard.Core.Tests;

/// <summary>#95: on a fresh PC Orchard says once per keyboard model that the globe key driver is not installed.</summary>
public sealed class DriverNoticeTests : IDisposable
{
    private const ushort UsbCKeyboard = 0x0320;
    private const ushort OtherUsbCKeyboard = 0x0321;
    private const ushort OldKeyboard = 0x0267;

    private readonly string dir = Path.Combine(Path.GetTempPath(), "orchard-notice-" + Guid.NewGuid().ToString("N"));

    private string FilePath => Path.Combine(dir, "Orchard", "globe-driver-notice.txt");

    public void Dispose()
    {
        if (Directory.Exists(dir))
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void ShowsOnceAlsoAfterARestart()
    {
        var notice = new DriverNotice(FilePath);
        Assert.True(notice.HasNew([UsbCKeyboard]));
        Assert.True(notice.ShouldShow(KeyboardDriverStatus.NotInstalled, true, [UsbCKeyboard, UsbCKeyboard]));
        Assert.False(notice.ShouldShow(KeyboardDriverStatus.NotInstalled, true, [UsbCKeyboard]));

        var restarted = new DriverNotice(FilePath);
        Assert.False(restarted.HasNew([UsbCKeyboard]));
        Assert.False(restarted.ShouldShow(KeyboardDriverStatus.NotInstalled, true, [UsbCKeyboard]));
        Assert.True(restarted.ShouldShow(KeyboardDriverStatus.NotInstalled, true, [UsbCKeyboard, OtherUsbCKeyboard]));
    }

    [Theory]
    [InlineData(KeyboardDriverStatus.Running)]
    [InlineData(KeyboardDriverStatus.NotRunning)]
    public void StaysSilentWithTheDriverAndAfterItIsRemoved(KeyboardDriverStatus status)
    {
        var notice = new DriverNotice(FilePath);
        Assert.False(notice.ShouldShow(status, true, [UsbCKeyboard]));
        Assert.False(notice.ShouldShow(KeyboardDriverStatus.NotInstalled, true, [UsbCKeyboard]));
    }

    [Fact]
    public void StaysSilentForKeyboardsTheDriverDoesNotSupport()
    {
        var notice = new DriverNotice(FilePath);
        Assert.False(notice.HasNew([OldKeyboard]));
        Assert.False(notice.ShouldShow(KeyboardDriverStatus.NotInstalled, true, [OldKeyboard]));
        Assert.False(notice.ShouldShow(KeyboardDriverStatus.NotInstalled, true, []));
    }

    [Fact]
    public void WaitsWhileTheDriverCannotBeInstalled()
    {
        var notice = new DriverNotice(FilePath);
        Assert.False(notice.ShouldShow(KeyboardDriverStatus.NotInstalled, false, [UsbCKeyboard]));
        Assert.True(notice.ShouldShow(KeyboardDriverStatus.NotInstalled, true, [UsbCKeyboard]));
    }

    [Fact]
    public void ABrokenFileCountsAsNothingRemembered()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, "not a keyboard");
        Assert.True(new DriverNotice(FilePath).ShouldShow(KeyboardDriverStatus.NotInstalled, true, [UsbCKeyboard]));
    }
}
