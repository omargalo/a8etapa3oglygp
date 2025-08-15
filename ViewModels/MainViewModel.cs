using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using A8Etapa3OGLYGP.Models;
using A8Etapa3OGLYGP.Services;

namespace A8Etapa3OGLYGP.ViewModels
{
    public class MainViewModel : BindableObject
    {
        public ObservableCollection<Solicitud> Items { get; } = new();
        private Solicitud _current = new();
        public Solicitud Current { get => _current; set { _current = value; OnPropertyChanged(); } }

        private readonly ApiClient _api;
        public ICommand LoadCmd { get; }
        public ICommand NewCmd { get; }
        public ICommand SaveCmd { get; }
        public ICommand UpdateCmd { get; }
        public ICommand DeleteCmd { get; }

        public MainViewModel(ApiClient api)
        {
            _api = api;
            LoadCmd = new Command(async () => await LoadAsync());
            NewCmd = new Command(() => Current = new Solicitud());
            SaveCmd = new Command(async () => await SaveAsync());
            UpdateCmd = new Command(async () => await UpdateAsync(), () => Current.Id != Guid.Empty);
            DeleteCmd = new Command(async () => await DeleteAsync(), () => Current.Id != Guid.Empty);
        }

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetAllAsync() ?? [];
            foreach (var s in list) Items.Add(s);
        }

        public async Task SaveAsync()
        {
            await _api.CreateAsync(Current);
            await LoadAsync();
            Current = new Solicitud();
        }

        public async Task UpdateAsync()
        {
            if (Current.Id == Guid.Empty) return;
            await _api.UpdateAsync(Current);
            await LoadAsync();
        }

        public async Task DeleteAsync()
        {
            if (Current.Id == Guid.Empty) return;
            await _api.DeleteAsync(Current.Id);
            await LoadAsync();
            Current = new Solicitud();
        }
    }
}
