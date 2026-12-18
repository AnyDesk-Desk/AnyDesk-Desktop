namespace DeskRtSession;

public sealed record CodecProfile(string Label, int TargetFps, bool ChromaSubsampling);

public static class DeskRtCodec
{
    public static CodecProfile SelectProfile(int bandwidthKbps) =>
        bandwidthKbps >= 1500
            ? new("Balanced-60", 60, false)
            : new("LowBandwidth-30", 30, true);
}
