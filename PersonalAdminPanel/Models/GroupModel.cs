using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace PersonalAdminPanel.Models
{
    public class GroupModel : INotifyPropertyChanged
    {
        public string? Name { get; set; }

        public string Icon { get; set; } = "📁";

        private ObservableCollection<ProgramModel> _programs = new();
        public ObservableCollection<ProgramModel> Programs
        {
            get => _programs;
            set
            {
                if (_programs != null)
                {
                    _programs.CollectionChanged -= Programs_CollectionChanged;
                    foreach (var item in _programs)
                        item.PropertyChanged -= Program_PropertyChanged;
                }

                _programs = value ?? new ObservableCollection<ProgramModel>();
                _programs.CollectionChanged += Programs_CollectionChanged;
                foreach (var item in _programs)
                    item.PropertyChanged += Program_PropertyChanged;

                NotifyProgramsChanged();
            }
        }

        public GroupModel()
        {
            _programs.CollectionChanged += Programs_CollectionChanged;
        }

        public override string ToString() => Name ?? string.Empty;

        private void Programs_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (ProgramModel item in e.NewItems)
                    item.PropertyChanged += Program_PropertyChanged;
            }
            if (e.OldItems != null)
            {
                foreach (ProgramModel item in e.OldItems)
                    item.PropertyChanged -= Program_PropertyChanged;
            }
            NotifyProgramsChanged();
        }

        private void Program_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ProgramModel.IsRunning))
            {
                OnPropertyChanged(nameof(IsRunning));
                OnPropertyChanged(nameof(ButtonText));
            }
        }

        private void NotifyProgramsChanged()
        {
            OnPropertyChanged(nameof(ProgramsCountText));
            OnPropertyChanged(nameof(ProgramsSummary));
            OnPropertyChanged(nameof(IsRunning));
            OnPropertyChanged(nameof(ButtonText));
        }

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
