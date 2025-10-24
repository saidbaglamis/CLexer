using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLexer
{
    public static class Preprocessor
    {
        public static string Run(string code)
        {
            var defines = ExtractDefines(code);
            var substituted = ReplaceMacrosOutsideLiterals(code, defines);
            var noDirectives = RemoveDirectiveLines(substituted);
            var noComments = RemoveComments(noDirectives);
            return noComments;
        }

        static Dictionary<string, string> ExtractDefines(string code)
        {
            var dict = new Dictionary<string, string>();
            using var sr = new StringReader(code);
            string? line;
            while ((line = sr.ReadLine()) != null)
            {
                var t = line.Trim();
                if (t.StartsWith("#define "))
                {
                    var rest = t.Substring(8).Trim();
                    if (rest.Length == 0) continue;
                    var (name, value) = SplitOnce(rest);
                    if (!string.IsNullOrEmpty(name)) dict[name] = value;
                }
            }
            return dict;
        }

        static (string, string) SplitOnce(string s)
        {
            int i = 0;
            while (i < s.Length && !char.IsWhiteSpace(s[i])) i++;
            var name = s.Substring(0, i);
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
            var value = i < s.Length ? s.Substring(i) : "";
            return (name, value);
        }

        static string ReplaceMacrosOutsideLiterals(string code, Dictionary<string, string> dict)
        {
            var sb = new StringBuilder();
            bool inStr = false, inChar = false;
            int i = 0;
            while (i < code.Length)
            {
                char c = code[i];
                if (!inStr && !inChar && (char.IsLetterOrDigit(c) || c == '_'))
                {
                    int start = i;
                    while (i < code.Length && (char.IsLetterOrDigit(code[i]) || code[i] == '_')) i++;
                    var word = code.Substring(start, i - start);
                    if (dict.TryGetValue(word, out var val)) sb.Append(val); else sb.Append(word);
                    continue;
                }
                if (c == '"' && !inChar)
                {
                    if (!inStr) inStr = true; else if (i == 0 || code[i - 1] != '\\') inStr = false;
                    sb.Append(c);
                    i++;
                    continue;
                }
                if (c == '\'' && !inStr)
                {
                    if (!inChar) inChar = true; else if (i == 0 || code[i - 1] != '\\') inChar = false;
                    sb.Append(c);
                    i++;
                    continue;
                }
                sb.Append(c);
                i++;
            }
            return sb.ToString();
        }

        static string RemoveDirectiveLines(string code)
        {
            var sb = new StringBuilder();
            using var sr = new StringReader(code);
            string? line;
            bool first = true;
            while ((line = sr.ReadLine()) != null)
            {
                var t = line.TrimStart();
                if (t.StartsWith("#define") || t.StartsWith("#include")) continue;
                if (!first) sb.AppendLine();
                sb.Append(line);
                first = false;
            }
            return sb.ToString();
        }

        static string RemoveComments(string code)
        {
            var sb = new StringBuilder();
            bool inStr = false, inChar = false, inLine = false, inBlock = false;
            for (int i = 0; i < code.Length; i++)
            {
                char c = code[i];
                char n = i + 1 < code.Length ? code[i + 1] : '\0';
                if (inLine)
                {
                    if (c == '\n') { sb.Append(c); inLine = false; }
                    continue;
                }
                if (inBlock)
                {
                    if (c == '\n') sb.Append(c);
                    if (c == '*' && n == '/') { i++; inBlock = false; }
                    continue;
                }
                if (!inStr && !inChar && c == '/' && n == '/') { i++; inLine = true; continue; }
                if (!inStr && !inChar && c == '/' && n == '*') { i++; inBlock = true; continue; }
                if (c == '"' && !inChar)
                {
                    bool escaped = i > 0 && code[i - 1] == '\\';
                    if (!escaped) inStr = !inStr;
                    sb.Append(c);
                    continue;
                }
                if (c == '\'' && !inStr)
                {
                    bool escaped = i > 0 && code[i - 1] == '\\';
                    if (!escaped) inChar = !inChar;
                    sb.Append(c);
                    continue;
                }
                sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
