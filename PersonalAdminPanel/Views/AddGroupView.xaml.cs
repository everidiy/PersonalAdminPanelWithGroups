using PersonalAdminPanel.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace PersonalAdminPanel.Views
{
    /// <summary>
    /// Логика взаимодействия для AddGroupView.xaml
    /// </summary>
    public partial class AddGroupView : UserControl
    {
        public static ObservableCollection<GroupModel> _groups;

        private readonly Action _closeModal;

        public AddGroupView(ObservableCollection<GroupModel> groups, Action closeModal)
        {
            InitializeComponent();

            _groups = groups;
            _closeModal = closeModal;
        }

        private void CreateGroup_Click(object sender, RoutedEventArgs e)
        {
            var newGroup = GroupNameTextBox.Text.ToString().Trim();

            if (string.IsNullOrWhiteSpace(newGroup))
            {
                MessageBox.Show("Введите название группы.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            GroupModel temp = new GroupModel
            {
                Name = newGroup
            };
            _groups.Add(temp);

            GroupNameTextBox.Text = string.Empty;

            _closeModal.Invoke();
        }
    }
}
