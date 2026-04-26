using ProjetoMobileNovo.Helpers;
using ProjetoMobileNovo.Models;

namespace ProjetoMobileNovo;

public partial class TelaAdicionarEditoras : ContentPage
{
    public TelaAdicionarEditoras()
    {
        InitializeComponent();
    }

    private void OnLimparDadosEditoras(object sender, EventArgs e)
    {
        etrAdicionarNomeEditoras.Text = String.Empty;
        etrAdicionarSiglaEditoras.Text = String.Empty;
        etrAdicionarObservacoesEditoras.Text = String.Empty;
    }
    private async void OnSalvarDadosEditoras(object sender, EventArgs e)
    {
        try
        {
            var editora = new Editoras
            {
                Nome = etrAdicionarNomeEditoras.Text,
                Sigla = etrAdicionarSiglaEditoras.Text,
                Observacoes = etrAdicionarObservacoesEditoras.Text
            };

            await App.Db.InsertEditoras(editora);
            await DisplayAlert("Sucesso", "Editora salva com sucesso", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
