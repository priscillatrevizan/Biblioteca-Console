## Projeto em Aula

### 1º Passo - Criar um projeto 
#### Visual Studio Code

- Criar uma pasta que irá conter o projeto

- Usar o comando dotnet new console para criar um novo projeto

#### Visual Studio Community

- Clicar em "Novo projeto"

-----

### 2º Passo - Criar a classe Livro Quais os atributos de um livro?

- ID int 
- Titulo string 
- Status string // 'Disponível' ou 'Emprestado' 
- Locatario string

#### O que o bibliotecário pode fazer com o livro?

>> `Construtor()` 
>> `Emprestar(string nomeLocatario)` 
>> `Devolver()`

-----

### 3º Passo - Criar a Classe Pessoa

- ID int 
- Nome string 
- Livros list

#### O que a pessoa pode fazer com o livro?

>> `Construtor()`
>> `PegarEmprestado(Livro livro) `
>> `Devolver(Livro livro)`

-----

### 4º Passo - Criar a Classe Biblioteca

- Livros list
- Pessoas list

#### O que a biblioteca pode fazer com o livro?

>> `Construtor()` 
>> `CadastrarLivro(Livro livro)`  - Adicionar um livro na minha lista de livros
>> `CadastrarUsuario(Pessoa pessoa)` - Adicionar um usuário na minha lista de livros
>> `ListarLivros()` - percorrer os itens da lista e exibir o id, nome e status de cada livro
>> `EmprestarLivro(Livro livro, pessoa pessoa)` - mudar o status do livro para emprestado //adici onaro livro na lista do usuário > pessoa.>> `PegarLivro(livro)`
>> `DevolverLivro)`

-----

###  5º Passo - Adicione livros na lista da biblioteca

- Usar o método CadastrarLivro.

### 6º Passo - Crie a primeira opção do menu (listar todos os livros)

### 7º Passo - Crie a segunda opção do menu (emprestar livro)

#### Passo a passo do empréstimo:

>> `Por favor, registre o locatário.`

>> `Digite o nome do locatário.`

>> `CadastrarUsuario na biblioteca.`

>> `Por favor, escolha o livro desejado.`

>> `Listar todos os livros para o usuário escolher pelo ID.`

>> `Pegar o livro escolhido pelo ID.`

>> `EmprestarLivro(livroEscolhido, pessoaCadastrada).`


### 8º Passo - Crie a terceira opção do menu (sair)

### 9º Passo - Crie o repositório do github