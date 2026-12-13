using Microsoft.Win32;
using PersonalAdminPanel.Models;
using PersonalAdminPanel.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace PersonalAdminPanel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<ProgramModel> programs = new();

        public ObservableCollection<GroupModel> groups = new();

        private ProgramModel? _selectedProgram;

        private List<Button> _navButtons;

        private readonly Brush _activeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1B3156"));
        private readonly Brush _activeFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#65A0FF"));
        private readonly Brush _normalBg = Brushes.Transparent;
        private readonly Brush _normalFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8998B1"));

        private ProgramsView? programsView;
        private GroupsView? groupsView;
        private ICollectionView? dashboardProgramsView;

        public MainWindow()
        {
            InitializeComponent();

            programsView = new ProgramsView();
            groupsView = new GroupsView();

            programs = ProgramsView.programs;
            groups = GroupsView.groups;

            dashboardProgramsView = new ListCollectionView(programs);
            dashboardProgramsView.Filter = item =>
            {
                if (item is not ProgramModel program)
                    return false;

                string searchText = FilterTextBox.Text.Trim();
                return string.IsNullOrWhiteSpace(searchText)
                    || (program.Name?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (program.FileName?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false);
            };

            LoadGroups();

            CheckAndCreateItems();

            _navButtons = new List<Button> { 
                BtnDashboard, 
                BtnPrograms, 
                BtnGroups, 
                BtnSettings 
            };

            SetActiveTab(BtnDashboard);

            programs.CollectionChanged += (s, e) => CheckAndCreateItems();
            groups.CollectionChanged += (s, e) => CheckAndCreateItems();
        }

        private void CheckAndCreateItems()
        {
            ProgramsContainer.ItemsSource = dashboardProgramsView;
            GroupsContainer.ItemsSource = groups;
        }

        private void SetActiveTab(Button activeButton)
        {
            foreach (var button in _navButtons)
            {
                if (button == activeButton)
                {
                    button.Background = _activeBg;
                    button.Foreground = _activeFg;
                }
                else
                {
                    button.Background = _normalBg;
                    button.Foreground = _normalFg;
                }
            }
        }

        private void ShowMainDashboard()
        {
            MainPanelContent.Visibility = Visibility.Visible;
            OtherContent.Visibility = Visibility.Collapsed;
            OtherContent.Content = null;
        }

        private void SwitchView(UserControl view)
        {
            MainPanelContent.Visibility = Visibility.Collapsed;
            OtherContent.Visibility = Visibility.Visible;
            OtherContent.Content = view;
        }

        private void Main_Click(object sender, RoutedEventArgs e)
        {
            ShowMainDashboard();
            SetActiveTab(sender as Button);
        }

        private void Programs_Click(object sender, RoutedEventArgs e)
        {
            SwitchView(programsView);
            SetActiveTab(sender as Button);
        }

        private void Groups_Click(object sender, RoutedEventArgs e)
        {
            SwitchView(groupsView);
            SetActiveTab(sender as Button);
        }

        private void GetNeededProgram()
        {
            dashboardProgramsView?.Refresh();
        }

        private void FilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            GetNeededProgram();
        }

        private void LaunchOrCloseProgram_Click(object sender, RoutedEventArgs e)
        {
            programsView.LaunchOrCloseProgram(sender);
        }

        private void LaunchOrCloseGroup_Click(object sender, RoutedEventArgs e)
        {
            groupsView.LaunchOrCloseGroup(sender);
        }

        private void LoadGroups()
        {
            GroupComboBox.ItemsSource = groups;
        }

        private void AddProgram_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProgram == null)
            {
                MessageBox.Show("Сначала выберите файл программы.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string programName = ProgramNameText.Text.Trim();

            programs.Add(_selectedProgram);

            if (GroupComboBox.SelectedItem is GroupModel selectedGroup)
            {
                selectedGroup.Programs.Add(_selectedProgram);
                GroupsView.SaveGroups();
            }

            _selectedProgram = null;
            ProgramNameText.Text = string.Empty;
            ProgramPathText.Text = string.Empty;
            GroupComboBox.SelectedIndex = -1;
        }

        private void BrowseProgram_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Выберите исполняемый файл программы",
                Filter = "Программы (*.exe)|*.exe|Ярлыки (*.lnk)|*.lnk|Все файлы (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Multiselect = false
            };

            if (ofd.ShowDialog() == true)
            {
                string path = ofd.FileName;

                _selectedProgram = new ProgramModel
                {
                    Name = Path.GetFileNameWithoutExtension(path),
                    Path = path,
                };

                ProgramNameText.Text = _selectedProgram.Name;
                ProgramPathText.Text = path;
            }
        }

        private void AddGroup_Click(object sender, RoutedEventArgs e)
        {
            var newGroup = GroupNameText.Text.ToString().Trim();

            if (string.IsNullOrWhiteSpace(newGroup))
            {
                MessageBox.Show("Введите название группы.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            GroupModel temp = new GroupModel
            {
                Name = newGroup
            };
            groups.Add(temp);

            GroupNameText.Text = string.Empty;
        }
    }
}