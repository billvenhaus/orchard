using System.Globalization;

namespace Orchard.Core.Drivers;

/// <summary>
/// Whether to say that the globe key driver is not installed (#95). Without it the globe key and the lock key do nothing
/// and nothing says why. Said once per keyboard model on this PC: the models are kept in a small file next to the logs,
/// not in the settings, which can come from another PC or from before a Windows reset.
/// </summary>
public sealed class DriverNotice
{
    private readonly string filePath;
    private readonly HashSet<ushort> known = [];

    public DriverNotice(string filePath)
    {
        this.filePath = filePath;
        try
        {
            foreach (string line in File.Exists(filePath) ? File.ReadAllLines(filePath) : [])
            {
                if (ushort.TryParse(line.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort id))
                {
                    known.Add(id);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Not readable: say it once more rather than never.
        }
    }

    /// <summary>Whether one of these keyboards can use the driver and was not looked at yet.</summary>
    public bool HasNew(IEnumerable<ushort> keyboards) => New(keyboards).Count > 0;

    /// <summary>
    /// Whether to show the notice now for these connected keyboards. Remembers them, also when the driver is installed:
    /// whoever removes it later did so on purpose. While this PC cannot install the driver, nothing is said or remembered.
    /// </summary>
    public bool ShouldShow(KeyboardDriverStatus status, bool canInstall, IEnumerable<ushort> keyboards)
    {
        bool missing = status == KeyboardDriverStatus.NotInstalled;
        List<ushort> found = New(keyboards);
        if (found.Count == 0 || (missing && !canInstall))
        {
            return false;
        }

        known.UnionWith(found);
        Save();
        return missing;
    }

    private List<ushort> New(IEnumerable<ushort> keyboards) =>
        [.. keyboards.Where(id => KeyboardDriverSettings.ProductIds.Contains(id) && !known.Contains(id)).Distinct()];

    private void Save()
    {
        try
        {
            if (Path.GetDirectoryName(filePath) is { Length: > 0 } folder)
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllLines(filePath, known.Order().Select(id => id.ToString("X4", CultureInfo.InvariantCulture)));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Still remembered until Orchard exits.
        }
    }
}
