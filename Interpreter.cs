using System.Data;
using System.Globalization;

namespace CraftingInterpreters.Lox;

public class Interpreter
{
    private LoxEnvironment environment = new LoxEnvironment();
    public void Interpret(List<Stmt> statements)
    {
        try
        {
            foreach (Stmt statement in statements)
            {
                Execute(statement);
            }
        } catch(RuntimeError Error)
        {
            Lox.RuntimeError(Error);
        }
    }
    private void Execute(Stmt statement)
    {
        switch (statement)
        {
            case Stmt.Expression e:
                Evaluate(e.Expr);
                break;
            case Stmt.Print p:
                {
                object? value = Evaluate(p.Expr);
                Console.WriteLine(Stringify(value));
                break;
                }
            case Stmt.Var v:
                {
                object? value = null;
                if (v.Initializer != null) value = Evaluate(v.Initializer);
                environment.define(v.Name.Lexeme, value);
                break;
                }
            case Stmt.Block b:
                ExecuteBlock(b.Statements,  new LoxEnvironment(environment));
                break;
            case Stmt.If i:
                if(isTruthy(Evaluate(i.Condition))) Execute(i.Then);
                else if (i.Else is not null) Execute(i.Else);
                break;
            case Stmt.While w:
                while(isTruthy(Evaluate(w.Condition))) Execute(w.Body);
                break;
        }
    }

    public void ExecuteBlock(List<Stmt> statements,
                            LoxEnvironment environment)
    {
        LoxEnvironment previous = this.environment;
        try
        {
            this.environment = environment;
            foreach(Stmt statement in statements)
            {
                Execute(statement);
            }
        } finally
        {
            this.environment = previous;
        }
    }
    private static string Stringify(object? obj) => obj switch
{
    null     => "nil",
    bool b   => b ? "true" : "false",
    double d => d.ToString(CultureInfo.InvariantCulture) is var s && s.EndsWith(".0") ? s[..^2] : s,
    _        => obj.ToString()!
};

    public object? Evaluate(Expr expr) => expr switch
    {
        Expr.Binary b     => EvaluateBinary(b),
        Expr.Grouping g   => EvaluateGrouping(g),
        Expr.Unary u      => EvaluateUnary(u),
        Expr.Logical lo   => EvaluateLogical(lo),
        Expr.Literal l    => l.Value,
        Expr.Variable v   => environment.get(v.Name),
        Expr.Assign a     => VariableAssignment(a),
    };
    private object? EvaluateGrouping(Expr.Grouping expr)
    {
        return Evaluate(expr.Expression);
    }
    private object? EvaluateUnary(Expr.Unary expr)
    {
        object? right = Evaluate(expr.Right);
        
        switch (expr.Op.Type)
        {
            case TokenType.Minus:
                NumberTypeCheck(right,expr.Op);
                return -(double)right!;
            case TokenType.Bang:
                return !isTruthy(right);

            default:
            throw new RuntimeError(expr.Op,$"Unknown operand: {expr.Op.Lexeme}");
        }
    }

    private object? EvaluateBinary(Expr.Binary expr)
    {
        object? left = Evaluate(expr.Left);
        object? right = Evaluate(expr.Right);

        switch (expr.Op.Type)
        {
            //Arithmetic
            case TokenType.Minus:
                NumbersTypesCheck(left, expr.Op, right);
                return (double)left! - (double)right!;
            case TokenType.Slash:
                NumbersTypesCheck(left, expr.Op, right);
                return (double)left! / (double)right!;
            case TokenType.Star:
                NumbersTypesCheck(left, expr.Op, right);
                return (double)left! * (double)right!;
            case TokenType.Plus:
                if (left is double && right is double) return (double)left + (double)right;
                else if (left is string && right is string) return (string)left + (string)right;
                else throw new RuntimeError(expr.Op, $"cant perform {expr.Op.Lexeme}, with {left?.GetType().Name ?? null}, and {right?.GetType().Name ?? null}");
            
            //boolean
            case TokenType.EqualEqual:
                return IsEqual(left, right);
            case TokenType.BangEqual:
                return !IsEqual(left, right);
            case TokenType.Less:
                NumbersTypesCheck(left, expr.Op, right);
                return (double)left! < (double)right!;
            case TokenType.LessEqual:
                NumbersTypesCheck(left, expr.Op, right);
                return (double)left! <= (double)right!;
            case TokenType.Greater:
                NumbersTypesCheck(left, expr.Op, right);
                return (double)left! > (double)right!;
            case TokenType.GreaterEqual:
                NumbersTypesCheck(left, expr.Op, right);
                return (double)left! >= (double)right!;
            default:
            throw new RuntimeError(expr.Op, $"Unknown operator: {expr.Op.Lexeme}");

        }
    }
    public object? EvaluateLogical(Expr.Logical expr)
    {
        object? left = Evaluate(expr.Left);
        if(expr.Op.Type == TokenType.Or)
        {
            if(isTruthy(left)) return left;
        }else
        {
            if(!isTruthy(left)) return left;
        }
        return Evaluate(expr.Right);
    }
    public object? VariableAssignment(Expr.Assign expr)
    {
        object? value = Evaluate(expr.Value);
        environment.assign(expr.Name, value!);
        return value;
    }

    private static void NumbersTypesCheck(object? left, Token op, object? right)
    {
        if (left is double && right is double) return;
        throw new RuntimeError(op, $"cant perform {op.Lexeme}, with {left?.GetType().Name ?? "nil"}, and {right?.GetType().Name ?? "nil"}");
    }
    private static void NumberTypeCheck(object? right, Token op)
    {
        if (right is double) return;
        throw new RuntimeError(op, $"cant apply {op.Lexeme} to {right}");
    }
    private static bool isTruthy(object? a)
    {
        if(a is null) return false;
        if (a is bool) return (bool)a;
        return true;
    }
    private static bool IsEqual(object? a, object? b)
    {
        if (a is null && b is null) return true;
        if (a is null) return false;

        return a.Equals(b);
    }

}