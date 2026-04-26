namespace ProjetoMobileNovo;

public partial class TelaCadastrarUsuarios : ContentPage
{
	public TelaCadastrarUsuarios()
	{
		InitializeComponent();
	}

    private async void OnVoltar(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaMenu());
    }
}