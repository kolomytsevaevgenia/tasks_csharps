using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Task_2_Figures.Model;
using Task_2_Figures.ViewModel;

namespace Task_2_Figures
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var initialFigures = new List<Model.Figure>
            {
                new Model.Point(new Vector2(10, 20)),
                new Model.Line(new Vector2(0, 0), new Vector2(100, 50)),
                new Model.Polygon(new Vector2(50, 50), 40, 30),
                new Model.Ellipse(new Vector2(200, 150), 40, 30)
            };

            var viewModel = new FigureViewModel(initialFigures);
            DataContext = viewModel;

        }
    }
}