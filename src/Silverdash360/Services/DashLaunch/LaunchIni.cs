// DashLaunch's launch.ini, read and written as DashLaunch itself reads it (cOzInABox/dashLaunch, dll/iniparse.c): a
// name is found wherever it first stands before an "=", whatever section it's under; a ";" starts a comment; and only
// letters, digits, spaces and . ; [ ] _ - = \ : ( ) $ count, anything else ending the value. The file is kept line by
// line, so what isn't changed (comments, order, other names, line endings) is written back as it was.
using System;
using System.Collections.Generic;
using System.Text;

namespace Silverdash360.Services.DashLaunch
{
    public sealed class LaunchIni
    {
        private readonly List<string> lines = new List<string>();
        private string newline = "\r\n";
        private bool endsWithNewline = true;

        /// <summary>A file with nothing in it.</summary>
        public LaunchIni()
        {
        }

        /// <summary>Whether DashLaunch reads the file at all: it refuses one that starts as UTF-16 or with 0xFF.</summary>
        public static bool Readable(byte[] bytes)
        {
            return bytes.Length < 2 || (bytes[0] != 0xFF && bytes[1] != 0xFF);
        }

        public static LaunchIni Parse(byte[] bytes)
        {
            // Latin-1 keeps every byte as it is, so a comment in another encoding is written back unchanged.
            string text = Encoding.Latin1.GetString(bytes);
            LaunchIni ini = new LaunchIni();
            if (text.Length == 0)
            {
                return ini;
            }
            ini.newline = text.Contains("\r\n") ? "\r\n" : text.Contains("\n") ? "\n" : "\r\n";
            ini.endsWithNewline = text.EndsWith("\n");
            string[] parts = text.Split('\n');
            int count = ini.endsWithNewline ? parts.Length - 1 : parts.Length;
            for (int i = 0; i < count; i++)
            {
                ini.lines.Add(parts[i]);
            }
            return ini;
        }

        public byte[] ToBytes()
        {
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < lines.Count; i++)
            {
                text.Append(lines[i]);
                if (i < lines.Count - 1 || endsWithNewline)
                {
                    text.Append('\n');
                }
            }
            return Encoding.Latin1.GetBytes(text.ToString());
        }

        /// <summary>Whether DashLaunch takes every character of a value: one it doesn't ends the value there.</summary>
        public static bool ValidValue(string value)
        {
            foreach (char c in value)
            {
                bool ok = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') ||
                          c == '.' || c == '[' || c == ']' || c == '_' || c == '-' || c == ' ' || c == '=' ||
                          c == '\\' || c == ':' || c == '(' || c == ')' || c == '$';
                if (!ok)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>A name's value, as DashLaunch finds it; null when the file doesn't have the name, "" when it has
        /// it with nothing after the "=".</summary>
        public string Get(string name)
        {
            int at, from, to;
            return Find(name, out at, out from, out to) ? lines[at].Substring(from, to - from) : null;
        }

        /// <summary>Sets a name's value where the name stands; a name the file hasn't got goes at the end of its
        /// section, which is added when it isn't there either.</summary>
        public void Set(string name, string value, string section)
        {
            if (!ValidValue(value))
            {
                throw new ArgumentException(Silverdash360.Core.Strings.Format("DashLaunch.Error.BadCharacters", value));
            }
            int at, from, to;
            if (Find(name, out at, out from, out to))
            {
                string line = lines[at];
                // What follows the value (spaces, the line's end, a comment) stays.
                string before = line.Substring(0, from);
                if (!before.EndsWith(" ") && !before.EndsWith("\t") && value.Length > 0)
                {
                    before += " ";
                }
                lines[at] = before + value + line.Substring(to);
                return;
            }
            string carriage = newline == "\r\n" ? "\r" : "";
            string added = name + " = " + value + carriage;
            int header = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                string code = Code(lines[i]).Trim();
                if (code.StartsWith("[") && code.EndsWith("]") &&
                    string.Equals(code.Substring(1, code.Length - 2).Trim(), section, StringComparison.OrdinalIgnoreCase))
                {
                    header = i;
                    break;
                }
            }
            if (header < 0)
            {
                if (lines.Count > 0 && !endsWithNewline)
                {
                    lines[lines.Count - 1] += carriage;
                }
                if (lines.Count > 0 && Code(lines[lines.Count - 1]).Trim().Length > 0)
                {
                    lines.Add(carriage);
                }
                lines.Add("[" + section + "]" + carriage);
                lines.Add(added);
                endsWithNewline = true;
                return;
            }
            // After the section's last name, before the blank lines and comments that lead into the next section.
            int last = header;
            for (int i = header + 1; i < lines.Count; i++)
            {
                string code = Code(lines[i]).Trim();
                if (code.StartsWith("["))
                {
                    break;
                }
                if (code.Length > 0)
                {
                    last = i;
                }
            }
            if (last == lines.Count - 1 && !endsWithNewline)
            {
                lines[last] += carriage;
                endsWithNewline = true;
            }
            lines.Insert(last + 1, added);
        }

        // A line without its comment and line end.
        private static string Code(string line)
        {
            int comment = line.IndexOf(';');
            string code = comment >= 0 ? line.Substring(0, comment) : line;
            return code.TrimEnd('\r');
        }

        // Where a name's value is: the line, and the value's first character and the one after its last. As
        // DashLaunch: the first place the name stands, in any case, followed by spaces and "=", comments left out.
        private bool Find(string name, out int at, out int from, out int to)
        {
            for (at = 0; at < lines.Count; at++)
            {
                string code = Code(lines[at]);
                for (int i = code.IndexOf(name, StringComparison.OrdinalIgnoreCase); i >= 0;
                     i = code.IndexOf(name, i + 1, StringComparison.OrdinalIgnoreCase))
                {
                    int p = i + name.Length;
                    while (p < code.Length && code[p] == ' ')
                    {
                        p++;
                    }
                    if (p >= code.Length || code[p] != '=')
                    {
                        continue;
                    }
                    p++;
                    while (p < code.Length && code[p] == ' ')
                    {
                        p++;
                    }
                    from = p;
                    // The value ends at the first character DashLaunch doesn't take, and loses the spaces at its end.
                    to = from;
                    while (to < code.Length && ValidValue(code[to].ToString()))
                    {
                        to++;
                    }
                    while (to > from && code[to - 1] == ' ')
                    {
                        to--;
                    }
                    return true;
                }
            }
            from = to = 0;
            return false;
        }
    }
}
