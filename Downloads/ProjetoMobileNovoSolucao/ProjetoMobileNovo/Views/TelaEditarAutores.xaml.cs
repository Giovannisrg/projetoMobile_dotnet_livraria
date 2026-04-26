using ProjetoMobileNovo.Models;

namespace ProjetoMobileNovo.Views;

public partial class TelaEditarAutores : ContentPage
{
    private Autores _autor;

    public TelaEditarAutores(Autores autor)
    {
        InitializeComponent();
        _autor = _autor;

        etrAdicionarNomeAutores.Text = _autor.Nome;
        etrAdicionarPseudonimoAutores.Text = _autor.Pseudonimo;
        etrAdicionarObservacoesAutores.Text = _autor.Observacoes;
    }

    private void OnLimparEdicaoAutoresClicked(object sender, EventArgs e)
    {
        etrAdicionarNomeAutores.Text = String.Empty;
        etrAdicionarPseudonimoAutores.Text = String.Empty;
        etrAdicionarObservacoesAutores.Text = String.Empty;
    }
    private async void OnSalvarEdicaoAutoresClicked(object sender, EventArgs e)
    {
        _autor.Nome = etrAdicionarNomeAutores.Text;
        _autor.Pseudonimo = etrAdicionarPseudonimoAutores.Text;
        _autor.Observacoes = etrAdicionarObservacoesAutores.Text;

        await App.Db.UpdateAutores(_autor);
        await DisplayAlert("Sucesso", "Autor atualizado com sucesso!", "OK");
        await Navigation.PopAsync();
    }
}