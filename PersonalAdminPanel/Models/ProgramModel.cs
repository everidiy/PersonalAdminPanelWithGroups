using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PersonalAdminPanel.Models
{
    internal class ProgramModel : INotifyPropertyChanged
    {
        public string? Name { get; set; }
        public string? Path { get; set; }

        [JsonIgnore]
        public string FileName => System.IO.Path.GetFileName(Path);

        [JsonIgnore]
        public ImageSource? IconImage
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Path) || !File.Exists(Path)) return null;

                try
                {
                    Icon? sysIcon = Icon.ExtractAssociatedIcon(Path);
                    if (sysIcon != null)
                    {
                        return Imaging.CreateBitmapSourceFromHIcon(sysIcon.Handle, Int32Rect.Empty,
                            BitmapSizeOptions.FromEmptyOptions());
                    }
                }
                catch { }

                return null;
            }
        }

        [JsonIgnore]
        public Process? RunningProcess { get; set; }

        [JsonIgnore]
        public bool _isRunning { get; set; }

        [JsonIgnore]
        public bool IsRunning
        {
            get => _isRunning; 
            set
            {
                _isRunning = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ButtonText));
            }
        }

        [JsonIgnore]
        public string ButtonText => IsRunning ? "■  Закрыть" : "▶  Запустить";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? prop = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
