//Testes de Classes

using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("=== Testes de Classes ===");
Console.WriteLine(">>> Testando a Classe livro, recebendo ID, Título e Status <<<");

Livro livro1 = new Livro(1, "1984");
Livro livro2 = new Livro(2, "Brave New World");
Livro livro3 = new Livro(3, "Fahrenheit 451");


foreach (var livro in new List<Livro> { livro1, livro2, livro3 })
{
Console.WriteLine($"ID: {livro.ID} Livro {livro.Titulo} - {livro.Status}");
}
Console.WriteLine("\n");
Console.WriteLine(">>> Testando a Classe livro: Emprestar e Devolver <<<");

livro1.Emprestar("Alice");
livro2.Emprestar("Bob");
livro3.Emprestar("Charlie");

livro1.Devolver();
livro2.Devolver();
livro3.Devolver();
Console.WriteLine("---------------------------------------------------------------------");

Console.WriteLine("\n>>> Testando a Classe Pessoa, recebendo ID, Nome e Livros <<<");

Pessoa pessoa1 = new Pessoa(1, "Alice");
Pessoa pessoa2 = new Pessoa(2, "Bob");
Pessoa pessoa3 = new Pessoa(3, "Charlie");

foreach (var pessoa in new List<Pessoa> { pessoa1, pessoa2, pessoa3 })
{
Console.WriteLine($"ID: {pessoa.ID} Nome: {pessoa.Nome}");
}

Console.WriteLine("\n>>> Testando a Classe Pessoa: Adicionar e Remover Livros <<<");
pessoa1.PegarLivros(livro1);
pessoa2.PegarLivros(livro2);
pessoa3.PegarLivros(livro3);

pessoa1.DevolverLivros(livro1);
pessoa2.DevolverLivros(livro2);
pessoa3.DevolverLivros(livro3);

Console.WriteLine("---------------------------------------------------------------------");

