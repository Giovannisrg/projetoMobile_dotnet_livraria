using ProjetoMobileNovo.Models;

namespace ProjetoMobileNovo.Views;

public partial class TelaEditarLivros : ContentPage
{
    private Livros _livro;
    private List<Editoras> _editoras = new();
    private List<Autores> _autores = new();

    public TelaEditarLivros(Livros livro)
    {
        InitializeComponent();
        _livro = livro;

        CarregarDadosIniciais();
    }

    private async void CarregarDadosIniciais()
    {
        _editoras = await App.Db.GetAllEditoras();
        _autores = await App.Db.GetAllAutores();

        picEditarEditora.ItemsSource = _editoras;
        picEditarAutor.ItemsSource = _autores;

        etrAdicionarNomeLivros.Text = _livro.Nome;
        etrAdicionarAnoLivros.Text = _livro.AnoPublicacao.ToString();
        etrAdicionarIsBnLivros.Text = _livro.Isbn;
        etrAdicionarObservacoesLivros.Text = _livro.Observacoes;

        picEditarEditora.SelectedItem = _editoras.FirstOrDefault(e => e.Nome == _livro.IdEditora);
        picEditarAutor.SelectedItem = _autores.FirstOrDefault(a => a.Nome == _livro.IdAutor);
    }

    private void OnLimparEdicaoLivrosClicked(object sender, EventArgs e)
    {
        etrAdicionarNomeLivros.Text = string.Empty;
        etrAdicionarAnoLivros.Text = string.Empty;
        etrAdicionarIsBnLivros.Text = string.Empty;
        etrAdicionarObservacoesLivros.Text = string.Empty;
        picEditarEditora.SelectedIndex = -1;
        picEditarAutor.SelectedIndex = -1;
    }

    private async void OnSalvarEdicaoLivrosClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(etrAdicionarAnoLivros.Text, out int ano))
        {
            await DisplayAlert("Erro", "Ano de publicação inválido.", "OK");
            return;
        }

        if (picEditarEditora.SelectedItem is not Editoras editoraSelecionada ||
            picEditarAutor.SelectedItem is not Autores autorSelecionado)
        {
            await DisplayAlert("Erro", "Selecione uma editora e um autor.", "OK");
            return;
        }

        _livro.Nome = etrAdicionarNomeLivros.Text;
        _livro.AnoPublicacao = ano;
        _livro.Isbn = etrAdicionarIsBnLivros.Text;
        _livro.Observacoes = etrAdicionarObservacoesLivros.Text;
        _livro.IdEditora = editoraSelecionada.Nome;
        _livro.IdAutor = autorSelecionado.Nome;

        await App.Db.UpdateLivros(_livro);
        await DisplayAlert("Sucesso", "Livro atualizado com sucesso!", "OK");
        await Navigation.PopAsync();
    }
}