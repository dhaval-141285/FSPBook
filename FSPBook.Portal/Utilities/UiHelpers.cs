using System.Linq;

namespace FSPBook.Utilities;

/// <summary>Small presentation helpers used by the Razor views.</summary>
public static class UiHelpers
{
    /// <summary>Returns up to two upper-case initials for a display name.</summary>
    public static string Initials(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "?";
        }

        var parts = name.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
        var letters = parts.Length == 1
            ? parts[0].Substring(0, 1)
            : parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1);
        return letters.ToUpperInvariant();
    }

    /// <summary>Deterministic hue (0-359) so each person always gets the same avatar colour.</summary>
    public static int Hue(int id) => (id * 47 + 200) % 360;
}
