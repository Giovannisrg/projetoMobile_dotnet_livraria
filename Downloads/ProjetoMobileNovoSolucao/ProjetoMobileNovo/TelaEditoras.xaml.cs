using ProjetoMobileNovo.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using ProjetoMobileNovo.Views;

namespace ProjetoMobileNovo;

public partial class TelaEditoras : ContentPage
{
    ObservableCollection<Editoras> lista = new ObservableCollection<Editoras>();

    public TelaEditoras()
    {
        InitializeComponent();
        lstEditoras.ItemsSource = lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarEditoras();
    }

    private async Task CarregarEditoras()
    {
        lista.Clear();
        var tmp = await App.Db.GetAllEditoras();
        foreach (var editoras in tmp)
        {
            lista.Add(editoras);
        }
    }

    private async void srcEditoras_TextChanged(object sender, TextChangedEventArgs e)
    {
        await FiltrarEditoras(e.NewTextValue);
    }

    private async Task FiltrarEditoras(string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            await CarregarEditoras();
            return;
        }

        lista.Clear();
        var tmp = await App.Db.SearchEditoras(q);
        foreach (var editoras in tmp)
        {
            lista.Add(editoras);
        }
    }

    private async void OnBotaoAdicionar(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TelaAdicionarEditoras());
    }

    private async void MenuRemoverEditora_Clicked(object sender, EventArgs e)
    {
        try
        {
            MenuItem selecionado = sender as MenuItem;
            Editoras p = selecionado.BindingContext as Editoras;

            bool confirmacao = await DisplayAlert(
                "Confirmação", "Deseja remover a editora permanentemente?", "Sim", "Não");

            if (confirmacao == true)
            {
                await App.Db.DeleteEditoras(p.Id);
                lista.Remove(p);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void MenuEditarEditora_Clicked(Object sender, EventArgs e)
    {
        var menu = (MenuItem)sender;
        var editoraSelecionada = (Editoras)menu.BindingContext;

        await Navigation.PushAsync(new TelaEditarEditoras(editoraSelecionada));
    }

}