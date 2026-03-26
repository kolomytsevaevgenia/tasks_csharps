using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace Task_2_Figures.Model
{
    class Polygon : Figure
    {
        private const string NAME = "Многоугольник";

        public override string Name => NAME;

        private Vector2 _center;
        private int _height;
        private int _width;

        public Polygon(Vector2 centerVector, int height, int width) 
        { 
            _center = centerVector;
            _height = height;
            _width = width;
        }

        public override IEnumerable<Vector2> GetPositions()
        {
            List<Vector2> positions = new List<Vector2>()
            {
                new Vector2(_center.X - _width / 2, _center.Y + _height / 2), // Верхний левый угол
                new Vector2(_center.X + _width / 2, _center.Y + _height / 2), // Верхний правый угол
                new Vector2(_center.X + _width / 2, _center.Y - _height / 2), // Нижний правый угол
                new Vector2(_center.X - _width / 2, _center.Y - _height / 2)  // Нижний левый угол
            };
            return positions;
        }

        public override float GetSquare()
        {
            return _width * _height;
        }
    }
}
