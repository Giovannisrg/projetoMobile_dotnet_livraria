using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjetoMobileNovo.Models;
using SQLite;

namespace ProjetoMobileNovo.Helpers
{
    public class SQLiteDatabaseHelpers
    {
        readonly SQLiteAsyncConnection _conn;
        public SQLiteDatabaseHelpers(string path)
        {
            _conn = new SQLiteAsyncConnection(path);
            _conn.CreateTableAsync<Editoras>().Wait();
            _conn.CreateTableAsync<Autores>().Wait();
            _conn.CreateTableAsync<Livros>().Wait();
        }

        // Editoras
        
        public Task<int> InsertEditoras(Editoras p)
        {
            return _conn.InsertAsync(p);
        }
        public Task<int> UpdateEditoras(Editoras p)
        {
            string sql = "UPDATE Editoras SET Nome = ?, Sigla = ?, Observacoes = ? WHERE Id = ?";
            return _conn.ExecuteAsync(sql, p.Nome, p.Sigla, p.Observacoes, p.Id);
        }

        public Task<int> DeleteEditoras(int id)
        {
            return _conn.Table<Editoras>().DeleteAsync(i => i.Id == id);
        }
        public Task<List<Editoras>> GetAllEditoras()
        {
            return _conn.Table<Editoras>().ToListAsync();
        }
        public Task<List<Editoras>> SearchEditoras(string q)
        {
            string sql = "SELECT * FROM Editoras WHERE Nome LIKE ? ";
            string param = $"%{q}%";
            return _conn.QueryAsync<Editoras>(sql, param);
        }

        // Autores

        public Task<int> InsertAutores(Autores p)
        {
            return _conn.InsertAsync(p);
        }
        public Task<int> UpdateAutores(Autores p)
        {
            string sql = "UPDATE Autores SET Nome = ?, Pseudonimo = ?, Observacoes = ? WHERE Id = ?";
            return _conn.ExecuteAsync(sql, p.Nome, p.Pseudonimo, p.Observacoes, p.Id);
        }

        public Task<int> DeleteAutores(int id)
        {
            return _conn.Table<Autores>().DeleteAsync(i => i.Id == id);
        }
        public Task<List<Autores>> GetAllAutores()
        {
            return _conn.Table<Autores>().ToListAsync();
        }
        public Task<List<Autores>> SearchAutores(string q)
        {
            string sql = "SELECT * FROM Autores WHERE Nome LIKE ?";
            string param = $"%{q}%";
            return _conn.QueryAsync<Autores>(sql, param);
        }

        // Livros

        public Task<int> InsertLivros(Livros p)
        {
            return _conn.InsertAsync(p);
        }
        public Task<int> UpdateLivros(Livros p)
        {
            string sql = "UPDATE Livros SET Nome = ?, AnoPublicacao = ?, Isbn = ?, Observacoes = ? WHERE Id = ?";
            return _conn.ExecuteAsync(sql, p.Nome, p.AnoPublicacao, p.Isbn, p.Observacoes, p.Id);
        }

        public Task<int> DeleteLivros(int id)
        {
            return _conn.Table<Livros>().DeleteAsync(i => i.Id == id);
        }
        public Task<List<Livros>> GetAllLivros()
        {
            return _conn.Table<Livros>().ToListAsync();
        }
        public Task<List<Livros>> SearchLivros(string q)
        {
            string sql = "SELECT * FROM Livros WHERE Nome LIKE ?";
            string param = $"%{q}%";
            return _conn.QueryAsync<Livros>(sql, param);
        }
    }
}