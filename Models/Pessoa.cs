public class Pessoa
{
  public int ID { get; set; }
  public string Nome { get; set; }
  public List<Livro> Livros { get; set; }

    public Pessoa(int id, string? nome)
  {
    ID = id;
      Nome = nome ?? string.Empty;
    Livros = new List<Livro>();
  }

  // Pegar livros emprestados
  public void PegarLivros(Livro livro)
  {
    Livros.Add(livro);
    Console.WriteLine($" Livro {livro.Titulo} adicionado aos livros de {Nome}.");
  }

  // Devolver livros emprestados
  public void DevolverLivros(Livro livro)
  {
    Livros.Remove(livro);
    Console.WriteLine($" Livro {livro.Titulo} removido dos livros de {Nome}.");
  } 
  }
