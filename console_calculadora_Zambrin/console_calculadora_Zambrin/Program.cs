using CalculadoraCompiler.Core;
using System.Diagnostics.Metrics;

Console.WriteLine("=== COMPILADOR - CALCULADORA SIMPLES ===");
Console.WriteLine("Digite uma expressão (ou 'sair' para encerrar):");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Trim().Equals("sair", StringComparison.OrdinalIgnoreCase))
        break;

    try
    {
        // 1. LÉXICO: transforma texto em tokens
        var lexer = new Lexer(input);
        var tokens = lexer.Tokenize();

        // 2. SINTÁTICO: transforma tokens em árvore sintática
        var parser = new Parser(tokens);
        var expression = parser.ParseExpression();

        // 3. AVALIAÇÃO: percorre a árvore e calcula o resultado
        var evaluator = new Evaluator();
        var result = evaluator.Evaluate(expression);

        Console.WriteLine($"Resultado: {result}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}

Console.WriteLine("Encerrando compilador/calculadora...");
