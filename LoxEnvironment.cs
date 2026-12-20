namespace CraftingInterpreters.Lox;

class LoxEnvironment
{
    private readonly Dictionary<String, Object?> values = new(StringComparer.Ordinal);

    public void define(String name, Object? value)
    {
        values[name] = value;
    }
    public object? get(Token name)
    {
        if (values.TryGetValue(name.Lexeme, out object? value)) return value;
        throw new RuntimeError(name, $"Undefined variable: {name.Lexeme}");
    }

    public void assign(Token name, object value)
    {
        if (values.ContainsKey(name.Lexeme))
        {
            values[name.Lexeme] = value;
            return;
        }
        throw new RuntimeError(name, $"Undefined var {name.Lexeme}");
    }
}