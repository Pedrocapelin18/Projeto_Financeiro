using Microsoft.Data.SqlClient;

UsuarioRepositorio repositorio = new UsuarioRepositorio();

try
{
    repositorio.PrepararBanco();

    Console.WriteLine("=== Cadastro bancario ===");
    Console.Write("Digite o nome do usuario: ");
    string nome = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nome))
    {
        Console.WriteLine("O nome e obrigatorio.");
        return;
    }

    decimal saldoInicial = LerValor("Digite o saldo inicial: ");
    Usuario usuario = repositorio.Cadastrar(new Usuario(nome, saldoInicial));

    Console.WriteLine($"Usuario cadastrado. Numero da conta: {usuario.Id}");
    ExibirOperacoes(usuario, repositorio);
}
catch (SqlException)
{
    Console.WriteLine("Nao foi possivel conectar ao SQL Server.");
    Console.WriteLine("Verifique se o servico esta ativo e ajuste a string de conexao em UsuarioRepositorio.cs.");
}

static void ExibirOperacoes(Usuario usuario, UsuarioRepositorio repositorio)
{
    int opcao;

    do
    {
        Console.WriteLine("\n=== Operacoes da conta ===");
        Console.WriteLine("1 - Consultar saldo");
        Console.WriteLine("2 - Depositar");
        Console.WriteLine("3 - Sacar");
        Console.WriteLine("4 - Sair");
        Console.Write("Escolha uma opcao: ");

        if (!int.TryParse(Console.ReadLine(), out opcao))
        {
            opcao = 0;
        }

        switch (opcao)
        {
            case 1:
                Console.WriteLine($"Saldo de {usuario.Nome}: {usuario.Saldo:C}");
                break;
            case 2:
                usuario.Saldo += LerValor("Valor do deposito: ");
                repositorio.AtualizarSaldo(usuario);
                Console.WriteLine($"Deposito realizado. Saldo: {usuario.Saldo:C}");
                break;
            case 3:
                decimal valorSaque = LerValor("Valor do saque: ");
                if (valorSaque <= usuario.Saldo)
                {
                    usuario.Saldo -= valorSaque;
                    repositorio.AtualizarSaldo(usuario);
                    Console.WriteLine($"Saque realizado. Saldo: {usuario.Saldo:C}");
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente.");
                }
                break;
            case 4:
                Console.WriteLine("Ate breve!");
                break;
            default:
                Console.WriteLine("Opcao invalida.");
                break;
        }
    } while (opcao != 4);
}

static decimal LerValor(string mensagem)
{
    decimal valor;

    do
    {
        Console.Write(mensagem);
    } while (!decimal.TryParse(Console.ReadLine(), out valor) || valor < 0);

    return valor;
}
