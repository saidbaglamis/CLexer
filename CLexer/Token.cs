using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLexer
{
    public enum TokenKind
    {
        Keyword,
        Identifier,
        NumberInteger,
        NumberFloat,
        String,
        Char,
        Operator,
        Delimiter,
        Unknown
    }

    public record Token(TokenKind Kind, string Lexeme, int Line, int Column);
}
