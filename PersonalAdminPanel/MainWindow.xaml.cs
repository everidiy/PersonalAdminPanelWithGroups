using PersonalAdminPanel.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PersonalAdminPanel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Button> _navButtons;

        private readonly Brush _activeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1B3156"));
        private readonly Brush _activeFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#65A0FF"));
        private readonly Brush _normalBg = Brushes.Transparent;
        private readonly Brush _normalFg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8998B1"));

        private ProgramsView? programsView;
        private GroupsView? groupsView;

        public MainWindow()
        {
            InitializeComponent();

            _navButtons = new List<Button> { 
                BtnDashboard, 
                BtnPrograms, 
                BtnGroups, 
                BtnSettings 
            };

            SetActiveTab(BtnDashboard);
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
            programsView ??= new ProgramsView();
            SwitchView(programsView);
            SetActiveTab(sender as Button);
        }

        private void Groups_Click(object sender, RoutedEventArgs e)
        {
            groupsView ??= new GroupsView();
            SwitchView(groupsView);
            SetActiveTab(sender as Button);
        }
    }
}