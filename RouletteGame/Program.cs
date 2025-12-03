// ========================================
// 🎯 TESTE TÉCNICO - INSTRUÇÕES
// ========================================
//
// Você precisa implementar um sistema de jogo de roleta.
//
// PASSOS:
// 1. Criar pastas Models e Services
// 2. Criar as classes necessárias
// 3. Implementar a lógica do jogo
// 4. Substituir este código pelo código do jogo
//
// DICA: Leia o arquivo teste-backend-csharp.md para ver
// todos os detalhes do desafio!
//
// ========================================

// See https://aka.ms/new-console-template for more information
using RouletteGame.Model;
using RouletteGame.Model.Enums;
using RouletteGame.Service;

Console.WriteLine("=== JOGO DE ROLETA - APOSTAS MÚLTIPLAS ===\n");

var bets = new List<Bet>
{
    new Bet(BetType.evenOdd, 50, "even"),
    new Bet(BetType.Column, 30, "1-12"),
    new Bet(BetType.Number, 20, "17"),
    new Bet(BetType.evenOdd, 50, "odd"),
    new Bet(BetType.Column, 30, "13-24"),
    new Bet(BetType.Number, 20, "25")
};

var services = new RouletteService();

var results = services.BetOnRoulette(bets);

Console.WriteLine($"O numero sorteado foi {results.number}");
foreach(var result in results.Item2)
{
    var isWinner = result.IsWin ? "ganhou" : "não ganhou";
    Console.WriteLine($"A Aposta {result.ID} {isWinner} o valor {result.Value}");
}

Console.WriteLine($"O somatório dos ganhos foi {results.Item2.Sum(x => x.Value)}");



