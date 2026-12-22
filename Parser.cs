using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Compression;
using System.Linq.Expressions;
using static CraftingInterpreters.Lox.TokenType;

namespace CraftingInterpreters.Lox;

public class Parser
{
    private readonly List<Token> tokens;
    private int current = 0;

    public Parser(List<Token> tokens)
    {
        this.tokens = tokens;
    }


    public List<Stmt> Parse()
    {
        List<Stmt> Statements = new List<Stmt>();
        while (!IsAtEnd())
        {
            try
            {
                Statements.Add(Declaration());
            } catch (ParseError)
            {
                Synchronize();
            }
            
        }
        return Statements;
    }

    private Expr Expression() => Assignment();

    private Expr Equality()
    {
        var expr = Comparison();
        while (Match(BangEqual, EqualEqual))
        {
            var op = Previous();
            var right = Comparison();
            expr = new Expr.Binary(expr, op, right);
        }
        return expr;
    }

    private Expr Comparison()
    {
        var expr = Term();
        while (Match(Greater, GreaterEqual, Less, LessEqual))
        {
            var op = Previous();
            var right = Term();
            expr = new Expr.Binary(expr, op, right);
        }
        return expr;
    }

    private Expr Term()
    {
        var expr = Factor();
        while (Match(Minus, Plus))
        {
            var op = Previous();
            var right = Factor();
            expr = new Expr.Binary(expr, op, right);
        }
        return expr;
    }

    private Expr Factor()
    {
        var expr = Unary();
        while (Match(Slash, Star))
        {
            var op = Previous();
            var right = Unary();
            expr = new Expr.Binary(expr, op, right);
        }
        return expr;
    }

    private Expr Unary()
    {
        if (Match(Bang, Minus))
        {
            var op = Previous();
            var right = Unary();
            return new Expr.Unary(op, right);
        }
        return Primary();
    }

    private Expr Primary()
    {
        if (Match(False)) return new Expr.Literal(false);
        if (Match(True))  return new Expr.Literal(true);
        if (Match(Nil))   return new Expr.Literal(null);

        if (Match(Number, TokenType.String))
            return new Expr.Literal(Previous().Literal);
        
        if (Match(Identifier))
            return new Expr.Variable(Previous());

        if (Match(LeftParen))
        {
            var expr = Expression();
            Consume(RightParen, "Expect ')' after expression.");
            return new Expr.Grouping(expr);
        }

        throw Error(Peek(), "Expect expression.");
    }

    private Stmt Declaration()
    {
        if (Match(Var)) return VarDecloration();
        return Statement();
    }
    private Stmt Statement()
    {
        if(Match(If)) return IfStatement();
        if(Match(Print)) return PrintStatement();
        if(Match(While)) return WhileStatement();
        if(Match(For)) return ForStatement();
        if(Match(LeftBrace)) return new Stmt.Block(Block());
        return ExpressionStatement();
    }
    private Stmt IfStatement()
    {
        Consume(LeftParen, "Expect ( after if.");
        Expr Condition = Expression();
        Consume(RightParen, "Expect ) after condition.");
        Stmt ThenBranch = Statement();
        Stmt? ElseBranch = null;
        if (Match(Else)) ElseBranch = Statement();
        return new Stmt.If(Condition,ThenBranch,ElseBranch);
    }
    private Stmt PrintStatement()
    {
        Expr value = Expression();
        Consume(Semicolon, "Expect ; after value.");
        return new Stmt.Print(value);
    }
    private Stmt WhileStatement()
    {
        Consume(LeftParen, "Expect ( after while.");
        Expr condition = Expression();
        Consume(RightParen, "Expect ) after condition.");
        Stmt body = Statement();
        return new Stmt.While(condition, body);
    }
    private Stmt ForStatement()
    {
        Consume(LeftParen, "Expect ( after for.)");
        Stmt? initializer;
        if(Match(Semicolon)) initializer = null;
        else if (Match(Var)) initializer = VarDecloration();
        else initializer = ExpressionStatement();
        Expr? condition = null;
        if (!Check(Semicolon)) condition = Expression();
        Consume(Semicolon, "Expect ; after loop expr.");
        Expr? increment = null;
        if (!Check(RightParen)) increment = Expression();
        Consume(RightParen, "Expect ) after for clauses.");
        Stmt body = Statement();
        if (increment != null) body = new Stmt.Block([body, new Stmt.Expression(increment)]);
        condition ??= new Expr.Literal(True);
        body = new Stmt.While(condition, body);
        if (initializer != null) body = new Stmt.Block([initializer, body]);
        return body;
    }

    private Stmt ExpressionStatement()
    {
        Expr value = Expression();
        Consume(Semicolon, "Expect ; after expression.");
        return new Stmt.Expression(value);
    }

    private Expr Assignment()
    {
        Expr expr = OrL();

        if(Match(Equal))
        {
            Token equals = Previous();
            Expr value = Assignment();

            if (expr is Expr.Variable variable)
            {
                Token name = variable.Name;
                return new Expr.Assign(name,value);
            }
            Error(equals, "Invalid assignment target.");
        }
        return expr;
    }

    private Expr OrL()
    {
        Expr expr = AndL();
        if (Match(Or))
        {
            var op = Previous();
            var right = AndL();
            expr = new Expr.Logical(expr, op, right);
        }
        return expr;
    }
    private Expr AndL()
    {
        var expr = Equality();
        if (Match(And))
        {
            var op = Previous();
            var right = Equality();
            expr = new Expr.Logical(expr, op, right);
        }
        return expr;
    }

    private Stmt VarDecloration()
    {
        Token name = Consume(Identifier, "Expect variable name.");
        Expr? inititalizer = null;
        if (Match(Equal))
        {
            inititalizer = Expression();
        }

        Consume(Semicolon, "Expect ; after var declaration.");
        return new Stmt.Var(name, inititalizer);
    }

    private List<Stmt> Block()
    {
        List<Stmt> stmts = [];

        while (!Check(RightBrace))
        {
            stmts.Add(Declaration());
        }
        Consume(RightBrace, "Expect } after block.");
        return stmts;
        
    }

    private bool Match(params TokenType[] types)
    {
        foreach (var type in types)
            if (Check(type)) { Advance(); return true; }
        return false;
    }

    private bool Check(TokenType type) {
        return !IsAtEnd() && Peek().Type == type;
    }

    private Token Advance()
    {
        if (!IsAtEnd()) current++;
        return Previous();
    }

    private bool IsAtEnd() => Peek().Type == Eof;
    private Token Peek() => tokens[current];
    private Token Previous() => tokens[current - 1];

    private Token Consume(TokenType type, string message)
    {
        if (Check(type)) return Advance();
        throw Error(Peek(), message);
    }

    private ParseError Error(Token token, string message)
    {
        Lox.Error(token, message);
        return new ParseError();
    }

    private void Synchronize()
    {
        Advance();
        while (!IsAtEnd())
        {
            if (Previous().Type == Semicolon) return;

            switch (Peek().Type)
            {
                case Class:
                case Fun:
                case Var:
                case For:
                case If:
                case While:
                case Print:
                case Return:
                    return;
            }
            Advance();
        }
    }


    private sealed class ParseError : Exception { }
}