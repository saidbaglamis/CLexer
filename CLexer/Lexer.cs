using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLexer
{
    public class Lexer
    {
        private readonly string _text;
        private readonly HashSet<string> _keywords;
        private int _pos;
        private int _line = 1;
        private int _col = 1;

        public Lexer(string text, HashSet<string> keywords)
        {
            _text = text ?? "";
            _keywords = keywords ?? new HashSet<string>();
        }

        public List<Token> Tokenize()
        {
            var tokens = new List<Token>();
            while (_pos < _text.Length)
            {
                SkipWhitespace();
                if (_pos >= _text.Length) break;
                int startLine = _line, startCol = _col;
                char c = Current();
                if (char.IsLetter(c) || c == '_')
                {
                    string ident = ReadIdentifier();
                    var kind = _keywords.Contains(ident) ? TokenKind.Keyword : TokenKind.Identifier;
                    tokens.Add(new Token(kind, ident, startLine, startCol));
                    continue;
                }
                if (char.IsDigit(c))
                {
                    string number = ReadNumber(out bool isFloat);
                    tokens.Add(new Token(isFloat ? TokenKind.NumberFloat : TokenKind.NumberInteger, number, startLine, startCol));
                    continue;
                }
                if (c == '"')
                {
                    string s = ReadString();
                    tokens.Add(new Token(TokenKind.String, s, startLine, startCol));
                    continue;
                }
                if (c == '\'')
                {
                    string ch = ReadChar();
                    tokens.Add(new Token(TokenKind.Char, ch, startLine, startCol));
                    continue;
                }
                if (TryReadOperator(out string op))
                {
                    tokens.Add(new Token(TokenKind.Operator, op, startLine, startCol));
                    continue;
                }
                if (IsDelimiter(c))
                {
                    Advance();
                    tokens.Add(new Token(TokenKind.Delimiter, c.ToString(), startLine, startCol));
                    continue;
                }
                Advance();
                tokens.Add(new Token(TokenKind.Unknown, c.ToString(), startLine, startCol));
            }
            return tokens;
        }

        private char Current() => _text[_pos];
        private char NextChar() => _pos + 1 < _text.Length ? _text[_pos + 1] : '\0';

        private void Advance()
        {
            if (_pos >= _text.Length) return;
            char c = _text[_pos++];
            if (c == '\r')
            {
                if (_pos < _text.Length && _text[_pos] == '\n') _pos++;
                _line++;
                _col = 1;
            }
            else if (c == '\n')
            {
                _line++;
                _col = 1;
            }
            else
            {
                _col++;
            }
        }

        private void SkipWhitespace()
        {
            while (_pos < _text.Length)
            {
                char c = Current();
                if (char.IsWhiteSpace(c)) Advance(); else break;
            }
        }

        private string ReadIdentifier()
        {
            int start = _pos;
            Advance();
            while (_pos < _text.Length)
            {
                char c = Current();
                if (char.IsLetterOrDigit(c) || c == '_') Advance(); else break;
            }
            return _text.Substring(start, _pos - start);
        }

        private string ReadNumber(out bool isFloat)
        {
            int start = _pos;
            isFloat = false;
            while (_pos < _text.Length && char.IsDigit(Current())) Advance();
            if (_pos < _text.Length && Current() == '.' && char.IsDigit(NextChar()))
            {
                isFloat = true;
                Advance();
                while (_pos < _text.Length && char.IsDigit(Current())) Advance();
            }
            return _text.Substring(start, _pos - start);
        }

        private string ReadString()
        {
            var sb = new StringBuilder();
            Advance();
            sb.Append('"');
            while (_pos < _text.Length)
            {
                char c = Current();
                sb.Append(c);
                Advance();
                if (c == '"' && sb.Length > 1 && sb[sb.Length - 2] != '\\') break;
            }
            return sb.ToString();
        }

        private string ReadChar()
        {
            var sb = new StringBuilder();
            Advance();
            sb.Append('\'');
            while (_pos < _text.Length)
            {
                char c = Current();
                sb.Append(c);
                Advance();
                if (c == '\'' && sb.Length > 1 && sb[sb.Length - 2] != '\\') break;
            }
            return sb.ToString();
        }

        private bool TryReadOperator(out string op)
        {
            op = "";
            char c = Current();
            char n = NextChar();
            if ((c == '=' && n == '=') || (c == '!' && n == '=') || (c == '<' && n == '=') || (c == '>' && n == '=') || (c == '&' && n == '&') || (c == '|' && n == '|') || (c == '+' && n == '+') || (c == '-' && n == '-'))
            {
                op = new string(new[] { c, n });
                Advance();
                Advance();
                return true;
            }
            if (c == '+' || c == '-' || c == '*' || c == '/' || c == '%' || c == '=' || c == '<' || c == '>' || c == '!')
            {
                op = c.ToString();
                Advance();
                return true;
            }
            return false;
        }

        private bool IsDelimiter(char c) => c == ';' || c == ',' || c == '(' || c == ')' || c == '{' || c == '}' || c == '[' || c == ']';
    }
}
