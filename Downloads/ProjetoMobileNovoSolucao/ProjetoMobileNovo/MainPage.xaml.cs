namespace ProjetoMobileNovo
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnAcessar(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///Menu");

        }
    }

}
