using PersonalAdminPanel.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace PersonalAdminPanel.Views
{
    /// <summary>
    /// Логика взаимодействия для GroupsView.xaml
    /// </summary>
    public partial class GroupsView : UserControl
    {
        private ObservableCollection<GroupModel> groups = new ObservableCollection<GroupModel>();

        private readonly string dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "groups.json");

        public GroupsView()
        {
            InitializeComponent();
        }

        private void AddNewGroup_Click(object sender, RoutedEventArgs e)
        {
            AddNewGroup();
        }

        private void AddNewGroup()
        {
            ShowModal(new AddGroupView());
        }

        private bool isClosing = false;
        private void ShowModal(UserControl view)
        {
            isClosing = false;

            ProgramModalWindow.Content = view;

            // Показываем затемнение
            ModalOverlay.Visibility = Visibility.Visible;
            ModalOverlay.Opacity = 0;

            // Начальное состояние окна
            ModalCardScale.ScaleX = 0.92;
            ModalCardScale.ScaleY = 0.92;
            ModalCard.Opacity = 0;

            // Блюр основного интерфейса
            var blur = new BlurEffect
            {
                Radius = 0
            };

            MainContent.Effect = blur;

            // Анимация затемнения
            var fadeBackground = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(220),
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseOut
                }
            };

            ModalOverlay.BeginAnimation(OpacityProperty, fadeBackground);

            // Анимация блюра
            blur.BeginAnimation(BlurEffect.RadiusProperty,
                new DoubleAnimation
                {
                    From = 0,
                    To = 9,
                    Duration = TimeSpan.FromMilliseconds(250),
                    EasingFunction = new QuadraticEase
                    {
                        EasingMode = EasingMode.EaseOut
                    }
                });

            // Появление окна
            var duration = TimeSpan.FromMilliseconds(250);

            ModalCard.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, duration));

            var scaleAnimation = new DoubleAnimation
            {
                From = 0.92,
                To = 1,
                Duration = duration,
                EasingFunction = new BackEase
                {
                    Amplitude = 0.12,
                    EasingMode = EasingMode.EaseOut
                }
            };

            ModalCardScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
            ModalCardScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
        }

        private void ModalOverlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.OriginalSource == ModalOverlay)
                CloseModal();
        }

        public void CloseModal()
        {
            if (isClosing)
                return;

            isClosing = true;

            var duration = TimeSpan.FromMilliseconds(180);

            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = duration,
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseIn
                }
            };

            var scaleOut = new DoubleAnimation
            {
                From = 1,
                To = 0.95,
                Duration = duration,
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseIn
                }
            };

            ModalCard.BeginAnimation(OpacityProperty, fadeOut);
            ModalOverlay.BeginAnimation(OpacityProperty, fadeOut);

            ModalCardScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleOut);
            ModalCardScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleOut);

            if (MainContent.Effect is BlurEffect blur)
            {
                blur.BeginAnimation(BlurEffect.RadiusProperty,
                    new DoubleAnimation(9, 0, duration));
            }

            // Удаляем окно после завершения анимации
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = duration
            };

            timer.Tick += (s, e) =>
            {
                timer.Stop();

                ModalOverlay.Visibility = Visibility.Collapsed;
                ProgramModalWindow.Content = null;
                MainContent.Effect = null;

                ModalCard.Opacity = 1;
                ModalCardScale.ScaleX = 1;
                ModalCardScale.ScaleY = 1;

                isClosing = false;
            };

            timer.Start();
        }

        private void LaunchOrCloseGroup_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteGroup_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
