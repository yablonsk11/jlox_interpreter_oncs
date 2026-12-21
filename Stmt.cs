using System.Linq.Expressions;

namespace CraftingInterpreters.Lox;

public closed record Stmt
{
    public sealed record Block(List<Stmt> Statements) : Stmt;
    public sealed record Expression(Expr Expr) : Stmt;
    public sealed record Print(Expr Expr) : Stmt;
    public sealed record Var(Token Name, Expr? Initializer) : Stmt;

}