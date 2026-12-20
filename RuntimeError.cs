namespace CraftingInterpreters.Lox;

public class RuntimeError(Token token, string message) : Exception(message)
{
    public Token token {get;} = token;
}