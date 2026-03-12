using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace TextEditorApp
{
    public partial class MainWindow : Window
    {
        private string _currentFilePath;
        private bool _isTextChanged;

        public MainWindow()
        {
            InitializeComponent();
            _currentFilePath = null;
            _isTextChanged = false;
            UpdateTitle();
        }

        // Обновление заголовка окна
        private void UpdateTitle()
        {
            string fileName = _currentFilePath ?? "новый документ.txt";
            FileNameTextBlock.Text = fileName;

            if (_currentFilePath != null)
            {
                FileNameTextBlock.Text = System.IO.Path.GetFileName(_currentFilePath);
            }
        }

        // Подсчет статистики
        private void UpdateStatistics()
        {
            string text = MainTextBox.Text;

            // Счетчик символов
            CharsCountText.Text = $"Символов: {text.Length}";

            // Счетчик слов
            int wordCount = 0;
            if (!string.IsNullOrWhiteSpace(text))
            {
                wordCount = text.Split(new[] { ' ', '\n', '\r', '\t' },
                    StringSplitOptions.RemoveEmptyEntries).Length;
            }
            WordsCountText.Text = $"Слов: {wordCount}";
        }

        // Обработчик изменения текста
        private void MainTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            _isTextChanged = true;
            UpdateStatistics();
        }

        // Открыть файл
        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, сохранен ли текущий текст
            if (_isTextChanged && _currentFilePath != null)
            {
                var result = MessageBox.Show("Сохранить изменения перед открытием?",
                    "Сохранение", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    SaveButton_Click(sender, e);
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    return;
                }
            }

            var openDialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                DefaultExt = "txt",
                Title = "Открыть текстовый файл"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    string content = File.ReadAllText(openDialog.FileName);
                    MainTextBox.Text = content;
                    _currentFilePath = openDialog.FileName;
                    _isTextChanged = false;
                    UpdateTitle();

                    MessageBox.Show("Файл успешно открыт!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Сохранить файл
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFilePath == null)
            {
                // Если файл еще не сохранен, вызываем диалог "Сохранить как"
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                    DefaultExt = "txt",
                    FileName = "новый документ.txt",
                    Title = "Сохранить текстовый файл"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    _currentFilePath = saveDialog.FileName;
                }
                else
                {
                    return;
                }
            }

            try
            {
                File.WriteAllText(_currentFilePath, MainTextBox.Text);
                _isTextChanged = false;
                UpdateTitle();

                MessageBox.Show("Файл успешно сохранен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Очистить текст
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(MainTextBox.Text)) return;

            var result = MessageBox.Show("Очистить весь текст?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainTextBox.Clear();
                _currentFilePath = null;
                _isTextChanged = false;
                UpdateTitle();
            }
        }

        // Изменение шрифта
        private void FontFamilyComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (MainTextBox == null) return;

            var selectedItem = FontFamilyComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (selectedItem != null)
            {
                string fontName = selectedItem.Content.ToString();
                MainTextBox.FontFamily = new FontFamily(fontName);
            }
        }

        // Изменение размера шрифта
        private void FontSizeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (MainTextBox == null) return;

            var selectedItem = FontSizeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (selectedItem != null && double.TryParse(selectedItem.Content.ToString(), out double fontSize))
            {
                MainTextBox.FontSize = fontSize;
            }
        }

        // Изменение цвета
        private void ColorComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (MainTextBox == null) return;

            var selectedItem = ColorComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (selectedItem != null)
            {
                string colorName = selectedItem.Tag?.ToString() ?? "Black";

                switch (colorName)
                {
                    case "Black":
                        MainTextBox.Foreground = new SolidColorBrush(Colors.Black);
                        break;
                    case "Red":
                        MainTextBox.Foreground = new SolidColorBrush(Colors.Red);
                        break;
                    case "Blue":
                        MainTextBox.Foreground = new SolidColorBrush(Colors.Blue);
                        break;
                    case "Green":
                        MainTextBox.Foreground = new SolidColorBrush(Colors.Green);
                        break;
                    case "Purple":
                        MainTextBox.Foreground = new SolidColorBrush(Colors.Purple);
                        break;
                    case "Orange":
                        MainTextBox.Foreground = new SolidColorBrush(Colors.Orange);
                        break;
                }
            }
        }

        // Жирный текст
        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainTextBox == null) return;

            if (MainTextBox.FontWeight == FontWeights.Normal)
            {
                MainTextBox.FontWeight = FontWeights.Bold;
            }
            else
            {
                MainTextBox.FontWeight = FontWeights.Normal;
            }
        }

        // Курсив
        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainTextBox == null) return;

            if (MainTextBox.FontStyle == FontStyles.Normal)
            {
                MainTextBox.FontStyle = FontStyles.Italic;
            }
            else
            {
                MainTextBox.FontStyle = FontStyles.Normal;
            }
        }

        // Подчеркнутый
        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainTextBox == null) return;

            if (MainTextBox.TextDecorations == null || MainTextBox.TextDecorations.Count == 0)
            {
                MainTextBox.TextDecorations = TextDecorations.Underline;
            }
            else
            {
                MainTextBox.TextDecorations = null;
            }
        }

        // Обработка закрытия окна
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (_isTextChanged)
            {
                var result = MessageBox.Show("Сохранить изменения перед выходом?",
                    "Сохранение", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    SaveButton_Click(this, new RoutedEventArgs());
                }
                else if (result == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                }
            }

            base.OnClosing(e);
        }
    }
}