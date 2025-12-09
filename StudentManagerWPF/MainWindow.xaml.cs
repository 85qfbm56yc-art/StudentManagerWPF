using System;
using System.Windows;
using System;
using System.IO;
using System.Windows;

namespace StudentManagerWPF
{
    public partial class MainWindow : Window
    {
        private string dataFile = "students.txt";

        public MainWindow()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            if (!File.Exists(dataFile))
            {
                File.WriteAllText(dataFile,
                    "Иванов,Иван,ИСП-101,15.05.2000\n" +
                    "Петрова,Мария,ИСП-102,20.03.2001\n" +
                    "Сидоров,Алексей,ИСП-101,10.11.2000");
            }
        }

        // 1. Показать всех
        private void BtnShow_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string[] students = File.ReadAllLines(dataFile);
                txtOutput.Clear();
                txtOutput.AppendText("=== ВСЕ СТУДЕНТЫ ===\n\n");

                for (int i = 0; i < students.Length; i++)
                {
                    string[] data = students[i].Split(',');
                    if (data.Length >= 4)
                    {
                        txtOutput.AppendText($"{i + 1}. {data[0]} {data[1]}\n");
                        txtOutput.AppendText($"   Группа: {data[2]}\n");
                        txtOutput.AppendText($"   Дата: {data[3]}\n");
                        txtOutput.AppendText("   ---------\n");
                    }
                }
                txtOutput.AppendText($"\nВсего: {students.Length} студентов");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // 2. Добавить студента
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Window inputWindow = new Window
            {
                Title = "Добавить студента",
                Width = 300,
                Height = 250,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            System.Windows.Controls.StackPanel panel = new System.Windows.Controls.StackPanel();
            panel.Margin = new Thickness(20);

            System.Windows.Controls.TextBox txtLastName = new System.Windows.Controls.TextBox();
            txtLastName.Margin = new Thickness(0, 0, 0, 10);
            txtLastName.Height = 25;
            panel.Children.Add(new System.Windows.Controls.Label { Content = "Фамилия:" });
            panel.Children.Add(txtLastName);

            System.Windows.Controls.TextBox txtFirstName = new System.Windows.Controls.TextBox();
            txtFirstName.Margin = new Thickness(0, 0, 0, 10);
            txtFirstName.Height = 25;
            panel.Children.Add(new System.Windows.Controls.Label { Content = "Имя:" });
            panel.Children.Add(txtFirstName);

            System.Windows.Controls.TextBox txtGroup = new System.Windows.Controls.TextBox();
            txtGroup.Margin = new Thickness(0, 0, 0, 10);
            txtGroup.Height = 25;
            txtGroup.Text = "ИСП-";
            panel.Children.Add(new System.Windows.Controls.Label { Content = "Группа:" });
            panel.Children.Add(txtGroup);

            System.Windows.Controls.Button btnSave = new System.Windows.Controls.Button
            {
                Content = "Сохранить",
                Height = 30,
                Width = 100,
                HorizontalAlignment = HorizontalAlignment.Center,
                Background = System.Windows.Media.Brushes.LightGreen
            };

            btnSave.Click += (s, ev) =>
            {
                if (!string.IsNullOrWhiteSpace(txtLastName.Text) &&
                    !string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    string newStudent = $"{txtLastName.Text},{txtFirstName.Text},{txtGroup.Text},{DateTime.Now:dd.MM.yyyy}";
                    File.AppendAllText(dataFile, "\n" + newStudent);
                    MessageBox.Show("Студент добавлен!");
                    inputWindow.

Close();
                    BtnShow_Click(null, null);
                }
            };

            panel.Children.Add(btnSave);
            inputWindow.Content = panel;
            inputWindow.ShowDialog();
        }

        // 3. Поиск по группе
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            Window searchWindow = new Window
            {
                Title = "Поиск по группе",
                Width = 300,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            System.Windows.Controls.StackPanel panel = new System.Windows.Controls.StackPanel();
            panel.Margin = new Thickness(20);

            panel.Children.Add(new System.Windows.Controls.Label { Content = "Введите группу:" });

            System.Windows.Controls.TextBox txtGroup = new System.Windows.Controls.TextBox
            {
                Margin = new Thickness(0, 10, 0, 10),
                Height = 25,
                Text = "ИСП-"
            };
            panel.Children.Add(txtGroup);

            System.Windows.Controls.Button btnSearch = new System.Windows.Controls.Button
            {
                Content = "Найти",
                Height = 30,
                Width = 100,
                HorizontalAlignment = HorizontalAlignment.Center,
                Background = System.Windows.Media.Brushes.LightBlue
            };

            btnSearch.Click += (s, ev) =>
            {
                string group = txtGroup.Text.Trim();
                if (!string.IsNullOrEmpty(group))
                {
                    searchWindow.Close();
                    PerformSearch(group);
                }
            };

            panel.Children.Add(btnSearch);
            searchWindow.Content = panel;
            searchWindow.ShowDialog();
        }

        private void PerformSearch(string group)
        {
            try
            {
                string[] allStudents = File.ReadAllLines(dataFile);
                txtOutput.Clear();
                txtOutput.AppendText($"=== ПОИСК: {group} ===\n\n");

                int found = 0;
                foreach (string student in allStudents)
                {
                    string[] data = student.Split(',');
                    if (data.Length >= 3 && data[2].Contains(group))
                    {
                        txtOutput.AppendText($"{data[0]} {data[1]}\n");
                        txtOutput.AppendText($"Группа: {data[2]}\n");
                        txtOutput.AppendText("────────────\n");
                        found++;
                    }
                }

                if (found == 0)
                {
                    txtOutput.AppendText("Не найдено\n");
                }
                else
                {
                    txtOutput.AppendText($"\nНайдено: {found} студентов");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // 4. Выход
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Выйти из программы?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}