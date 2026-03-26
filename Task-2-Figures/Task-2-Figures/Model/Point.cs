using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_Figures.Model
{
    class Point : Figure
    {
        private const string NAME = "Точка";

        public override string Name => NAME;

        private Vector2 _position;

        public Point(Vector2 vector) 
        {
            _position = vector;
        }

        public override IEnumerable<Vector2> GetPositions()
        {
            List<Vector2> positions = new List<Vector2>() { _position, _position, _position, _position};
            return positions;
        }

        public override float GetSquare()
        {
            return 0;
        }
    }
}
