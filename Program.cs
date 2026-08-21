double valor = 1000.00, deposito, saque;
int opcao = 0;

Console.WriteLine("Sistema Financeiro");

while (opcao != 4)
{
    Console.WriteLine("1 - Consultar Saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("4 - Sair");

    Console.Write("Digite a opção desejada: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine(valor);
            break;

        case 2:
            Console.Write("Digite o valor a ser depositado: ");
            deposito = double.Parse(Console.ReadLine());

            valor = valor + deposito;
            Console.WriteLine($"O saldo atual da conta é: {valor}");
            break;

        case 3:
            Console.Write("Digite o valor a ser sacado: ");
            saque = double.Parse(Console.ReadLine());

            if (saque <= valor)
            {
                valor = valor - saque;
                Console.WriteLine($"O saldo atual da sua conta é: {valor}");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!!!");
            }
            break;

        case 4:
            Console.WriteLine("Até breve!!");
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}