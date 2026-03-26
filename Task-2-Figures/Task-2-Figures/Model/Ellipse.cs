using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_Figures.Model
{
    class Ellipse : Figure
    {
        private const string NAME = "Элипс";

        public override string Name => NAME;

        private Vector2 _center;
        private float _radiusX;
        private float _radiusY;
        private int _height;
        private int _width;

        public Ellipse(Vector2 center, int height, int width)
        { 
            _center = center;
            _height = height;   
            _width = width;
            _radiusX = width / 2;
            _radiusY = height / 2;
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
            return (float)(Math.PI * _radiusX * _radiusY);
        }
    }
}
