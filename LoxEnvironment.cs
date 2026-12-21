using System.Runtime.Serialization;

namespace CraftingInterpreters.Lox;

public class LoxEnvironment
{
    private readonly LoxEnvironment? Enclosing;
    private readonly Dictionary<String, Object?> values = new(StringComparer.Ordinal);


    public LoxEnvironment() => Enclosing = null;

    public LoxEnvironment(LoxEnvironment enclosing) => Enclosing = enclosing;

    public void define(String name, Object? value)
    {
        values[name] = value;
    }
    public object? get(Token name)
    {   
        if (values.TryGetValue(name.Lexeme, out object? value)) return value;
        if (Enclosing != null) return Enclosing.get(name);
        throw new RuntimeError(name, $"Undefined variable: {name.Lexeme}");
    }

    public void assign(Token name, object? value)
    {
        if (values.ContainsKey(name.Lexeme))
        {
            values[name.Lexeme] = value;
            return;
        }
        if (Enclosing != null)
        {
            Enclosing.assign(name, value);
            return;
        }
        throw new RuntimeError(name, $"Undefined var {name.Lexeme}");
    }
}

