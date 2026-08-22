ContaPoupanca conta = new ContaPoupanca(1000.00, 0.005);
double deposito, saque;
int opcao = 0;

Console.WriteLine("Sistema Financeiro");

while (opcao != 5)
{
    Console.WriteLine("1 - Consultar Saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("4 - Aplicar Juros");
    Console.WriteLine("5 - Sair");

    Console.Write("Digite a opção desejada: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine(conta.ConsultarSaldo());
            break;

        case 2:
            Console.Write("Digite o valor a ser depositado: ");
            deposito = double.Parse(Console.ReadLine());

            conta.Depositar(deposito);
            Console.WriteLine($"O saldo atual da conta é: {conta.ConsultarSaldo()}");
            break;

        case 3:
            Console.Write("Digite o valor a ser sacado: ");
            saque = double.Parse(Console.ReadLine());

            if (conta.Sacar(saque))
            {
                Console.WriteLine($"O saldo atual da sua conta é: {conta.ConsultarSaldo()}");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!!!");
            }
            break;

        case 4:
            conta.AplicarJuros();
            Console.WriteLine($"Juros aplicados! Novo saldo: {conta.ConsultarSaldo()}");
            break;

        case 5:
            Console.WriteLine("Até breve!!");
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}