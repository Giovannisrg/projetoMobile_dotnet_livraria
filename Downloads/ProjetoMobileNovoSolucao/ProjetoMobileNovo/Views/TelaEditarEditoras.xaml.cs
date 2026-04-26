using ProjetoMobileNovo.Models;

namespace ProjetoMobileNovo.Views;

public partial class TelaEditarEditoras : ContentPage
{
    private Editoras _editora;

    public TelaEditarEditoras(Editoras editora)
    {
        InitializeComponent();
        _editora = editora;

        etrAdicionarNomeEditoras.Text = _editora.Nome;
        etrAdicionarSiglaEditoras.Text = _editora.Sigla;
        etrAdicionarObservacoesEditoras.Text = _editora.Observacoes;
    }

    private void OnLimparEdicaoEditorasClicked(object sender, EventArgs e)
    {
        etrAdicionarNomeEditoras.Text = String.Empty;
        etrAdicionarSiglaEditoras.Text = String.Empty;
        etrAdicionarObservacoesEditoras.Text = String.Empty;
    }
    private async void OnSalvarEdicaoEditorasClicked(object sender, EventArgs e)
    {
        _editora.Nome = etrAdicionarNomeEditoras.Text;
        _editora.Sigla = etrAdicionarSiglaEditoras.Text;
        _editora.Observacoes = etrAdicionarObservacoesEditoras.Text;

        await App.Db.UpdateEditoras(_editora);
        await DisplayAlert("Sucesso", "Editora atualizada com sucesso!", "OK");
        await Navigation.PopAsync();
    }
}