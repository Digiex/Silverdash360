using System.Linq;
using Silverdash360.Core;

namespace Silverdash360.Debugging
{
    /// <summary>The language: the one shown, the one picked, the console's, and the translations there are.</summary>
    public sealed class LanguageCommands : IDebugCommands
    {
        public void Register(DebugCommandSet commands)
        {
            commands.Add("lang.state", "", "The language shown, the one picked, the console's, and the translations beside default.xex.",
                         r => UiThread.Invoke(() => State()));
            commands.Add("lang.get", "<key>", "A string in the language shown.", r => new JsonObject
            {
                { "key", r.Arg(0, "key", true) },
                { "text", Strings.Get(r.Arg(0, "key", true)) },
                { "has", Strings.Has(r.Arg(0, "key", true)) },
            });
            commands.Add("lang.pick", "<code|console>",
                         "Picks a language, as settings does, without starting again: it shows at the next start.",
                         r => UiThread.Invoke(() =>
                         {
                             string code = r.Arg(0, "code", true);
                             bool changes = Languages.Pick(code == "console" ? null : code);
                             return new JsonObject { { "picked", Languages.Picked }, { "changesAtNextStart", changes } };
                         }));
        }

        private static JsonObject State()
        {
            return new JsonObject
            {
                { "language", Strings.Language },
                { "name", Languages.NameOf(Strings.Language) },
                { "picked", Languages.Picked },
                { "console", Languages.ConsoleLanguage },
                { "country", Languages.ConsoleCountry },
                { "forConsole", Languages.ForConsole() },
#if !AVALONIA
                { "controls", Microsoft.Xbox.Controls.Localization.Culture != null ? Microsoft.Xbox.Controls.Localization.Culture.Name : null },
#endif
                { "strings", Strings.Keys.Count },
                { "translated", Strings.TranslatedKeys.Count },
                { "available", Languages.Available().Select(l => new JsonObject { { "code", l.Code }, { "name", l.Name } }).ToList() },
            };
        }
    }
}
