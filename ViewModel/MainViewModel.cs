using MessageSorterPro.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace MessageSorterPro.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Message> _allMessages;
        private ObservableCollection<Message> _filteredMessages;
        private string _selectedSortOption;
        private string _selectedUserFilter;
        private ObservableCollection<string> _sortOptions;
        private ObservableCollection<string> _userOptions;
        private int _displayedCount;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        public ICommand ApplyFiltersCommand { get; }
        public MainViewModel()
        {
            LoadMessages();
            InitializeOptions();
            ApplyFiltersCommand = new RelayCommand(_ => ApplyFilters());
        }
        private void InitializeOptions()
        {
            SortOptions = new ObservableCollection<string>()
            {
                "Без сортировки",
                "Дата (по возрастанию)",
                "Дата (по убыванию)",
                "Дата (по возрастанию) + Длина сообщения (по убыванию)",
                "Дата (по убыванию) + Длина сообщения (по убыванию)"
            };
            SelectedSortOption = SortOptions[0];
            UpdateUserOptions();
            SelectedUserFilter = UserOptions[0];
        }

        private void UpdateUserOptions()
        {
            UserOptions = new ObservableCollection<string>();
            UserOptions.Add("Без фильтрации");
            var uniqueSenders = _allMessages.Select(m => m.Sender).Distinct().OrderBy(s => s);
            foreach (var sender in uniqueSenders)
                UserOptions.Add(sender);
        }
        private void LoadMessages()
        {
            AllMessages = new ObservableCollection<Message>
            {
                new Message { Text = "Привет", Sender = "Игорь", Date = DateTime.Now },
                new Message { Text = "Привет, как дела?", Sender = "Геннадий", Date = new DateTime(2025, 10, 10) },
                new Message { Text = "Договор был выслан, подпишите", Sender = "Алексей", Date = new DateTime(2022, 1, 17) },
                new Message { Text = "Пока", Sender = "Анна", Date = DateTime.Now },
            };
        }
        private void ApplyFilters()
        {
            var result = AllMessages.AsEnumerable();
            if (SelectedUserFilter != null && SelectedUserFilter != "Без фильтрации")
                result = result.Where(m => m.Sender == SelectedUserFilter);
            
            if (SelectedSortOption != null)
            {
                switch (SelectedSortOption)
                {
                    case "Без сортировки":
                        break;
                    case "Дата (по возрастанию)":
                        result = result.OrderBy(m => m.Date);
                        break;
                    case "Дата (по убыванию)":
                        result = result.OrderByDescending(m => m.Date);
                        break;
                    case "Дата(по возрастанию) + Длина сообщения(по убыванию)":
                        result = result.OrderBy(m => m.Date).ThenByDescending(m => m.TextLength);
                        break;
                    case "Дата (по убыванию) + Длина сообщения (по убыванию)":
                        result = result.OrderByDescending(m => m.Date).ThenByDescending(m => m.TextLength);
                        break;
                }
            }
            FilteredMessages = new ObservableCollection<Message>(result);
            DisplayCount = FilteredMessages.Count;
        }
        
        public string SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                _selectedSortOption = value;
                OnPropertyChanged();       
                ApplyFilters();
            }
        }
        public ObservableCollection<Message> FilteredMessages
        {
            get => _filteredMessages;
            set
            {
                _filteredMessages = value;
                OnPropertyChanged();
            }
        }
        public string SelectedUserFilter
        {
            get => _selectedUserFilter;
            set
            {
                _selectedUserFilter = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }
        public ObservableCollection<Message> AllMessages
        { 
            get => _allMessages;
            set
            {
                _allMessages = value;
                OnPropertyChanged();
                UpdateUserOptions();
                ApplyFilters();
            }
        }
        public ObservableCollection<string> SortOptions
        {
            get => _sortOptions;
            set
            {
                _sortOptions = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<string> UserOptions
        {
            get => _userOptions;
            set
            {
                _userOptions = value;
                OnPropertyChanged();
            }
        }
        public int DisplayCount
        {
            get => _displayedCount;
            set
            {
                _displayedCount = value;
                OnPropertyChanged();
            }
        }
    }
}
