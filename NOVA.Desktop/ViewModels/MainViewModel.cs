using System;
using System.Collections.Generic;
using System.Text;


using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

using NOVA.Desktop.Commands;
using System.Windows.Input;

using NOVA.Desktop.Services;
using System.Net.Http;

namespace NOVA.Desktop.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand InitializeCommand { get; }
        private string _status = "Status: Idle";
        private readonly NovaApiClient _apiClient = new();
        public ICommand CheckBackendCommand { get; }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }
        public MainViewModel()
        {
            InitializeCommand = new AsyncRelayCommand(InitializeAsync);
            CheckBackendCommand = new AsyncRelayCommand(CheckBackendAsync);
        }

        public async Task InitializeAsync()
        {
            Status = "Status: Initializing NOVA...";

            await Task.Delay(2000);

            Status = "Status: NOVA is now live!";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
        private async Task CheckBackendAsync()
        {
            Status = "Status: Connecting to backend...";

            try
            {
                string result = await _apiClient.CheckHealthAsync();
                Status = $"Backend: {result}";
            }
            catch (HttpRequestException)
            {
                Status = "Error: Cannot connect to backend! :(";
            }
        }
        private bool _isInitializing;
        public bool CanInitialize()
        {
            return !_isInitializing;
        }
    }
}
