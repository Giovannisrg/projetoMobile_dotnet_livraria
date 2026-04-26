using ProjetoMobileNovo.Helpers;
using ProjetoMobileNovo.Models;

namespace ProjetoMobileNovo;

public partial class TelaAdicionarLivros : ContentPage
{
    private List<Editoras> _listaEditoras = new();
    private List<Autores> _listaAutores = new();

    public TelaAdicionarLivros()
    {
        InitializeComponent();
        CarregarDadosPickers();
    }

    private async void CarregarDadosPickers()
    {
        _listaEditoras = await App.Db.GetAllEditoras();
        _listaAutores = await App.Db.GetAllAutores();

        picAdicionarEditora.ItemsSource = _listaEditoras;
        picAdicionarAutor.ItemsSource = _listaAutores;
    }

    private void OnLimparDadosLivros(object sender, EventArgs e)
    {
        etrAdicionarNomeLivros.Text = string.Empty;
        etrAdicionarAnoLivros.Text = string.Empty;
        etrAdicionarIsBnLivros.Text = string.Empty;
        etrAdicionarObservacoesLivros.Text = string.Empty;
        picAdicionarAutor.SelectedIndex = -1;
        picAdicionarEditora.SelectedIndex = -1;
    }
    private async void OnSalvarDadosLivros(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(etrAdicionarAnoLivros.Text, out int ano))
            {
                await DisplayAlert("Erro", "Ano de publicação inválido.", "OK");
                return;
            }

            if (picAdicionarEditora.SelectedItem is not Editoras editoraSelecionada || picAdicionarAutor.SelectedItem is not Autores autorSelecionado)
            {
                await DisplayAlert("Erro", "Selecione uma editora e um autor.", "OK");
                return;
            }

            var livro = new Livros
            {
                Nome = etrAdicionarNomeLivros.Text,
                AnoPublicacao = ano,
                Isbn = etrAdicionarIsBnLivros.Text,
                Observacoes = etrAdicionarObservacoesLivros.Text,
                IdEditora = editoraSelecionada.Nome,
                IdAutor = autorSelecionado.Nome
            };

            await App.Db.InsertLivros(livro);
            await DisplayAlert("Sucesso", "Livro salvo com sucesso!", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }
}
