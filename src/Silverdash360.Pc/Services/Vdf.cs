using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Silverdash360.Services
{
    /// <summary>
    /// A key of one of Steam's text files (VDF): "key" "value", or "key" and
    /// more keys in braces. Keys are matched whatever their case.
    /// </summary>
    public sealed class Vdf
    {
        private const int MaxDepth = 32;

        public string Key;
        public string Value;
        public List<Vdf> Children = new List<Vdf>();

        public string Get(string key)
        {
            Vdf child = Children.FirstOrDefault(c => string.Equals(c.Key, key, StringComparison.OrdinalIgnoreCase));
            return child != null ? child.Value : null;
        }

        /// <summary>A file's outermost key; null when the file isn't there or has none.</summary>
        public static Vdf Read(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }
            // Steam writes these while this reads them.
            using (FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (StreamReader reader = new StreamReader(file, Encoding.UTF8))
            {
                return Parse(reader.ReadToEnd());
            }
        }

        public static Vdf Parse(string text)
        {
            int at = 0;
            Vdf root = new Vdf();
            ReadKeys(text, ref at, root, 0);
            return root.Children.FirstOrDefault();
        }

        private static void ReadKeys(string text, ref int at, Vdf parent, int depth)
        {
            if (depth > MaxDepth)
            {
                throw new FormatException("keys nested too deep");
            }
            while (true)
            {
                bool brace;
                string key = Token(text, ref at, out brace);
                if (key == null || (brace && key == "}"))
                {
                    if (key == null && depth > 0)
                    {
                        // A file cut short, as one being written is: what's in it can't be trusted.
                        throw new FormatException("the file ends early");
                    }
                    return;
                }
                if (brace)
                {
                    throw new FormatException("braces without a key");
                }
                Vdf child = new Vdf { Key = key };
                string next = Token(text, ref at, out brace);
                if (next == null || (brace && next == "}"))
                {
                    throw new FormatException("a key without a value");
                }
                if (brace)
                {
                    ReadKeys(text, ref at, child, depth + 1);
                }
                else
                {
                    child.Value = next;
                }
                parent.Children.Add(child);
            }
        }

        // The next brace, word or quoted text; null at the end.
        private static string Token(string text, ref int at, out bool brace)
        {
            brace = false;
            while (at < text.Length)
            {
                if (char.IsWhiteSpace(text[at]) || text[at] == '\uFEFF')
                {
                    at++;
                }
                else if (text[at] == '/' && at + 1 < text.Length && text[at + 1] == '/')
                {
                    while (at < text.Length && text[at] != '\n')
                    {
                        at++;
                    }
                }
                else
                {
                    break;
                }
            }
            if (at >= text.Length)
            {
                return null;
            }
            char first = text[at];
            if (first == '{' || first == '}')
            {
                at++;
                brace = true;
                return first.ToString();
            }
            StringBuilder token = new StringBuilder();
            if (first != '"')
            {
                while (at < text.Length && !char.IsWhiteSpace(text[at]) && text[at] != '{' && text[at] != '}' && text[at] != '"')
                {
                    token.Append(text[at++]);
                }
                return token.ToString();
            }
            at++;
            while (at < text.Length && text[at] != '"')
            {
                char c = text[at++];
                if (c == '\\' && at < text.Length)
                {
                    c = text[at++];
                    c = c == 'n' ? '\n' : c == 't' ? '\t' : c;
                }
                token.Append(c);
            }
            if (at >= text.Length)
            {
                throw new FormatException("the file ends early");
            }
            at++;
            return token.ToString();
        }
    }
}
