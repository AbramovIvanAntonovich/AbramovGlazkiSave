using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для AgentPage.xaml
    /// </summary>
    public partial class AgentPage : Page
    {
        private List<Agent> _allServices;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages;
        private int _maxVisiblePages = 5;


        private void ShowPage()
        {
            _totalPages = (int)Math.Ceiling(_allServices.Count / (double)_pageSize);
            _totalPages = _totalPages == 0 ? 1 : _totalPages;

            if (_currentPage < 1) _currentPage = 1;
            if (_currentPage > _totalPages) _currentPage = _totalPages;

            int skip = (_currentPage - 1) * _pageSize;
            AgentListView.ItemsSource = _allServices.Skip(skip).Take(_pageSize).ToList();

            UpdateSimplePagination();

        }
        private void UpdateSimplePagination()
        {
            _totalPages = (int)Math.Ceiling(_allServices.Count / (double)_pageSize);
            _totalPages = _totalPages == 0 ? 1 : _totalPages;

            int skip = (_currentPage - 1) * _pageSize;
            AgentListView.ItemsSource = _allServices.Skip(skip).Take(_pageSize).ToList();
            PagesPanel.Children.Clear();

            int startPage = Math.Max(1, _currentPage - _totalPages / 2);
            int endPage = Math.Min(_totalPages, startPage + _totalPages - 1);

            startPage = Math.Max(1, endPage - _totalPages + 1);
            for (int i = startPage; i <= endPage; i++)
            {
                var pageButton = new Button
                {
                    Content = i.ToString(),
                    Width = 30,
                    Margin = new Thickness(2),
                    Background = i == _currentPage ? Brushes.LightBlue : Brushes.LightGray
                };

                int page = i;
                pageButton.Click += (s, e) => { _currentPage = page; ShowPage(); };

                PagesPanel.Children.Add(pageButton);
            }
            RecordsInfoTextBlock.Text = $"Записей: {_allServices.Count}, Страница {_currentPage} из {_totalPages}";

        }
        public AgentPage()
        {
            InitializeComponent();
            var currentagent = AbramovGlazkiSaveDBEntities.GetContext().ProductType.ToList();
            AgentComboBox.SelectedIndex = 0;
            AgentTypeComboBox.SelectedIndex = 0;
            UpdateAgent();
            ShowPage();

            
        }
        public void UpdateAgent()
        {
           
            //конец
            var currentagent = AbramovGlazkiSaveDBEntities.GetContext().Agent.ToList();
            if (AgentTypeComboBox.SelectedIndex == 0)
                currentagent = currentagent.ToList();
            if (AgentTypeComboBox.SelectedIndex == 1)
                currentagent = currentagent.Where(p => (p.AgentTypeString == "ЗАО")).ToList();
            if (AgentTypeComboBox.SelectedIndex == 2)
                currentagent = currentagent.Where(p => (p.AgentTypeString == "МКК")).ToList();
            if (AgentTypeComboBox.SelectedIndex == 3)
                currentagent = currentagent.Where(p => (p.AgentTypeString == "МФО")).ToList();
            if (AgentTypeComboBox.SelectedIndex == 4)
                currentagent = currentagent.Where(p => (p.AgentTypeString == "ОАО")).ToList();
            if (AgentTypeComboBox.SelectedIndex == 5)
                currentagent = currentagent.Where(p => (p.AgentTypeString == "ООО")).ToList();
            if (AgentTypeComboBox.SelectedIndex == 6)
                currentagent = currentagent.Where(p => (p.AgentTypeString == "ПАО")).ToList();
            currentagent = currentagent.Where(p => (p.Title.ToLower().Contains(TBoxSearch.Text.ToLower())) ||
            (p.Phone.ToLower().Contains(TBoxSearch.Text.ToLower())) ||
            (p.Email.ToLower().Contains(TBoxSearch.Text.ToLower())) ||
            (p.currectphone.ToLower().Contains(TBoxSearch.Text.ToLower()))).ToList();

            if (AgentComboBox.SelectedIndex == 0)
                AgentListView.ItemsSource = currentagent.ToList();
            if (AgentComboBox.SelectedIndex == 1)
            {
                if (RButtonDown.IsChecked.Value)
                    currentagent = currentagent.OrderByDescending(p => p.Title).ToList();
                else if (RButtonUp.IsChecked.Value)
                    currentagent = currentagent.OrderBy(p => p.Title).ToList();
            }

            if (AgentComboBox.SelectedIndex == 2)
            {
                if (RButtonDown.IsChecked.Value)
                    currentagent = currentagent.OrderByDescending(p => p.Discount).ToList();
                if (RButtonUp.IsChecked.Value)
                    currentagent = currentagent.OrderBy(p => p.Discount).ToList();
            }
            if (AgentComboBox.SelectedIndex == 3)
            {
                if (RButtonDown.IsChecked.Value)
                    currentagent = currentagent.OrderByDescending(p => p.Priority).ToList();
                if (RButtonUp.IsChecked.Value)
                    currentagent = currentagent.OrderBy(p => p.Priority).ToList();
            }

            AgentListView.ItemsSource = currentagent.ToList();
            _allServices = currentagent.ToList();
            _currentPage = 1;
            ShowPage();
        }
        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateAgent();

        }

        private void AgentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgent();
        }

        private void RButtonDown_Checked(object sender, RoutedEventArgs e)
        {
            UpdateAgent();
        }

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            UpdateAgent();
        }

        private void AgentTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgent();
        }

        private void LeftDirButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPage--;
            ShowPage();
            UpdateAgent();
        }

        private void RightDirButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPage++;
            ShowPage();
            UpdateAgent();
        }

        private void ListPageBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            UpdateAgent();
            ShowPage();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Agent));
            ShowPage();
            UpdateAgent();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            manager.MainFrame.Navigate(new AddEditPage(null));
            ShowPage();
            UpdateAgent();

        }

        private void AgentListView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            UpdateAgent();
            ShowPage();

        }

    }
       
}
