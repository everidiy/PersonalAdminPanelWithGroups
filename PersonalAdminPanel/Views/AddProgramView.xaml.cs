using Microsoft.Win32;
using PersonalAdminPanel.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace PersonalAdminPanel.Views
{
    /// <summary>
    /// Логика взаимодействия для AddProgramView.xaml
    /// </summary>
    public partial class AddProgramView : UserControl
    {
        private ObservableCollection<GroupModel> groups = GroupsView.groups;

        public static ObservableCollection<ProgramModel> _programs;

        private readonly Action _closeModal;

        private ProgramModel? _selectedProgram;

        public AddProgramView(ObservableCollection<ProgramModel> programs, Action closeModal)
        {
            InitializeComponent();

            LoadGroups();

            _programs = programs;
            _closeModal = closeModal;
        }

        private void LoadGroups()
        {
            GroupComboBox.ItemsSource = groups;
        }

        private void SaveProgram_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProgram == null)
            {
                MessageBox.Show("Сначала выберите файл программы.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string programName = ProgramNameTextBox.Text.Trim();

            _programs.Add(_selectedProgram);

            if (GroupComboBox.SelectedItem is GroupModel selectedGroup)
            {
                selectedGroup.Programs.Add(_selectedProgram);
                GroupsView.SaveGroups();
            }

            _selectedProgram = null;

            _closeModal.Invoke();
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

                ProgramNameTextBox.Text = _selectedProgram.Name;
                ProgramPathTextBox.Text = path;
            }
        }
    }
}
