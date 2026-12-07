namespace CraftingInterpreters.Lox;

public abstract record Expr
{
    public sealed record Binary(Expr Left, Token Op, Expr Right) : Expr;
    public sealed record Grouping(Expr Expression) : Expr;
    public sealed record Literal(object? Value) : Expr;
    public sealed record Unary(Token Op, Expr Right) : Expr;
}