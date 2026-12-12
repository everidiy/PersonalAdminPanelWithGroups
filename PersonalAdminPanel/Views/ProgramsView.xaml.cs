using Microsoft.Win32;
using PersonalAdminPanel.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace PersonalAdminPanel.Views
{
    /// <summary>
    /// Логика взаимодействия для ProgramsView.xaml
    /// </summary>
    public partial class ProgramsView : UserControl
    {
        private ObservableCollection<ProgramModel> programs = new ObservableCollection<ProgramModel>();

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE = 0x0010;

        private readonly string dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "programs.json");

        public ProgramsView()
        {
            InitializeComponent();

            LoadPrograms();

            ProgramsItemsControl.ItemsSource = programs;
            UpdateEmptyState();

            programs.CollectionChanged += (s, e) =>
            {
                UpdateEmptyState();
                SavePrograms();
            };
        }

        private void GetNeededProgram()
        {
            string filterText = FilterTextBox.Text.ToLower();
            var filteredPrograms = string.IsNullOrWhiteSpace(filterText) ? programs : new ObservableCollection<ProgramModel>(programs.Where(p => p.Name.ToLower().Contains(filterText)));
            ProgramsItemsControl.ItemsSource = filteredPrograms;
        }

        private void FilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            GetNeededProgram();
        }

        private void LoadPrograms()
        {
            try
            {
                if (File.Exists(dataFilePath))
                {
                    string json = File.ReadAllText(dataFilePath);
                    var loadedList = JsonSerializer.Deserialize<ObservableCollection<ProgramModel>>(json);
                    if (loadedList != null) programs = loadedList;
                }
            }
            catch { }
        }

        private void SavePrograms()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(programs, options);
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения списка: {ex.Message}");
            }
        }

        private void AddNewProgram_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            //AddNewProgram();
            ShowModal(new AddProgramView());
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

        private void DeleteProgram_Click(object sender, RoutedEventArgs e)
        {
            DeleteProgram(sender);
        }

        private void UpdateEmptyState()
        {
            EmptyStatePanel.Visibility = programs.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }


        private async void DeleteProgram(object sender)
        {
            if (sender is Button btn && btn.DataContext is ProgramModel program)
            {
                if (program.IsRunning && program.RunningProcess != null)
                {
                    CloseProgram(program);
                    return;
                }

                programs.Remove(program);
            }
        }

        private void AddNewProgram()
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

                ProgramModel program = new ProgramModel
                {
                    Name = Path.GetFileNameWithoutExtension(path),
                    Path = path,
                };

                programs.Add(program);
            }
        }

        private async void LaunchOrCloseProgram_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            LaunchOrCloseProgram(sender);
        }

        private async void LaunchOrCloseProgram(object sender)
        {
            if (sender is Button btn && btn.DataContext is ProgramModel program)
            {
                if (program.IsRunning && program.RunningProcess != null)
                {
                    CloseProgram(program);
                    return;
                }

                try
                {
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
                            SetWindowPos(process.MainWindowHandle, myHandle, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
                            myWindow.Activate();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка запуска: {ex.Message}");
                }
            }
        }

        private void CloseProgram(ProgramModel program)
        {
            try
            {
                var proc = program.RunningProcess;
                if (proc != null && !proc.HasExited)
                {
                    bool closed = proc.CloseMainWindow();

                    if (!closed)
                    {
                        proc.Kill();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось закрыть программу: {ex.Message}");
            }
        }
    }
}