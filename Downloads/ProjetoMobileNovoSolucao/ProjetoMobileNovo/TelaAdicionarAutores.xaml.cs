using ProjetoMobileNovo.Helpers;
using ProjetoMobileNovo.Models;

namespace ProjetoMobileNovo;

public partial class TelaAdicionarAutores : ContentPage
{
    public TelaAdicionarAutores()
    {
        InitializeComponent();
    }

    private void OnLimparDadosAutores(object sender, EventArgs e)
    {
        etrAdicionarNomeAutores.Text = String.Empty;
        etrAdicionarPseudonimoAutores.Text = String.Empty;
        etrAdicionarObservacoesAutores.Text = String.Empty;
    }
    private async void OnSalvarDadosAutores(object sender, EventArgs e)
    {
        try
        {
            var autor = new Autores
            {
                Nome = etrAdicionarNomeAutores.Text,
                Pseudonimo = etrAdicionarPseudonimoAutores.Text,
                Observacoes = etrAdicionarObservacoesAutores.Text
            };

            await App.Db.InsertAutores(autor);
            await DisplayAlert("Sucesso", "Autor adicionado com sucesso", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
