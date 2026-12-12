using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace PersonalAdminPanel.Models
{
    class GroupModel
    {
        public string? Name { get; set; }

        public string Icon { get; set; } = "📁";

        public ObservableCollection<ProgramModel> Programs { get; set; } = new ObservableCollection<ProgramModel>();

        [JsonIgnore]
        public string ProgramsCountText => $"{Programs.Count} прогр.";

        [JsonIgnore]
        public string ProgramsSummary => Programs.Count > 0 ? string.Join(" · ", Programs.Select(p => p.Name)) : "Нет добавленных программ";

        [JsonIgnore]
        public bool _isRunning { get; set; }

        [JsonIgnore]
        public bool IsRunning => Programs.Any(p => p.IsRunning);

        [JsonIgnore]
        public string ButtonText => IsRunning ? "■  Закрыть всё" : "▶  Запустить группу";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? prop = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
