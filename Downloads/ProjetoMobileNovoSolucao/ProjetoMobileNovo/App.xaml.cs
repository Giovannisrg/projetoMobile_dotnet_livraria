using ProjetoMobileNovo.Helpers;

namespace ProjetoMobileNovo;

public partial class App : Application
{
    private static SQLiteDatabaseHelpers? _db;

    public static SQLiteDatabaseHelpers Db
    {
        get
        {
            if (_db == null)
            {
                string path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "banco_sqlite_editoras.db3");

                Console.WriteLine($"Caminho do banco: {path}");

                _db = new SQLiteDatabaseHelpers(path);
            }
            return _db;
        }
    }

    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }
}