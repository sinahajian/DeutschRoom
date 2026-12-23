using System;

// Release codes are integers shared by the API and every platform build.
public static class AppUpdatePolicy
{
    public const string Identifier = "com.Sinahm.DeutschRoom";
    public const int VersionCode = 1;
    public const string CheckUrl = "https://sinahm.de/api/apps/check-update?appIdentifier=" + Identifier;

    [Serializable]
    public sealed class Response
    {
        public int latestVersionCode = -1;
        public int minimumSupportedVersionCode = -1;
        public string updateMessage;
        public string storeUrl;
    }

    public static bool IsValid(Response response) => response != null &&
        response.minimumSupportedVersionCode > 0 &&
        response.latestVersionCode >= response.minimumSupportedVersionCode;

    public static bool RequiresUpdate(Response response, int installedVersion) =>
        IsValid(response) && installedVersion < response.minimumSupportedVersionCode;

    // A newer release exists but the installed one is still supported: offer, never block.
    public static bool HasOptionalUpdate(Response response, int installedVersion) =>
        IsValid(response) && installedVersion >= response.minimumSupportedVersionCode &&
        installedVersion < response.latestVersionCode;

    public static bool IsSafeStoreUrl(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo)) return false;
        // The API currently supplies this generic placeholder, not an app listing.
        string path = uri.AbsolutePath.TrimEnd('/');
        if (uri.Host.Equals("play.google.com", StringComparison.OrdinalIgnoreCase) &&
            (path.Length == 0 || path == "/store" || path == "/store/apps")) return false;
        return true;
    }
}
