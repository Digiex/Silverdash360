// A PC game's box front and backdrop from its launcher's own servers, for the games whose launcher keeps no such
// pictures on this PC: as the console's art comes from the Marketplace when a game brings none (MarketplaceArt).
//
//   Epic            the addresses in the launcher's own catalogue on this PC (EpicSource), on Epic's servers
//   Xbox app        Microsoft's catalogue, asked about the package's family name: its poster and its wide art
//   Microsoft Store the same, for an app that has a poster or box art there
//   GOG             GOG's catalogue, asked about the game's number: its box art and background
//   Steam           Steam's catalogue, by the game's number, when Steam's own folder has no cover of it
//   Rockstar, EA,   their launchers have no catalogue that answers without an account, so Steam's is searched for
//   Ubisoft         the game's name, and the cover is the one of the game there with the same name
//
// What's sent (docs/pc.md, "What the covers send"): the game's id at its own store, to that store, and nothing else;
// of the last three, the game's name as its launcher has it, to Steam. A packaged app's id is its package's family
// name, and is sent only for a package that came from the Store. Only the stores' own servers are asked, by https
// (PcEnvironment.MayFetch). A picture is kept in Data (PcArt\<source>\<id>\), so it's fetched once; a game with none
// isn't asked about again for a week, one whose answer was no use for six hours, and a server that didn't answer or
// wants fewer requests for a minute. Nothing is asked while the debug server's net.offline is on.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services.Files;
using Silverdash360.Services.Media;
using Silverdash360.Services.Sources;

namespace Silverdash360.Services
{
    public static class PcOnlineArt
    {
        private const string Folder = "PcArt";
        private const string MissingSuffix = ".missing";
        private const string LinksFile = "links.txt";
        private const string FailedSuffix = ".failed";
        private const int RecheckDays = 7;
        private const int FailedHours = 6;
        private const int OfflinePauseMs = 60000;
        private const int TimeoutMs = 20000;
        private const int MaxHops = 5;

        // What Get says besides a server's own status.
        private const int NoAnswer = 0;
        private const int BadAnswer = 1;
        private const int Paused = 2;
        private const int TooManyRequests = 429;
        private const int MaxBytes = 8 * 1024 * 1024;

        /// <summary>The setting that turns the downloads off ("0"); on when it's not set.</summary>
        public const string SettingKey = "pc.art.online";

        // The addresses, each with what the tests put in their place (PcEnvironment.Endpoint).
        private const string MicrosoftLookup = "https://displaycatalog.mp.microsoft.com/v7.0/products/lookup?alternateId=PackageFamilyName&market=US&languages=en-US&fieldsTemplate=Details&value=";
        private const string GogProduct = "https://api.gog.com/v2/games/";
        private const string SteamImages = "https://shared.steamstatic.com/store_item_assets/";
        private const string SteamItems = "https://api.steampowered.com/IStoreBrowseService/GetItems/v1?input_json=";
        private const string SteamSearch = "https://store.steampowered.com/api/storesearch/?cc=us&l=en&term=";

        // The sources whose games are looked for at Steam by their names.
        private static readonly string[] ByName = { "rockstar", "ea", "ubisoft" };

        // Words that tell one release of a game from another, which the launchers and Steam don't agree on.
        private static readonly HashSet<string> EditionWords = new HashSet<string>
        {
            "edition", "enhanced", "legacy", "definitive", "remastered", "complete", "standard", "deluxe", "ultimate", "gold", "premium",
            "goty", "game", "of", "the", "year", "hd", "anniversary", "digital", "pc",
        };

        // Redirects are followed here (Get), so that each address on the way is checked.
        private static readonly Lazy<HttpClient> SharedClient = new Lazy<HttpClient>(delegate
        {
            HttpClient made = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromMilliseconds(TimeoutMs) };
            made.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Silverdash360/" + BuildInfo.Version);
            return made;
        });

        private static HttpClient Client { get { return SharedClient.Value; } }

        // The games being asked about now, by their folders, and the servers left alone for a while, by when.
        private static readonly ConcurrentDictionary<string, object> Busy = new ConcurrentDictionary<string, object>();
        private static readonly ConcurrentDictionary<string, long> PausedHosts = new ConcurrentDictionary<string, long>(StringComparer.OrdinalIgnoreCase);

        /// <summary>How many pictures were fetched this run, and how many requests found none or failed.</summary>
        public static int Fetched, Missing, Failed;

        public static bool IsOn
        {
            get { return Settings.ReadNow(SettingKey) != "0"; }
        }

        /// <summary>One of a title's pictures (CustomArt.BoxArt or Background), kept or fetched now; null for none. Blocks.</summary>
        public static byte[] Image(TitleEntry title, string file)
        {
            if (file != CustomArt.BoxArt && file != CustomArt.Background)
            {
                return null;
            }
            foreach (ExecutableItem executable in title.Executables)
            {
                PcGame game = ExecutableScanner.GameOf(executable);
                byte[] picture = game != null ? Image(game, file == CustomArt.BoxArt) : null;
                if (picture != null)
                {
                    return picture;
                }
            }
            return null;
        }

        private static string Safe(string id)
        {
            return new string(id.Select(c => char.IsLetterOrDigit(c) || c == '.' || c == '-' || c == '_' ? c : '_').ToArray());
        }

        // Where a game's pictures are kept. An ID with something a folder's name can't have gets its hash too, as two
        // such IDs can differ only there.
        private static string FolderOf(PcGame game)
        {
            string safe = Safe(game.Id);
            if (safe != game.Id)
            {
                uint hash = 2166136261;
                foreach (char c in game.Id)
                {
                    hash = unchecked((hash ^ c) * 16777619);
                }
                safe += "-" + hash.ToString("x8");
            }
            return Folder + "/" + game.Source + "/" + safe;
        }

        private static bool Recent(FileEntry marker, double hours)
        {
            return marker != null && (DateTime.Now - marker.Modified).TotalHours < hours;
        }

        /// <summary>Whether bytes are a picture: one of the kinds whose size can be read (ImageSize), or a WebP.</summary>
        public static bool IsPicture(byte[] bytes)
        {
            int width, height;
            return bytes != null && bytes.Length > 26 &&
                   (ImageSize.Read(bytes, out width, out height) ||
                    (bytes[0] == 'R' && bytes[1] == 'I' && bytes[2] == 'F' && bytes[3] == 'F' && bytes[8] == 'W' && bytes[9] == 'E' && bytes[10] == 'B' && bytes[11] == 'P'));
        }

        /// <summary>A game's cover or backdrop, kept or fetched now; null for none. Blocks, but only those asking about the same game.</summary>
        public static byte[] Image(PcGame game, bool cover)
        {
            // Of the apps, the packaged ones: the Microsoft Store's, and the Xbox app among the launchers.
            if ((game.IsApp && game.CatalogId == null) || string.IsNullOrEmpty(game.Id) || !Known(game))
            {
                return null;
            }
            string folder = FolderOf(game);
            string path = folder + "/" + (cover ? "cover" : "background");
            // One request about a game at a time, as its two pictures share what the catalogue said (links.txt);
            // other games' go on meanwhile.
            lock (Busy.GetOrAdd(folder, f => new object()))
            {
                byte[] kept;
                FileEntry missing, failed;
                lock (AppStorage.Lock)
                {
                    kept = AppStorage.ReadBytes(path);
                    missing = AppStorage.Stat(path + MissingSuffix);
                    failed = AppStorage.Stat(path + FailedSuffix);
                }
                if (kept != null && IsPicture(kept))
                {
                    return kept;
                }
                if (kept != null)
                {
                    // Something else an answer once had, kept before pictures were checked.
                    AppStorage.Delete(path);
                }
                if (!IsOn || Http.OfflineMode != null || Recent(missing, RecheckDays * 24) || Recent(failed, FailedHours))
                {
                    return null;
                }
                int status;
                string url = Address(game, cover, folder, out status);
                byte[] body = url != null ? Get(url, out status) : null;
                if (body != null && !IsPicture(body))
                {
                    body = null;
                    status = BadAnswer;
                }
                if (body != null)
                {
                    Interlocked.Increment(ref Fetched);
                    lock (AppStorage.Lock)
                    {
                        AppStorage.WriteBytes(path, body, null);
                    }
                    return body;
                }
                if (status == 200 || status == 404)
                {
                    // The store has no such picture of it.
                    Interlocked.Increment(ref Missing);
                    lock (AppStorage.Lock)
                    {
                        AppStorage.WriteBytes(path + MissingSuffix, new byte[0], null);
                    }
                }
                else if (status == NoAnswer || status == Paused || status == TooManyRequests)
                {
                    // The store's server isn't answering, or wants fewer requests: that server is left alone for a
                    // while (Get), and nothing is noted about this game.
                    if (status != Paused)
                    {
                        Interlocked.Increment(ref Failed);
                    }
                }
                else
                {
                    // An answer about this game that's no use: an error, something that isn't a picture or the
                    // catalogue's answer, or too large. Other games are still asked about; this one again later.
                    Interlocked.Increment(ref Failed);
                    Log.Write("PC art: {0} for a {1} game's picture; asking about it again in {2} h", status == BadAnswer ? "a bad answer" : status.ToString(), game.Source, FailedHours);
                    lock (AppStorage.Lock)
                    {
                        AppStorage.WriteBytes(path + FailedSuffix, new byte[0], null);
                    }
                }
                return null;
            }
        }

        // Whether there's somewhere to ask about a source's game. A packaged app is asked about only when it came
        // from the Store (its family name is nobody else's to know), and a game is looked for by its name only when
        // the name is its launcher's own for it, not its folder's.
        private static bool Known(PcGame game)
        {
            if (game.Source == "xbox" || game.Source == "store")
            {
                return game.InCatalog;
            }
            if (ByName.Contains(game.Source))
            {
                return !game.NameIsFolder;
            }
            return game.CoverUrl != null || game.BackgroundUrl != null || game.Source == "gog" || game.Source == "steam";
        }

        // Where a picture is: what the source said, or what the store's catalogue says (asked once for both pictures and
        // kept). Null with status 200 when the store has none; another status when it couldn't be asked.
        private static string Address(PcGame game, bool cover, string folder, out int status)
        {
            status = 200;
            string given = cover ? game.CoverUrl : game.BackgroundUrl;
            if (given != null)
            {
                return given;
            }
            PcEnvironment pc = PcEnvironment.Current;
            string links;
            lock (AppStorage.Lock)
            {
                links = AppStorage.ReadText(folder + "/" + LinksFile);
                // What a store didn't have is asked about again when the picture is (RecheckDays): it may have it by
                // then, or the game may be found under its name.
                FileEntry kept = links != null ? AppStorage.Stat(folder + "/" + LinksFile) : null;
                if (kept != null && (DateTime.Now - kept.Modified).TotalDays >= RecheckDays && links.Split('\n').Count(l => l.Trim().Length > 0) < 2)
                {
                    links = null;
                }
            }
            if (links == null)
            {
                string[] found;
                try
                {
                    found = game.Source == "xbox" || game.Source == "store"
                    ? Microsoft(pc.Endpoint("microsoft", MicrosoftLookup) + Uri.EscapeDataString(game.CatalogId ?? game.Id), out status)
                    : game.Source == "gog" ? Gog(pc.Endpoint("gog", GogProduct) + Uri.EscapeDataString(game.Id), out status)
                    : game.Source == "steam" ? Steam(pc, game.Id, out status)
                    : ByName.Contains(game.Source) ? SteamByName(pc, game.Name, out status)
                    : new string[2];
                }
                catch (Exception e)
                {
                    // Not the catalogue's answer: a page of a network that wants a sign-in, say, or JSON that isn't
                    // made as the catalogue's is. Asked again later.
                    Log.Write("PC art: an answer about a {0} game that isn't the catalogue's: {1}", game.Source, e.Message);
                    status = BadAnswer;
                    return null;
                }
                if (found == null)
                {
                    return null;
                }
                links = (found[0] ?? "") + "\n" + (found[1] ?? "");
                lock (AppStorage.Lock)
                {
                    AppStorage.WriteText(folder + "/" + LinksFile, links);
                }
            }
            string[] lines = links.Split('\n');
            string link = lines.Length > (cover ? 0 : 1) ? lines[cover ? 0 : 1].Trim() : "";
            return link.Length > 0 ? link : null;
        }

        // Microsoft's catalogue: the product's pictures, each with what it's for. The poster is a box front; the cover
        // of a product with none is its square box art.
        private static string[] Microsoft(string url, out int status)
        {
            byte[] body = Get(url, out status);
            if (body == null)
            {
                return status == 404 ? new string[2] : null;
            }
            Dictionary<string, string> pictures = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (JsonDocument document = JsonDocument.Parse(body))
            {
                JsonElement products, localized, images;
                if (document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("Products", out products) &&
                    products.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement product in products.EnumerateArray())
                    {
                        if (product.ValueKind != JsonValueKind.Object || !product.TryGetProperty("LocalizedProperties", out localized) || localized.ValueKind != JsonValueKind.Array)
                        {
                            continue;
                        }
                        foreach (JsonElement language in localized.EnumerateArray())
                        {
                            if (language.ValueKind != JsonValueKind.Object || !language.TryGetProperty("Images", out images) || images.ValueKind != JsonValueKind.Array)
                            {
                                continue;
                            }
                            foreach (JsonElement image in images.EnumerateArray().Where(i => i.ValueKind == JsonValueKind.Object))
                            {
                                string purpose = Text(image, "ImagePurpose"), address = Text(image, "Uri");
                                if (purpose != null && address != null && !pictures.ContainsKey(purpose))
                                {
                                    pictures[purpose] = address.StartsWith("//") ? "https:" + address : address;
                                }
                            }
                        }
                    }
                }
            }
            string cover, background;
            if (!pictures.TryGetValue("Poster", out cover) && !pictures.TryGetValue("BoxArt", out cover))
            {
                cover = null;
            }
            if (!pictures.TryGetValue("SuperHeroArt", out background) && !pictures.TryGetValue("TitledHeroArt", out background))
            {
                background = null;
            }
            // The size the dashboard draws them at most, not the store's largest.
            return new[] { Sized(cover, 600), Sized(background, 1280) };
        }

        private static string Sized(string address, int width)
        {
            return address == null || address.Contains("?") || !address.Contains("store-images") ? address : address + "?w=" + width + "&q=85";
        }

        // Steam's catalogue: where its servers have a game's tall cover and its wide picture, which newer games have
        // under names of their own.
        private static string[] Steam(PcEnvironment pc, string id, out int status)
        {
            uint app;
            if (!uint.TryParse(id, out app))
            {
                status = 404;
                return new string[2];
            }
            string ask = "{\"ids\":[{\"appid\":" + app + "}],\"context\":{\"country_code\":\"US\",\"language\":\"english\"},\"data_request\":{\"include_assets\":true}}";
            byte[] body = Get(pc.Endpoint("steamitems", SteamItems) + Uri.EscapeDataString(ask), out status);
            if (body == null)
            {
                return status == 404 ? new string[2] : null;
            }
            using (JsonDocument document = JsonDocument.Parse(body))
            {
                JsonElement response, items, assets;
                if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty("response", out response) || response.ValueKind != JsonValueKind.Object ||
                    !response.TryGetProperty("store_items", out items) || items.ValueKind != JsonValueKind.Array)
                {
                    return new string[2];
                }
                foreach (JsonElement item in items.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("assets", out assets) || assets.ValueKind != JsonValueKind.Object)
                    {
                        continue;
                    }
                    string format = Text(assets, "asset_url_format");
                    if (format == null || !format.Contains("${FILENAME}"))
                    {
                        continue;
                    }
                    string images = pc.Endpoint("steam", SteamImages);
                    string cover = Text(assets, "library_capsule"), background = Text(assets, "library_hero");
                    return new[]
                    {
                        cover != null ? images + format.Replace("${FILENAME}", cover) : null,
                        background != null ? images + format.Replace("${FILENAME}", background) : null,
                    };
                }
            }
            return new string[2];
        }

        // A game of a launcher with no catalogue to ask: the game Steam's search finds under the same name, when
        // there is one. Add-ons and other games that only begin alike aren't taken.
        private static string[] SteamByName(PcEnvironment pc, string name, out int status)
        {
            name = Spelled(name);
            string wanted = Plain(name);
            if (wanted.Length == 0)
            {
                status = 404;
                return new string[2];
            }
            // Searched without the marks of a trade mark, which the search doesn't look past.
            string term = string.Join(" ", new string(name.Select(c => c == '\u2122' || c == '\u00AE' || c == '\u00A9' ? ' ' : c).ToArray())
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            byte[] body = Get(pc.Endpoint("steamsearch", SteamSearch) + Uri.EscapeDataString(term), out status);
            if (body == null)
            {
                return status == 404 ? new string[2] : null;
            }
            string id = null;
            using (JsonDocument document = JsonDocument.Parse(body))
            {
                JsonElement items, number;
                if (document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("items", out items) &&
                    items.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement item in items.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.Object && Text(item, "type") == "app" && Plain(Text(item, "name") ?? "") == wanted &&
                            item.TryGetProperty("id", out number) && number.ValueKind == JsonValueKind.Number)
                        {
                            id = number.GetRawText();
                            break;
                        }
                    }
                }
            }
            return id != null ? Steam(pc, id, out status) : new string[2];
        }

        // A launcher's short name for a series spelled out, as Steam has it.
        private static string Spelled(string name)
        {
            foreach (string[] series in new[] { new[] { "GTA", "Grand Theft Auto" }, new[] { "RDR", "Red Dead Redemption" } })
            {
                if (name.StartsWith(series[0], StringComparison.OrdinalIgnoreCase) && (name.Length == series[0].Length || !char.IsLetterOrDigit(name[series[0].Length])))
                {
                    return series[1] + name.Substring(series[0].Length);
                }
            }
            return name;
        }

        /// <summary>A game's name as it's compared: its letters and digits in lower case, without the marks and the words that name an edition.</summary>
        public static string Plain(string name)
        {
            string[] words = new string(name.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : c == '\'' || c == '\u2019' ? '\0' : ' ').ToArray())
                .Replace("\0", "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", words.Where(w => !EditionWords.Contains(w)).ToArray());
        }

        private static string[] Gog(string url, out int status)
        {
            byte[] body = Get(url, out status);
            if (body == null)
            {
                return status == 404 ? new string[2] : null;
            }
            using (JsonDocument document = JsonDocument.Parse(body))
            {
                JsonElement links;
                if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty("_links", out links) || links.ValueKind != JsonValueKind.Object)
                {
                    return new string[2];
                }
                return new[] { Link(links, "boxArtImage"), Link(links, "galaxyBackgroundImage") ?? Link(links, "backgroundImage") };
            }
        }

        private static string Link(JsonElement links, string name)
        {
            JsonElement link;
            return links.TryGetProperty(name, out link) && link.ValueKind == JsonValueKind.Object ? Text(link, "href") : null;
        }

        private static string Text(JsonElement item, string name)
        {
            JsonElement value;
            return item.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        }

        // A GET's body; null with the status when it isn't 200, or with NoAnswer, Paused or BadAnswer. Only the stores'
        // own servers are asked (PcEnvironment.MayFetch), wherever the address came from and wherever an answer sends
        // on to. A server that didn't answer, or wants fewer requests, isn't asked again for a minute.
        private static byte[] Get(string url, out int status)
        {
            PcEnvironment pc = PcEnvironment.Current;
            for (int hop = 0; hop < MaxHops; hop++)
            {
                Uri address;
                if (!Uri.TryCreate(url, UriKind.Absolute, out address) || !pc.MayFetch(address))
                {
                    Log.Write("PC art: {0} isn't one of the stores' servers, and isn't asked", HostOf(url));
                    status = 404;
                    return null;
                }
                long since;
                if (PausedHosts.TryGetValue(address.Host, out since) && Environment.TickCount64 - since < OfflinePauseMs)
                {
                    status = Paused;
                    return null;
                }
                try
                {
                    using (CancellationTokenSource timeout = new CancellationTokenSource(TimeoutMs))
                    using (HttpResponseMessage response = Client.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, timeout.Token).GetAwaiter().GetResult())
                    {
                        status = (int)response.StatusCode;
                        if (status >= 300 && status < 400 && status != 304 && response.Headers.Location != null)
                        {
                            url = new Uri(address, response.Headers.Location).AbsoluteUri;
                            continue;
                        }
                        if (status == TooManyRequests)
                        {
                            PausedHosts[address.Host] = Environment.TickCount64;
                            Log.Write("PC art: {0} wants fewer requests; asking it again in {1} s", address.Host, OfflinePauseMs / 1000);
                        }
                        if (status != 200)
                        {
                            return null;
                        }
                        long? length = response.Content.Headers.ContentLength;
                        if (length.HasValue && length.Value > MaxBytes)
                        {
                            status = BadAnswer;
                            return null;
                        }
                        try
                        {
                            response.Content.LoadIntoBufferAsync(MaxBytes, timeout.Token).GetAwaiter().GetResult();
                        }
                        catch (HttpRequestException)
                        {
                            // More than a picture is.
                            status = BadAnswer;
                            return null;
                        }
                        return response.Content.ReadAsByteArrayAsync(timeout.Token).GetAwaiter().GetResult();
                    }
                }
                catch (Exception e)
                {
                    PausedHosts[address.Host] = Environment.TickCount64;
                    Log.Write("PC art: no answer from {0}: {1}; asking it again in {2} s", address.Host, e.GetBaseException().Message, OfflinePauseMs / 1000);
                    status = NoAnswer;
                    return null;
                }
            }
            status = BadAnswer;
            return null;
        }

        private static string HostOf(string url)
        {
            Uri address;
            return Uri.TryCreate(url, UriKind.Absolute, out address) ? address.Host : "an address that isn't one";
        }
    }
}
