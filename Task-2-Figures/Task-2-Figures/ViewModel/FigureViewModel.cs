using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Task_2_Figures.Model;

namespace Task_2_Figures.ViewModel
{
    class FigureViewModel
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public Figure SelectedFigure
        {
            get => _selectedFigure;
            set { _selectedFigure = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Figure> Figures
        {
            get => _figures;
            set { _figures = value; OnPropertyChanged(); }
        }

        public ICommand ClearAllCommand { get; }
        public ICommand ShowAreaCommand { get; }
        public ICommand ShowBoundsCommand { get; }
        private ObservableCollection<Figure> _figures;
        

        private Figure _selectedFigure;

        public FigureViewModel(IEnumerable<Figure> initialFigures = null)
        {
            Figures = new ObservableCollection<Figure>();
      
            ClearAllCommand = new RelayCommand(ExecuteClearAll, CanExecuteClearAll);
            ShowAreaCommand = new RelayCommand(ExecuteShowArea, CanExecuteShowInfo);
            ShowBoundsCommand = new RelayCommand(ExecuteShowBounds, CanExecuteShowInfo);

            if (initialFigures != null)
            {
                foreach (var fig in initialFigures)
                    Figures.Add(fig);
            }
        }


        private void ExecuteClearAll(object parameter)
        {
            var result = MessageBox.Show("Очистить весь список фигур?", "Подтверждение",
                                          MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
                Figures.Clear();
        }

        private bool CanExecuteClearAll(object parameter) => Figures.Count > 0;

        private void ExecuteShowArea(object parameter)
        {
            if (SelectedFigure == null) return;
            double area = SelectedFigure.GetSquare();
            MessageBox.Show($"Площадь: {area:F2}", "Площадь фигуры",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteShowBounds(object parameter)
        {
            if (SelectedFigure == null) return;
            List<Vector2> rect = SelectedFigure.GetPositions().ToList();
            if (rect == null || !rect.Any() || rect.Count < 4)
            {
                MessageBox.Show("Невозможно определить границы для данной фигуры.", "Границы фигуры",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                string message = $"Верхний левый угол: ({rect[0].X}, {rect[0].Y})\n" +
                                 $"Верхний правый угол: ({rect[1].X}, {rect[1].Y})\n" +
                                 $"Нижний правый угол: ({rect[2].X}, {rect[2].Y})\n" +
                                 $"Нижний левый угол: ({rect[3].X}, {rect[3].Y})";
                MessageBox.Show(message, "Описывающий прямоугольник",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private bool CanExecuteShowInfo(object parameter) => SelectedFigure != null;

        
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
