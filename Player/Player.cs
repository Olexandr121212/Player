using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace Player
{
    internal class Player
    {
        private int _score;

        public int Level { get; private set; }
        public string? Name { get; set; }
        public int Score
        {
            get => _score;
            set
            {
                _score = value;
                Level = value / 1000;
            }
        }
    }
}
