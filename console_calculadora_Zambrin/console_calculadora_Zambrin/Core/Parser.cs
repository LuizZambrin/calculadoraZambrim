using console_calculadora_Zambrin.Core.Token;
using System.Globalization;

namespace CalculadoraCompiler.Core;

public class Parser
{
    private readonly List<Token> _tokens;
    private int _current;

    public Parser(List<Token> tokens)
    {
        _tokens = tokens;
        _current = 0;
    }

    private Token Current => _tokens[_current];

    private Token Advance()
    {
        if (!IsAtEnd()) _current++;
        return Previous();
    }

    private bool IsAtEnd() => Current.Type == TokenType.EndOfInput;

    private Token Previous() => _tokens[_current - 1];

    private bool Match(params TokenType[] types)
    {
        foreach (var type in types)
        {
            if (Check(type))
            {
                Advance();
                return true;
            }
        }
        return false;
    }

    private bool Check(TokenType type)
    {
        if (IsAtEnd()) return false;
        return Current.Type == type;
    }

    private Token Consume(TokenType type, string message)
    {
        if (Check(type)) return Advance();
        throw new Exception(message);
    }

    public Expr ParseExpression()
    {
        var expr = Expression();
        if (!IsAtEnd())
            throw new Exception("Tokens extras após o fim da expressão.");
        return expr;
    }

    private Expr Expression()
    {
        return Term();
    }

    private Expr Term()
    {
        Expr expr = Factor();

        while (Match(TokenType.Plus, TokenType.Minus))
        {
            var op = Previous();
            Expr right = Factor();
            expr = new BinaryExpr(expr, op, right);
        }

        return expr;
    }

    private Expr Factor()
    {
        Expr expr = Unary();

        while (Match(TokenType.Star, TokenType.Slash))
        {
            var op = Previous();
            Expr right = Unary();
            expr = new BinaryExpr(expr, op, right);
        }

        return expr;
    }

    private Expr Unary()
    {
        if (Match(TokenType.Plus, TokenType.Minus))
        {
            var op = Previous();
            Expr right = Unary();
            return new UnaryExpr(op, right);
        }

        return Primary();
    }

    private Expr Primary()
    {
        if (Match(TokenType.Number))
        {
            var token = Previous();
            var value = double.Parse(token.Lexeme.Replace(',', '.'),
                CultureInfo.InvariantCulture);
            return new NumberExpr(value);
        }

        if (Match(TokenType.LeftParen))
        {
            Expr expr = Expression();
            Consume(TokenType.RightParen, "Esperado ')' após expressão.");
            return expr;
        }

        throw new Exception("Expressão inválida. Número ou '(' esperado.");
    }
}
