using DeskRtSession;

var peer = RelayAddress.Normalize("482 190 774@ad");
var codec = DeskRtCodec.SelectProfile(bandwidthKbps: 1800);
Console.WriteLine($"Peer={peer} Mode={codec.Label} Fps={codec.TargetFps} QueueCap={SessionQueue.MaxPending}");
