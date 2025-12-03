using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouletteGame.Model
{
    public class BetResults
    {
        public Guid ID { get; set; }
        public bool IsWin { get; set; } = false;
        public int Value { get; set; } = 0;
    }
}
