using A8Etapa3OGLYGP.Models;
using A8Etapa3OGLYGP.ViewModels;

namespace A8Etapa3OGLYGP
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _vm;
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.LoadAsync();
        }

        void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Solicitud s)
            {
                _vm.Current = new Solicitud
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Curp = s.Curp,
                    Nss = s.Nss,
                    Comentarios = s.Comentarios,
                    FechaRegistro = s.FechaRegistro
                };
            }
        }
    }
}
