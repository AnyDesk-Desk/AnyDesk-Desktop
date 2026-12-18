namespace DeskRtSession;

public static class RelayAddress
{
    public static string Normalize(string raw) =>
        raw.Replace(" ", string.Empty).Trim().ToLowerInvariant();
}
