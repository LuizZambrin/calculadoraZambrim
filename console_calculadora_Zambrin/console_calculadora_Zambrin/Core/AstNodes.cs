using console_calculadora_Zambrin.Core.Token;

namespace CalculadoraCompiler.Core;

public abstract class Expr { }

public class NumberExpr : Expr
{
    public double Value { get; }

    public NumberExpr(double value)
    {
        Value = value;
    }
}

public class BinaryExpr : Expr
{
    public Expr Left { get; }
    public Token Operator { get; }
    public Expr Right { get; }

    public BinaryExpr(Expr left, Token op, Expr right)
    {
        Left = left;
        Operator = op;
        Right = right;
    }
}

public class UnaryExpr : Expr
{
    public Token Operator { get; }
    public Expr Right { get; }

    public UnaryExpr(Token op, Expr right)
    {
        Operator = op;
        Right = right;
    }
}
