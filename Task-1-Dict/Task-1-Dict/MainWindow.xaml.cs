using System.ComponentModel;
using System.Printing;
using System.Runtime.CompilerServices;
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

namespace Task_1_Dict
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            var initialData = new List<DictionaryModel>
            {
                new DictionaryModel("C#", "Современный объектно-ориентированный язык"),
                new DictionaryModel("WPF", "Windows Presentation Foundation"),
                new DictionaryModel("MVVM", "Model-View-ViewModel — паттерн проектирования")
            };

            // Создаём ViewModel с передачей начальных данных
            var viewModel = new DictionaryViewModel(initialData);
            viewModel.OnSearchResult += ShowMessage;
            DataContext = viewModel; 

        }

        private void ShowMessage(string str, bool find)
        {
            string message = str + (find ? " (true)" : " (false)");
            MessageBox.Show(message);
        }
    }
}