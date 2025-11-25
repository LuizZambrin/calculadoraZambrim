using console_calculadora_Zambrin.Core.Token;
using System.Globalization;

namespace CalculadoraCompiler.Core;

public class Lexer
{
    private readonly string _text;
    private int _position;

    public Lexer(string text)
    {
        _text = text;
        _position = 0;
    }

    private char Current => _position < _text.Length ? _text[_position] : '\0';

    private void Advance() => _position++;

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();

        while (true)
        {
            if (char.IsWhiteSpace(Current))
            {
                Advance();
                continue;
            }

            if (char.IsDigit(Current))
            {
                tokens.Add(ReadNumber());
                continue;
            }

            switch (Current)
            {
                case '+':
                    tokens.Add(new Token(TokenType.Plus, "+"));
                    Advance();
                    break;
                case '-':
                    tokens.Add(new Token(TokenType.Minus, "-"));
                    Advance();
                    break;
                case '*':
                    tokens.Add(new Token(TokenType.Star, "*"));
                    Advance();
                    break;
                case '/':
                    tokens.Add(new Token(TokenType.Slash, "/"));
                    Advance();
                    break;
                case '(':
                    tokens.Add(new Token(TokenType.LeftParen, "("));
                    Advance();
                    break;
                case ')':
                    tokens.Add(new Token(TokenType.RightParen, ")"));
                    Advance();
                    break;
                case '\0':
                    tokens.Add(new Token(TokenType.EndOfInput, string.Empty));
                    return tokens;
                default:
                    throw new Exception($"Caractere inválido na expressão: '{Current}'");
            }
        }
    }

    private Token ReadNumber()
    {
        int start = _position;
        bool hasDecimal = false;

        while (char.IsDigit(Current) || Current == ',' || Current == '.')
        {
            if (Current == ',' || Current == '.')
            {
                if (hasDecimal)
                    throw new Exception("Número com mais de um separador decimal.");
                hasDecimal = true;
            }
            Advance();
        }

        var lexeme = _text[start.._position];

        // Aceita vírgula ou ponto como decimal
        if (!double.TryParse(lexeme.Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out _))
        {
            throw new Exception($"Número inválido: {lexeme}");
        }

        return new Token(TokenType.Number, lexeme);
    }
}
