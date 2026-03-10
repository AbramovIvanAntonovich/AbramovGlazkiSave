using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AbramovGlazkiSave
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Agent _currentAgent = new Agent();
        public AddEditPage(Agent SelectedAgent)
        {
            InitializeComponent();

            if (SelectedAgent != null)
            {
                _currentAgent = SelectedAgent;
                DeleteButton.Visibility = Visibility.Visible;
            }
            else
            {
                DeleteButton.Visibility = Visibility.Hidden;
            }
            this.Unloaded += AddEditPage_Unloaded;
            ChangeAgentType.SelectedIndex = SelectedAgent.AgentTypeID - 1;
            DataContext = _currentAgent;
        }

        private void AcceptButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(_currentAgent.Title))
                errors.AppendLine("Укажите наименование агента");
            if (string.IsNullOrWhiteSpace(_currentAgent.Address))
                errors.AppendLine("Укажите адресс");
            if (string.IsNullOrWhiteSpace(_currentAgent.DirectorName))
                errors.AppendLine("Укажите ФИО директора");
            if (ChangeAgentType.SelectedItem == null)
                errors.AppendLine("Укажите тип агента");
            else
                _currentAgent.AgentTypeID = ChangeAgentType.SelectedIndex + 1;
            if (string.IsNullOrWhiteSpace(_currentAgent.Priority.ToString()))
                errors.AppendLine("Укажите приоритет агента");
            if (_currentAgent.Priority <= 0)
                errors.AppendLine("Укажите положительный приоритет агента");
            if (string.IsNullOrWhiteSpace(_currentAgent.INN))
                errors.AppendLine("Укажите ИНН агента");
            if (string.IsNullOrWhiteSpace(_currentAgent.KPP))
                errors.AppendLine("Укажите КПП агента");
            if (string.IsNullOrWhiteSpace(_currentAgent.Phone))
                errors.AppendLine("Укажите телефон агента");
            else
            {
                string AgentPhone = _currentAgent.Phone.Replace("(", "").Replace("-", "").Replace("+", "");
                if (AgentPhone.Length < 2)
                    errors.AppendLine("Укажите правильно телефон агента");
                else if (((AgentPhone[1] == '9' || AgentPhone[1] == '4' || AgentPhone[1] == '8') && AgentPhone.Length != 11)
                    || (AgentPhone[1] == '3' && AgentPhone.Length != 12))
                    errors.AppendLine("Укажите правильно телефон агента");

            }
            if (string.IsNullOrWhiteSpace(_currentAgent.Email))
                errors.AppendLine("Укажите почту агента");
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (_currentAgent.ID == 0)
                AbramovGlazkiSaveDBEntities.GetContext().Agent.Add(_currentAgent);
            try
            {
                AbramovGlazkiSaveDBEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена");
                manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }
        private void AddEditPage_Unloaded(object sender, RoutedEventArgs e)//функция для отмены изменений при нажатии кнопки назад
        {
            if ((_currentAgent.ID != 0) && _currentAgent != null)
            {
                var entry = AbramovGlazkiSaveDBEntities.GetContext().Entry(_currentAgent);
                if (entry.State != System.Data.Entity.EntityState.Unchanged)
                {
                    entry.Reload();
                }
            }
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if ((MessageBox.Show("Вы точно хотите выполнить удаление?", "Внимание!", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes))
            {
                try
                {
                    AbramovGlazkiSaveDBEntities.GetContext().Agent.Remove(_currentAgent);
                    AbramovGlazkiSaveDBEntities.GetContext().SaveChanges();
                    MessageBox.Show("информация сохранена");
                    manager.MainFrame.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void ChangeButton_Click(object sender, RoutedEventArgs e)
        {
            string agentsFolder = System.IO.Path.Combine(Directory.GetParent(Environment.CurrentDirectory).Parent.FullName, "agents");
            var dialog = new OpenFileDialog
            {
                Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp",
                InitialDirectory = agentsFolder
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    if (!System.IO.Path.GetDirectoryName(dialog.FileName).StartsWith(agentsFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Выбирайте изображения только из папки 'agents'", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    _currentAgent.Logo = @"agents\" + System.IO.Path.GetFileName(dialog.FileName);
                    LogoImage.Source = new BitmapImage(new Uri(dialog.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        }

    }
}
