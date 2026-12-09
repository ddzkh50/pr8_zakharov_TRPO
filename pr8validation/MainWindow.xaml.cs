using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace pr8validation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Training> _trainings = new ObservableCollection<Training>();
        private readonly string _filePath = "trainings.json";

        public MainWindow()
        {
            InitializeComponent();
            LoadTrainings();
            trainingList.ItemsSource = _trainings;
            UpdateCount();
        }

        private void LoadTrainings()
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            var json = File.ReadAllText(_filePath);
            var saved = JsonSerializer.Deserialize<List<Training>>(json);

            if (saved != null)
            {
                _trainings = new ObservableCollection<Training>(saved);
            }
        }

        private void SaveTrainings()
        {
            var json = JsonSerializer.Serialize(_trainings);

            File.WriteAllText(_filePath, json);
            UpdateCount();
        }

        private void UpdateCount()
        {
            countText.Text = "Записано тренировок: " + _trainings.Count;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new TrainingWindow(null);
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                _trainings.Add(window.Result);
                SaveTrainings();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (!(trainingList.SelectedItem is Training selected))
            {
                MessageBox.Show("Сначала выберите тренировку.", "Тренировочный дневник",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var window = new TrainingWindow(selected);
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                int index = _trainings.IndexOf(selected);
                _trainings[index] = window.Result;
                SaveTrainings();
                trainingList.SelectedIndex = index;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!(trainingList.SelectedItem is Training selected))
            {
                MessageBox.Show("Сначала выберите тренировку.", "Тренировочный дневник",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var answer = MessageBox.Show(
                "Удалить тренировку \"" + selected.Type + "\" от " + selected.Date.ToString("dd.MM.yyyy") + "?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (answer == MessageBoxResult.Yes)
            {
                _trainings.Remove(selected);
                SaveTrainings();
            }
        }
    }
}
