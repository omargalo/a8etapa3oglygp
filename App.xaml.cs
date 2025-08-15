namespace A8Etapa3OGLYGP
{
    public partial class App : Application
    {
        public App(MainPage mainPage)
        {
            InitializeComponent();
            MainPage = new NavigationPage(mainPage); // o simplemente: MainPage = mainPage;
        }
    }
}
