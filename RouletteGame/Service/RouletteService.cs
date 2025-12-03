using RouletteGame.Model;
using RouletteGame.Model.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RouletteGame.Service
{
    public class RouletteService
    {
        public (int number, List<BetResults>) BetOnRoulette(List<Bet> bets)
        {
            Random random = new Random();
            var selectedNumber = random.Next(0, 37);

            var result = new List<BetResults>();

            foreach (var bet in bets)
            {
                var r = new BetResults();
                r.ID = bet.ID;
                switch (bet.Type)
                {
                    case BetType.Number:
                        int selectedBet = 0;
                        if (int.TryParse(bet.SelectedBet, out selectedBet))
                            if (selectedBet == selectedNumber)
                            {
                                r.IsWin = true;
                                r.Value = bet.Amount * 36;
                            }
                        result.Add(r);
                        break;
                    case BetType.evenOdd:
                        var eo = selectedNumber % 2 == 0 ? "even" : "odd";
                        if (eo.Equals(bet.SelectedBet))
                        {
                            r.IsWin = true;
                            r.Value = bet.Amount * 2;
                        }
                        result.Add(r);
                        break;
                    case BetType.Column:
                        if (bet.SelectedBet.Equals("1-12"))
                        {
                            if (selectedNumber >= 1 && selectedNumber <= 12)
                            {
                                r.IsWin = true;
                                r.Value = bet.Amount * 3;
                            }
                        }
                        else if (bet.SelectedBet.Equals("13-24"))
                        {
                            if (selectedNumber >= 13 && selectedNumber <= 24)
                            {
                                r.IsWin = true;
                                r.Value = bet.Amount * 3;
                            }
                        }
                        else
                        {
                            if (selectedNumber >= 25 && selectedNumber <= 36)
                            {
                                r.IsWin = true;
                                r.Value = bet.Amount * 3;
                            }
                        }
                        result.Add(r);
                        break;
                }
            }
            return (selectedNumber, result);

        }
    }
}
