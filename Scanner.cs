using System.Globalization;
using static CraftingInterpreters.Lox.TokenType;

namespace CraftingInterpreters.Lox;

class Scanner(string source)
{
    private readonly List<Token> tokens = new();
    private int start = 0;
    private int current = 0;
    private int line = 1;

    private static readonly Dictionary<string, TokenType> keywords = new(StringComparer.Ordinal)
    {
        { "and", And },
        { "class", Class },
        { "else", Else },
        { "false", False },
        { "for", For },
        { "fun", Fun },
        { "if", If },
        { "nil", Nil },
        { "or", Or },
        { "print", Print },
        { "return", Return },
        { "super", Super },
        { "this", This },
        { "true", True },
        { "var", Var },
        { "while", While },
    };

    public List<Token> ScanTokens()
    {
        while (!IsAtEnd())
        {
            start = current;
            ScanToken();
        }
        tokens.Add(new Token(Eof, "", null, line));
        return tokens;
    }

    private void ScanToken()
    {
        char c = Advance();
        switch (c)
        {
            case '(': AddToken(LeftParen); break;
            case ')': AddToken(RightParen); break;
            case '{': AddToken(LeftBrace); break;
            case '}': AddToken(RightBrace); break;
            case ',': AddToken(Comma); break;
            case '.': AddToken(Dot); break;
            case '-': AddToken(Minus); break;
            case '+': AddToken(Plus); break;
            case ';': AddToken(Semicolon); break;
            case '*': AddToken(Star); break;
            case '!': AddToken(Match('=') ? BangEqual : Bang); break;
            case '=': AddToken(Match('=') ? EqualEqual : Equal); break;
            case '<': AddToken(Match('=') ? LessEqual : Less); break;
            case '>': AddToken(Match('=') ? GreaterEqual : Greater); break;
            case '/':
                if (Match('/'))
                    while (Peek() != '\n' && !IsAtEnd()) Advance();
                else
                    AddToken(Slash);
                break;
            case ' ': case '\r': case '\t': break;
            case '\n': line++; break;
            case '"': ScanString(); break;
            default:
                if (IsDigit(c)) ScanNumber();
                else if (IsAlpha(c)) ScanIdentifier();
                else Lox.Error(line, "Unexpected character.");
                break;
        }
    }

    private void ScanIdentifier()
    {
        while (IsAlphaNumeric(Peek())) Advance();
        string text = source.Substring(start, current - start);
        if (keywords.TryGetValue(text, out TokenType type))
            AddToken(type);
        else
            AddToken(Identifier, null);
    }

    private void ScanNumber()
    {
        while (IsDigit(Peek())) Advance();
        if (Peek() == '.' && IsDigit(PeekNext()))
        {
            Advance(); // точка
            while (IsDigit(Peek())) Advance();
        }
        AddToken(Number, double.Parse(source.Substring(start, current - start), CultureInfo.InvariantCulture));
    }

    private bool Match(char expected)
    {
        if (IsAtEnd() || source[current] != expected) return false;
        current++;
        return true;
    }

    private char Peek() => IsAtEnd() ? '\0' : source[current];
    private char PeekNext() => current + 1 >= source.Length ? '\0' : source[current + 1];
    private bool IsAtEnd() => current >= source.Length;
    private char Advance() => source[current++];

    private static bool IsAlpha(char c) =>
        (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_';
    private static bool IsAlphaNumeric(char c) => IsAlpha(c) || IsDigit(c);
    private static bool IsDigit(char c) => c >= '0' && c <= '9';

    private void AddToken(TokenType type) => AddToken(type, null);

    private void AddToken(TokenType type, object? literal)
    {
        string text = source.Substring(start, current - start);
        tokens.Add(new Token(type, text, literal, line));
    }

    private void ScanString()
    {
        while (Peek() != '"' && !IsAtEnd())
        {
            if (Peek() == '\n') line++;
            Advance();
        }
        if (IsAtEnd())
        {
            Lox.Error(line, "Unterminated string.");
            return;
        }
        Advance(); // закрывающая кавычка
        string value = source.Substring(start + 1, current - start - 2);
        AddToken(TokenType.String, value);
    }
}