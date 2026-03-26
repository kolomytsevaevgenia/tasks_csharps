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

namespace Task_1_Dict
{
    public class DictionaryViewModel : INotifyPropertyChanged
    {
        public event Action<string, bool> OnSearchResult;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<DictionaryModel> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(); }
        }

        public string NewKey
        {
            get => _newKey;
            set
            {
                _newKey = value;
                OnPropertyChanged();
                (AddCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (CheckCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string SearchKey
        {
            get => _searchKey;
            set
            {
                _searchKey = value;
                OnPropertyChanged();
                (CheckCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string NewValue
        {
            get => _newValue;
            set
            {
                _newValue = value;
                OnPropertyChanged();
                (AddCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string SearchResult
        {
            get => _searchResult;
            set { _searchResult = value; OnPropertyChanged(); }
        }

        public DictionaryModel SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CheckCommand { get; }
        public ICommand ClearCommand { get; }


        private readonly Dictionary<string, string> _dictionaryStore = new Dictionary<string, string>();

        private ObservableCollection<DictionaryModel> _items;

        private string _newKey;
        private string _newValue;
        private string _searchKey;
        private string _searchResult;
        

        private DictionaryModel _selectedItem;

        public DictionaryViewModel(IEnumerable<DictionaryModel> initialData = null)
        {
            Items = new ObservableCollection<DictionaryModel>();

            // Инициализация команд (аналог AddListener)
            AddCommand = new RelayCommand(ExecuteAdd, CanExecuteAdd);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
            CheckCommand = new RelayCommand(ExecuteCheck, CanExecuteCheck);
            ClearCommand = new RelayCommand(ExecuteClear, CanExecuteClear);

            if (initialData != null)
            {
                foreach (var item in initialData)
                {
                    _dictionaryStore.Add(item.Key, item.Value);
                    Items.Add(new DictionaryModel(item.Key, item.Value));
                }
            }
        }

        private void ExecuteAdd(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NewKey) || string.IsNullOrWhiteSpace(NewValue))
                return;

            if (_dictionaryStore.ContainsKey(NewKey))
            {
                SearchResult = $"Ошибка: ключ '{NewKey}' уже существует!";
                return;
            }

            _dictionaryStore.Add(NewKey, NewValue);
            Items.Add(new DictionaryModel(NewKey, NewValue));

            // Очистка полей
            NewKey = string.Empty;
            NewValue = string.Empty;
        }

        private bool CanExecuteAdd(object parameter) =>
            !string.IsNullOrWhiteSpace(NewKey) && !string.IsNullOrWhiteSpace(NewValue);

        private void ExecuteDelete(object parameter)
        {
            if (SelectedItem == null) return;

            _dictionaryStore.Remove(SelectedItem.Key);
            
            Items.Remove(SelectedItem);
        }

        private bool CanExecuteDelete(object parameter) => SelectedItem != null;

        private void ExecuteCheck(object parameter)
        {
            if (string.IsNullOrWhiteSpace(SearchKey))
            {
                SearchResult = "Введите ключ для поиска";
                return;
            }

            if (_dictionaryStore.TryGetValue(SearchKey, out var value))
                OnSearchResult?.Invoke($"Найдено: {SearchKey} = {value}", true);
            else
                OnSearchResult?.Invoke($"Ключ '{SearchKey}' не найден", false);
        }

        private bool CanExecuteCheck(object parameter) => !string.IsNullOrWhiteSpace(SearchKey);

        private void ExecuteClear(object parameter)
        {
            var result = MessageBox.Show("Вы действительно хотите очистить весь словарь?",
                                         "Подтверждение очистки",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _dictionaryStore.Clear();
                Items.Clear();
            }
        }

        private bool CanExecuteClear(object parameter) => Items.Count > 0;

        
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
