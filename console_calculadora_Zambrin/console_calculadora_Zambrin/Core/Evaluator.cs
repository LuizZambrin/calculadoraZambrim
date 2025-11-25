using console_calculadora_Zambrin.Core.Token;

namespace CalculadoraCompiler.Core;

public class Evaluator
{
    public double Evaluate(Expr expr)
    {
        return expr switch
        {
            NumberExpr n => n.Value,
            UnaryExpr u => EvalUnary(u),
            BinaryExpr b => EvalBinary(b),
            _ => throw new Exception("Expressão desconhecida.")
        };
    }

    private double EvalUnary(UnaryExpr u)
    {
        var right = Evaluate(u.Right);

        return u.Operator.Type switch
        {
            TokenType.Minus => -right,
            TokenType.Plus => +right,
            _ => throw new Exception("Operador unário inválido.")
        };
    }

    private double EvalBinary(BinaryExpr b)
    {
        var left = Evaluate(b.Left);
        var right = Evaluate(b.Right);

        return b.Operator.Type switch
        {
            TokenType.Plus => left + right,
            TokenType.Minus => left - right,
            TokenType.Star => left * right,
            TokenType.Slash => right == 0
                ? throw new Exception("Divisão por zero não permitida.")
                : left / right,
            _ => throw new Exception("Operador binário inválido.")
        };
    }
}
