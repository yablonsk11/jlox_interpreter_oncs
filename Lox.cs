using System.Globalization;
using System.Linq.Expressions;
using System;
using System.Collections.Generic;
namespace CraftingInterpreters.Lox;

public class Lox
{
    private static bool hadError = false;
    private static bool hadRuntimeError = false;

    private static readonly Interpreter interpreter = new();

    public static void Main(string[] args)
    {
        if (args.Length > 1)
        {
            Console.WriteLine("Usage: cslox [script]");
            Environment.Exit(64);
        }
        else if (args.Length == 1)
        {
            RunFile(args[0]);
        }
        else
        {
            RunPrompt();
        }
    }

    private static void RunFile(string path)
    {
        Run(File.ReadAllText(path));
        if (hadError) Environment.Exit(65);
        if (hadRuntimeError) Environment.Exit(70);
    }

    private static void RunPrompt()
    {
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null) break;

            Run(line);
            hadError = false;
            hadRuntimeError = false;
        }
    }

    private static void Run(string source)
    {
        var scanner = new Scanner(source);
        List<Token> tokens = scanner.ScanTokens();

        // Console.WriteLine("=== Токены ===");
        // foreach (Token token in tokens)
        // {
        //     Console.WriteLine(token);
        // }

        if (hadError) return;

        // Console.WriteLine("\n=== AST ===");
        var parser = new Parser(tokens);
        List<Stmt> statements = parser.Parse();

        if (hadError || statements is null) return;

        // Console.WriteLine(Print(statements));
        // var interpteter = new Interpreter();
        Console.WriteLine("\n===Runtime===");
        interpreter.Interpret(statements);
    }

    // private static string Print(Expr expr) => expr switch
    // {
    //     Expr.Binary b                => $"({b.Op.Lexeme} {Print(b.Left)} {Print(b.Right)})",
    //     Expr.Grouping g              => $"(group {Print(g.Expression)})",
    //     Expr.Literal { Value: null } => "nil",
    //     Expr.Literal { Value: double d } => d.ToString(CultureInfo.InvariantCulture),
    //     Expr.Literal l               => l.Value.ToString()!,
    //     Expr.Unary u                 => $"({u.Op.Lexeme} {Print(u.Right)})",
    //     // _ => throw new ArgumentException($"Unknown expr: {expr.GetType()}")
    // };

    internal static void Error(int line, string message) => Report(line, "", message);
    internal static void Error(Token token, string message)
    {
        if (token.Type == TokenType.Eof)
            Report(token.Line, " at end", message);
        else
            Report(token.Line, $" at '{token.Lexeme}'", message);
    }
    private static void Report(int line, string where, string message)
    {
        Console.Error.WriteLine($"[line {line}] Error{where}: {message}");
        hadError = true;
    }

    public static void RuntimeError(RuntimeError error)
    {
        Report(error.token.Line, $" at '{error.token.Lexeme}'", error.Message);
        hadError = false;
        hadRuntimeError = true;
    }
}