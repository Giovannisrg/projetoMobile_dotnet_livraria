namespace ProjetoMobileNovo;

public partial class TelaMenu : ContentPage
{
	public TelaMenu()
	{
		InitializeComponent();
	}
    private async void OnEditoras(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaEditoras());
    }

    private async void OnLivros(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaLivros());
    }

    private async void OnAutores(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaAutores());
    }
    private async void OnSobre(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaSobre());
    }
}