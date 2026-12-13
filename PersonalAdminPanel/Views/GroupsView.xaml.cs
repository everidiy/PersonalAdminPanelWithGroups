using PersonalAdminPanel.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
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
        public static ObservableCollection<GroupModel> groups = new ObservableCollection<GroupModel>();

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        static readonly string dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "groups.json");

        static GroupsView()
        {
            LoadGroups();
            groups.CollectionChanged += (s, e) => SaveGroups();
        }

        public GroupsView()
        {
            InitializeComponent();

            GroupsItemsControl.ItemsSource = groups;
            UpdateEmptyState();

            groups.CollectionChanged += (s, e) =>
            {
                UpdateEmptyState();
            };
        }

        private static void LoadGroups()
        {
            try
            {
                if (File.Exists(dataFilePath))
                {
                    string json = File.ReadAllText(dataFilePath);
                    var loadedList = JsonSerializer.Deserialize<ObservableCollection<GroupModel>>(json);
                    if (loadedList != null) groups = loadedList;
                }
            }
            catch { }
        }

        public static void SaveGroups()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(groups, options);
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения списка: {ex.Message}");
            }
        }


        private void DeleteGroup_Click(object sender, RoutedEventArgs e)
        {
            DeleteGroup(sender);
        }

        private void UpdateEmptyState()
        {
            EmptyStatePanel.Visibility = groups.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }


        private async void DeleteGroup(object sender)
        {
            if (sender is Button btn && btn.DataContext is GroupModel group)
            {
                if (group.IsRunning)
                {
                    CloseGroup(group);
                }

                groups.Remove(group);
            }
        }

        private void CloseGroup(GroupModel group)
        {
            foreach (var program in group.Programs)
            {
                try
                {
                    var proc = program.RunningProcess;
                    if (proc != null && !proc.HasExited)
                    {
                        if (!proc.CloseMainWindow())
                        {
                            proc.Kill(true);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось закрыть {program.Name}: {ex.Message}");
                }
                finally
                {
                    program.IsRunning = false;
                    program.RunningProcess = null;
                }
            }
        }

        private void AddNewGroup_Click(object sender, RoutedEventArgs e)
        {
            AddNewGroup();
        }

        private void AddNewGroup()
        {
            ShowModal(new AddGroupView(groups, CloseModal));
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
            LaunchOrCloseGroup(sender);
        }

        public async void LaunchOrCloseGroup(object sender)
        {
            if (sender is Button btn && btn.DataContext is GroupModel group)
            {
                if (group.IsRunning)
                {
                    CloseGroup(group);
                    return;
                }

                try
                {
                    foreach (var program in group.Programs)
                    {
                        if (program.IsRunning)
                            continue;

                        Process process = new Process
                        {
                            StartInfo = new ProcessStartInfo
                            {
                                FileName = program.Path,
                                WorkingDirectory = Path.GetDirectoryName(program.Path),
                                UseShellExecute = true
                            },
                            EnableRaisingEvents = true
                        };

                        process.Exited += (s, args) =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                program.IsRunning = false;
                                program.RunningProcess = null;
                            });
                        };

                        if (process.Start())
                        {
                            if (process.HasExited)
                            {
                                program.IsRunning = false;
                                program.RunningProcess = null;
                            }
                            else
                            {
                                program.RunningProcess = process;
                                program.IsRunning = true;

                                await Task.Run(async () =>
                                {
                                    for (int i = 0; i < 50; i++)
                                    {
                                        process.Refresh();
                                        if (process.HasExited || process.MainWindowHandle != IntPtr.Zero) break;

                                        await Task.Delay(100);
                                    }

                                    await Task.Delay(150);
                                });

                                Window myWindow = Window.GetWindow(this);
                                if (myWindow != null && !process.HasExited && process.MainWindowHandle != IntPtr.Zero)
                                {
                                    IntPtr myHandle = new WindowInteropHelper(myWindow).Handle;
                                    SetWindowPos(process.MainWindowHandle, myHandle, 0, 0, 0, 0, ProgramsView.SWP_NOMOVE | ProgramsView.SWP_NOSIZE | ProgramsView.SWP_NOACTIVATE);
                                    myWindow.Activate();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка запуска: {ex.Message}");
                }
            }
        }
    }
}
