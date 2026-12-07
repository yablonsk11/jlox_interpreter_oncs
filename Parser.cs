using System;
using System.Collections.Generic;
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


    public Expr? Parse()
    {
        try
        {
            return Expression();
        }
        catch (ParseError)
        {
            return null;
        }
    }


    private Expr Expression() => Equality();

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

        if (Match(LeftParen))
        {
            var expr = Expression();
            Consume(RightParen, "Expect ')' after expression.");
            return new Expr.Grouping(expr);
        }

        throw Error(Peek(), "Expect expression.");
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