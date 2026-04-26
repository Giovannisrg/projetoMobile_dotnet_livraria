using ProjetoMobileNovo.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using ProjetoMobileNovo.Views;

namespace ProjetoMobileNovo;

public partial class TelaLivros : ContentPage
{
    ObservableCollection<Livros> lista = new ObservableCollection<Livros>();

    public TelaLivros()
    {
        InitializeComponent();
        lstLivros.ItemsSource = lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarLivros();
    }

    private async Task CarregarLivros()
    {
        lista.Clear();
        var tmp = await App.Db.GetAllLivros();
        foreach (var livros in tmp)
        {
            lista.Add(livros);
        }
    }

    private async void srcLivros_TextChanged(object sender, TextChangedEventArgs e)
    {
        await FiltrarLivros(e.NewTextValue);
    }

    private async Task FiltrarLivros(string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            await CarregarLivros();
            return;
        }

        lista.Clear();
        var tmp = await App.Db.SearchLivros(q);
        foreach (var livros in tmp)
        {
            lista.Add(livros);
        }
    }

    private async void OnBotaoAdicionarLivros(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaAdicionarLivros());
    }

    private async void MenuRemoverLivro_Clicked(object sender, EventArgs e)
    {
        try
        {
            MenuItem selecionado = sender as MenuItem;
            Livros p = selecionado.BindingContext as Livros;

            bool confirmacao = await DisplayAlert(
                "Confirmação", "Deseja remover o livro permanentemente?", "Sim", "Não");

            if (confirmacao == true)
            {
                await App.Db.DeleteLivros(p.Id);
                lista.Remove(p);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void MenuEditarLivro_Clicked(Object sender, EventArgs e)
    {
        var menu = (MenuItem)sender;
        var livroSelecionado = (Livros)menu.BindingContext;

        await Navigation.PushAsync(new TelaEditarLivros(livroSelecionado));
    }

}