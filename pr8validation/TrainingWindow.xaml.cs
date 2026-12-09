using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Data;

namespace pr8validation
{
    /// <summary>
    /// Interaction logic for TrainingWindow.xaml
    /// </summary>
    public partial class TrainingWindow : Window
    {
        private Training _training;
        public Training Result { get; private set; } = new Training();

        public TrainingWindow(Training training)
        {
            InitializeComponent();

            typeBox.ItemsSource = new string[]
            {
                "Силовая",
                "Кардио",
                "Функциональная",
                "Интервальная",
                "Восстановительная"
            };

            if (training == null)
            {
                _training = new Training { Date = DateTime.Today };
                headerText.Text = "Новая тренировка";
            }
            else
            {
                _training = training;
                headerText.Text = "Редактирование тренировки";
            }

            DataContext = _training;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            datePicker.GetBindingExpression(DatePicker.SelectedDateProperty).UpdateSource();
            typeBox.GetBindingExpression(ComboBox.SelectedItemProperty).UpdateSource();
            durationBox.GetBindingExpression(TextBox.TextProperty).UpdateSource();
            loadBox.GetBindingExpression(TextBox.TextProperty).UpdateSource();

            var controls = new Control[] { datePicker, typeBox, durationBox, loadBox };
            var invalidControl = controls.FirstOrDefault(Validation.GetHasError);

            if (invalidControl != null)
            {
                invalidControl.Focus();
                return;
            }

            Result = _training;
            DialogResult = true;
        }
    }
}
