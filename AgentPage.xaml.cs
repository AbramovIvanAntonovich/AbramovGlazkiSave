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
        public AgentPage()
        {
            InitializeComponent();
            var currentagent = AbramovGlazkiSaveDBEntities.GetContext().Agent.ToList();
            AgentListView.ItemsSource = currentagent;
            AgentComboBox.SelectedIndex = 0;
            AgentTypeComboBox.SelectedIndex = 0;
            UpdateAgent();
        }
        private void UpdateAgent()
        {
            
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
            currentagent = currentagent.Where(p => (p.Title.ToLower().Contains(TBoxSearch.Text.ToLower()))|| (p.Phone.ToLower().Contains(TBoxSearch.Text.ToLower())) || (p.Email.ToLower().Contains(TBoxSearch.Text.ToLower())) || (p.currectphone.ToLower().Contains(TBoxSearch.Text.ToLower()))).ToList();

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
            //ff
            if (AgentComboBox.SelectedIndex == 3)
            {
                if (RButtonDown.IsChecked.Value)
                    currentagent = currentagent.OrderByDescending(p => p.Priority).ToList();
                if (RButtonUp.IsChecked.Value)
                    currentagent = currentagent.OrderBy(p => p.Priority).ToList();
            }
                
            AgentListView.ItemsSource = currentagent.ToList();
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
    }
}
