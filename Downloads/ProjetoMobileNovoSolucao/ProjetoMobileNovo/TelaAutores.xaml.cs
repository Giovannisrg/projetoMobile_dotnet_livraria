using ProjetoMobileNovo.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using ProjetoMobileNovo.Views;

namespace ProjetoMobileNovo;

public partial class TelaAutores : ContentPage
{
    ObservableCollection<Autores> lista = new ObservableCollection<Autores>();

    public TelaAutores()
    {
        InitializeComponent();
        lstAutores.ItemsSource = lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarAutores();
    }

    private async Task CarregarAutores()
    {
        lista.Clear();
        var tmp = await App.Db.GetAllAutores();
        foreach (var autores in tmp)
        {
            lista.Add(autores);
        }
    }

    private async void srcAutores_TextChanged(object sender, TextChangedEventArgs e)
    {
        await FiltrarAutores(e.NewTextValue);
    }

    private async Task FiltrarAutores(string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            await CarregarAutores();
            return;
        }

        lista.Clear();
        var tmp = await App.Db.SearchAutores(q);
        foreach (var autores in tmp)
        {
            lista.Add(autores);
        }
    }

    private async void OnBotaoAdicionarAutores(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaAdicionarAutores());
    }

    private async void MenuRemoverAutor_Clicked(object sender, EventArgs e)
    {
        try
        {
            MenuItem selecionado = sender as MenuItem;
            Autores p = selecionado.BindingContext as Autores;

            bool confirmacao = await DisplayAlert(
                "Confirmação", "Deseja remover a editora permanentemente?", "Sim", "Não");

            if (confirmacao == true)
            {
                await App.Db.DeleteAutores(p.Id);
                lista.Remove(p);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void MenuEditarAutor_Clicked(Object sender, EventArgs e)
    {
        var menu = (MenuItem)sender;
        var autorSelecionado = (Autores)menu.BindingContext;

        await Navigation.PushAsync(new TelaEditarAutores(autorSelecionado));
    }

}