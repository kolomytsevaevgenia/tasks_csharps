using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_Figures.Model
{
    class Line : Figure
    {
        private const string NAME = "Линия";

        public override string Name => NAME;

        private Vector2 _startLine;
        private Vector2 _endLine;

        public Line(Vector2 firstVector, Vector2 secondVector) 
        {
            _startLine = firstVector;
            _endLine = secondVector;    
        }

        public override IEnumerable<Vector2> GetPositions()
        {
            List<Vector2> positions = new List<Vector2>() { _startLine, _endLine, _startLine, _endLine };
            return positions;
        }

        public override float GetSquare()
        {
            return 0;
        }
    }
}
