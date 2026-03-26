using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_Figures.Model
{
    class Vector2
    {
        public int X => _x;
        public int Y => _y;

        private int _x;
        private int _y;

        public Vector2(int x, int y)
        {
            _x = x;
            _y = y;
        }
    }
}
