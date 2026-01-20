using System;
using System.Collections.Generic;
using System.Linq;

//Testes de Classes

// Console.WriteLine("=== Testes de Classes ===");
// Console.WriteLine(">>> Testando a Classe livro, recebendo ID, Título e Status <<<");

// Livro livro1 = new Livro(1, "1984");
// Livro livro2 = new Livro(2, "Brave New World");
// Livro livro3 = new Livro(3, "Fahrenheit 451");


// foreach (var livro in new List<Livro> { livro1, livro2, livro3 })
// {
// Console.WriteLine($"ID: {livro.ID} Livro {livro.Titulo} - {livro.Status}");
// }
// Console.WriteLine("\n");
// Console.WriteLine(">>> Testando a Classe livro: Emprestar e Devolver <<<");

// livro1.Emprestar("Alice");
// livro2.Emprestar("Bob");
// livro3.Emprestar("Charlie");

// livro1.Devolver();
// livro2.Devolver();
// livro3.Devolver();
// Console.WriteLine("---------------------------------------------------------------------");

// Console.WriteLine("\n>>> Testando a Classe Pessoa, recebendo ID, Nome e Livros <<<");

// Pessoa pessoa1 = new Pessoa(1, "Alice");
// Pessoa pessoa2 = new Pessoa(2, "Bob");
// Pessoa pessoa3 = new Pessoa(3, "Charlie");

// foreach (var pessoa in new List<Pessoa> { pessoa1, pessoa2, pessoa3 })
// {
// Console.WriteLine($"ID: {pessoa.ID} Nome: {pessoa.Nome}");
// }

// Console.WriteLine("\n>>> Testando a Classe Pessoa: Adicionar e Remover Livros <<<");
// pessoa1.PegarLivros(livro1);
// pessoa2.PegarLivros(livro2);
// pessoa3.PegarLivros(livro3);

// pessoa1.DevolverLivros(livro1);
// pessoa2.DevolverLivros(livro2);
// pessoa3.DevolverLivros(livro3);

// Console.WriteLine("---------------------------------------------------------------------");

// Console.WriteLine("\n>>> Testando a Classe Biblioteca, recebendo Livros e Pessoas <<<");
// Biblioteca biblioteca = new Biblioteca();

// var livrosNovos = new List<Livro> {
//     new(1, "As Crônicas de Nárnia"),
//     new(2, "O Senhor dos Anéis"),
//     new(3, "Harry Potter")
// };
// var usuarios = new List<Pessoa> { pessoa1, pessoa2, pessoa3 };

// livrosNovos.ForEach(biblioteca.CadastrarLivro);
// usuarios.ForEach(biblioteca.CadastrarUsuario);

// Console.WriteLine("\n>>> Listando Livros na Biblioteca <<<");
// biblioteca.ListarLivros();

// Console.WriteLine("\n>>> Emprestando Livros para Pessoas <<<");
// for (int i = 0; i < usuarios.Count; i++)
// {
//     Console.WriteLine("\nEmprestimo ---");
//     biblioteca.EmprestarLivro(livrosNovos[i], usuarios[i]);
//     Console.WriteLine(">>> Atualizando a lista de Livros na Biblioteca <<<");
//     biblioteca.ListarLivros();
//     ExibirStatusUsuario(usuarios[i]);
// }

// Console.WriteLine("\n>>> Devolvendo Livros para Pessoas <<<");
// for (int i = 0; i < usuarios.Count; i++)
// {
//     biblioteca.DevolverLivro(livrosNovos[i], usuarios[i]);
// }

// Console.WriteLine("\n>>> Atualizando a lista de Livros na Biblioteca após Devoluções <<<");
// biblioteca.ListarLivros();
// usuarios.Take(2).ToList().ForEach(ExibirStatusUsuario);

// // --- Função Auxiliar para Simplificação ---
// void ExibirStatusUsuario(Pessoa p)
// {
//     Console.WriteLine($"\n>>> O usuário ({p.Nome}) agora tem os seguintes livros emprestados: <<<");
//     if (!p.Livros.Any()) Console.WriteLine("Nenhum livro.");
//     else p.Livros.ForEach(l => Console.WriteLine($"- {l.Titulo}"));
// }

// //Testes de métodos

// Console.WriteLine("\n>>>Usando o Método Cadastrar Livro na Biblioteca<<<");
// var livroExtra = new Livro(4, "O Hobbit - **LIVRO NOVO**");
// biblioteca.CadastrarLivro(livroExtra);
// biblioteca.ListarLivros();

// Cria a Primeira Opção do Menu
Biblioteca biblioteca = new Biblioteca();

// Adiciona alguns livros e usuários iniciais
biblioteca.CadastrarLivro(new Livro(1, "Dom Quixote"));
biblioteca.CadastrarLivro(new Livro(2, "A Montanha Mágica"));
biblioteca.CadastrarLivro(new Livro(3, "O Grande Gatsby"));
biblioteca.CadastrarLivro(new Livro(4, "As Viagens de Gulliver"));
biblioteca.CadastrarLivro(new Livro(5, "Moby Dick"));

// Loop principal do programa
while (true)
{
  Console.WriteLine("\n=== Menu da Biblioteca ===");
  Console.WriteLine("1. Listar Livros");
  Console.WriteLine("2. Emprestar Livro");
  Console.WriteLine("3. Sair");
  Console.Write("Escolha uma opção: ");
  var opcao = Console.ReadLine();
  switch (opcao)
  {
    case "1":
      biblioteca.ListarLivros();
      break;
    case "2":
      // Registrar locatário
      Console.Write("Por favor Digite o nome de quem deseja emprestar o livro: ");
      var locatario = Console.ReadLine() ?? string.Empty;

      Pessoa novoUser = new Pessoa(1, locatario);

      biblioteca.CadastrarUsuario(novoUser);
      Console.WriteLine($"Usuário: {locatario} cadastrado com sucesso!");

      // Escolher livro para emprestar
      Console.Write("Por favor, escolha o ID do livro que deseja emprestar: ");
      biblioteca.ListarLivros();
      if (!int.TryParse(Console.ReadLine(), out int idLivroEscolhido))
      {
        Console.WriteLine("ID inválido.");
        break;
      }

      Livro? livroEscolhido = biblioteca.Livros.Find(item => item.ID == idLivroEscolhido);

      if (livroEscolhido == null)
      {
        Console.WriteLine("Livro não encontrado.");
        break;
      }

      if (biblioteca.EmprestarLivro(livroEscolhido, novoUser))
      {
        Console.WriteLine("\nEmpréstimo concluído! Veja o novo estoque:\n");
        biblioteca.ListarLivros();
      }
      else
      {
        Console.WriteLine("Falha ao emprestar o livro.");
      }

      break;
    default:
      Console.WriteLine("Opção inválida.");
      break;

    case "3":
      Console.WriteLine("Saindo do programa. Até mais!");
      return;
  }
}