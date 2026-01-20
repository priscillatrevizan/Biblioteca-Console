using System;
using System.Collections.Generic;
using System.Linq;

public class Biblioteca
{
    public List<Livro> Livros { get; }
    public List<Pessoa> Pessoas { get; }

    public Biblioteca()
    {
        Livros = new List<Livro>();
        Pessoas = new List<Pessoa>();
    }

    public void CadastrarLivro(Livro livro)
    {
        if (Livros.Any(l => l.ID == livro.ID))
            throw new InvalidOperationException("Já existe um livro com este ID na biblioteca.");
        Livros.Add(livro);
    }

    public void CadastrarUsuario(Pessoa pessoa)
    {
        if (Pessoas.Any(p => p.ID == pessoa.ID))
            throw new InvalidOperationException("Já existe um usuário com este ID na biblioteca.");
        Pessoas.Add(pessoa);
    }

    public void ListarLivros()
    {
        foreach (var l in Livros)
        {
            Console.WriteLine($"ID: {l.ID} - Título: {l.Titulo} - Status: {l.Status}");
        }
    }

    public bool EmprestarLivro(Livro livro, Pessoa pessoa)
    {
        if (!Livros.Contains(livro))
            throw new InvalidOperationException("Livro não pertence a esta biblioteca.");

        if (livro.Emprestar(pessoa.Nome))
        {
            pessoa.PegarLivros(livro);
            return true;
        }
        return false;
    }

    public bool DevolverLivro(Livro livro, Pessoa pessoa)
    {
        if (!Livros.Contains(livro))
            throw new InvalidOperationException("Livro não pertence a esta biblioteca.");

        if (livro.Devolver())
        {
            pessoa.DevolverLivros(livro);
            return true;
        }
        return false;
    }
}
