namespace console_calculadora_Zambrin.Core.Token
{
    // Representa um token, que é uma “peça” da linguagem (número, operador, parêntese)
    public class Token
    {
        public TokenType Type { get; }   // Tipo do token (ex: Number, Plus, Minus)
        public string Lexeme { get; }    // Texto real encontrado na expressão

        public Token(TokenType type, string lexeme)
        {
            Type = type;
            Lexeme = lexeme;
        }

        // Apenas para exibir o token quando necessário
        public override string ToString()
            => $"{Type} ('{Lexeme}')";
    }
}
