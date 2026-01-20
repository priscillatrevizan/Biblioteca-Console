using System;

public class Livro
{
  public const string StatusDisponivel = "Disponível";
  public const string StatusEmprestado = "Emprestado";
  // Propriedades
  public int ID { get; set; }
  public string Titulo { get; set; }
  public string Status { get; private set; } // "Disponível" ou "Emprestado"
  public string Locatario { get; private set; } // Permite null se o livro estiver disponível


  // Construtor
  public Livro(int id, string titulo)
  {
    ID = id;
    Titulo = titulo;
    Status = StatusDisponivel;
    Locatario = string.Empty; // Empty é melhor que null para strings
  }

  // Método para emprestar o livro
  public bool Emprestar(string nomeLocatario)
  {
    if (Status == StatusDisponivel)
    {
      Status = StatusEmprestado;
      Locatario = nomeLocatario;
      Console.WriteLine($" Livro {Titulo} emprestado com sucesso para {nomeLocatario}.");
      return true;
    }
    else
    {
      Console.WriteLine(" Desculpe, o livro não está disponível para empréstimo.");
      return false;
    }
  }

  // Método para devolver o livro
  public bool Devolver()
  {
    if (Status == StatusEmprestado)
    {
      Status = StatusDisponivel;
      Console.WriteLine($" Livro {Titulo} devolvido com sucesso por {Locatario}.");
      Locatario = string.Empty; // limpa o locatário
      return true;
    }
    else
    {
      Console.WriteLine(" O livro não consta como pendente de devolução.");
      return false;
    }
  }
}