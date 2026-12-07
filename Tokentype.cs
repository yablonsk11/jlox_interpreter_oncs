// lox/TokenType.cs
namespace CraftingInterpreters.Lox;

public enum TokenType
{
    // Односимвольные токены.
    LeftParen, RightParen, LeftBrace, RightBrace,
    Comma, Dot, Minus, Plus, Semicolon, Slash, Star,

    // Одно- или двухсимвольные токены.
    Bang, BangEqual,
    Equal, EqualEqual,
    Greater, GreaterEqual,
    Less, LessEqual,

    // Литералы.
    Identifier, String, Number,

    // Ключевые слова.
    And, Class, Else, False, Fun, For, If, Nil, Or,
    Print, Return, Super, This, True, Var, While,

    Eof
}