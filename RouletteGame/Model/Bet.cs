using RouletteGame.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouletteGame.Model
{
    public class Bet
    {
        public Bet(BetType type, int amount, string selectedBet)
        {
            Type = type;
            Amount = amount;
            SelectedBet = selectedBet;
        }

        public Guid ID { get; set; } = Guid.NewGuid();
        public BetType Type { get; set; }
        public int Amount { get; set; }
        public string SelectedBet { get; set; }
    }
}
