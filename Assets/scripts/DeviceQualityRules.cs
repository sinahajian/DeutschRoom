// Pure hardware-tier rules (no UnityEngine dependency, so they can be checked outside Unity).
// Phones are grouped by memory and CPU cores; the adaptive render scale and the runtime
// demotion in MobileFramePacing correct a device whose GPU is weaker than its tier suggests.
public enum DeviceQualityTier { Low = 0, Medium = 1, High = 2 }

public struct DeviceQualityProfile
{
    public int renderLines;      // target rendered short-side lines before adaptive scaling
    public int msaa;             // 1 = off
    public int shadowResolution;
    public float shadowDistance;
    public bool softShadows;
    public bool bloom;
    public float mirrorQuality;  // fraction of on-screen mirror pixels rendered
    public int mirrorMsaa;
    public int lightsPerObject;  // realtime point/spot lights shading one object
}

public static class DeviceQualityRules
{
    public static DeviceQualityTier Classify(bool android, int memoryMB, int cores)
    {
        if (memoryMB <= 0 || cores <= 0) return DeviceQualityTier.Medium; // unknown: safe middle
        if (android)
        {
            if (memoryMB < 3500 || cores < 6) return DeviceQualityTier.Low;
            if (memoryMB >= 7000 && cores >= 8) return DeviceQualityTier.High;
            return DeviceQualityTier.Medium;
        }
        // iOS reports less than the nominal RAM; 3 GB iPhones report about 2.8 GB.
        if (memoryMB < 1500) return DeviceQualityTier.Low;
        if (memoryMB < 2500) return DeviceQualityTier.Medium;
        return DeviceQualityTier.High;
    }

    // A tier learned from slow play on this device caps the hardware guess.
    public static DeviceQualityTier Effective(DeviceQualityTier classified, int savedCap)
    {
        if (savedCap < (int)DeviceQualityTier.Low || savedCap > (int)DeviceQualityTier.High) return classified;
        return (DeviceQualityTier)System.Math.Min((int)classified, savedCap);
    }

    public static DeviceQualityProfile Profile(DeviceQualityTier tier)
    {
        switch (tier)
        {
            case DeviceQualityTier.Low:
                return new DeviceQualityProfile { renderLines = 720, msaa = 1, shadowResolution = 512, shadowDistance = 10, softShadows = false, bloom = false, mirrorQuality = .6f, mirrorMsaa = 1, lightsPerObject = 2 };
            case DeviceQualityTier.High:
                return new DeviceQualityProfile { renderLines = 1440, msaa = 2, shadowResolution = 2048, shadowDistance = 15, softShadows = true, bloom = true, mirrorQuality = 1f, mirrorMsaa = 2, lightsPerObject = 4 };
            default:
                return new DeviceQualityProfile { renderLines = 1000, msaa = 2, shadowResolution = 1024, shadowDistance = 15, softShadows = true, bloom = true, mirrorQuality = .85f, mirrorMsaa = 2, lightsPerObject = 3 };
        }
    }

    // Starting URP render scale for a screen whose short side has the given pixel count.
    public static float StartScale(DeviceQualityTier tier, int shortSide, float minimum)
    {
        if (shortSide <= 0) return 1;
        float scale = (float)Profile(tier).renderLines / shortSide;
        return scale < minimum ? minimum : scale > 1 ? 1 : scale;
    }
}
