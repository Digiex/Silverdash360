// The Test streams plugin (PLUGINS.md, "Media"): a media source of public test streams, https and HLS, which
// Silverdash's player plays through the relay (PluginHost.Relay); what was played goes on the recent list.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Plugins;
using Silverdash360.Services.Media;

[assembly: SilverdashPlugin("streams", typeof(StreamsPlugin.Plugin), PluginHost.ApiVersion)]

namespace StreamsPlugin;

public sealed class Plugin : IPlugin
{
    public void Start(PluginHost host)
    {
        host.AddMediaSource(new Source(host));
    }

    public void Stop()
    {
    }
}

sealed class Source : IMediaSource, IMediaSourceState
{
    static readonly (string Name, string Url, int Seconds)[] Streams =
    {
        ("Apple's bip-bop (HLS, MPEG-TS)", "https://devstreaming-cdn.apple.com/videos/streaming/examples/bipbop_4x3/bipbop_4x3_variant.m3u8", 1800),
        ("Mux's test stream (HLS)", "https://test-streams.mux.dev/x36xhzz/x36xhzz.m3u8", 634),
        ("Big Buck Bunny, 10 seconds (MP4 over https)", "https://test-videos.co.uk/vids/bigbuckbunny/mp4/h264/360/Big_Buck_Bunny_360_10s_1MB.mp4", 10),
    };

    static readonly Dictionary<string, string> Headers = new() { { "User-Agent", "Silverdash360" } };

    readonly PluginHost host;

    public Source(PluginHost host) => this.host = host;

    public string Key => "streams";
    public string Name => host.Name;
    public string Description => host.Text("Description", "Public test streams");
    public string Detail => host.Text("Detail", "Streams over the internet, through Silverdash's relay");
    public bool CanOpen => true;
    public Action Open => null;

    public List<MediaEntry> List(MediaEntry folder)
    {
        if (folder != null)
            return new List<MediaEntry>();
        return Streams.Select(s => new MediaEntry
        {
            Source = this,
            Id = s.Url,
            Name = s.Name,
            Kind = MediaKind.Video,
            Duration = TimeSpan.FromSeconds(s.Seconds),
            Url = new Uri(s.Url),
        }).ToList();
    }

    public Uri Locate(MediaEntry entry) => host.Relay(new Uri(entry.Id), Headers);

    public string PlayerSource(MediaEntry entry)
    {
        // Played: on the recent list, which plays it again.
        List<MediaEntry> all = List(null);
        MediaEntry again = all.FirstOrDefault(e => e.Id == entry.Id) ?? entry;
        host.AddRecent(entry.Id, entry.Name, null, () => host.Play(all, again));
        return host.Relay(new Uri(entry.Id), Headers).ToString();
    }
}
