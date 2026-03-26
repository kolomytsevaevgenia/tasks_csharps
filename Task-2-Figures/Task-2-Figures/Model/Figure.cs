using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_Figures.Model
{
    abstract class Figure
    {
        public abstract string Name { get; }

        public abstract IEnumerable<Vector2> GetPositions();

        public abstract float GetSquare();
    }
}
