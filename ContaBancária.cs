class ContaBancaria
{
    private double saldo;

    public ContaBancaria(double saldoInicial)
    {
        saldo = saldoInicial;
    }

    public double ConsultarSaldo()
    {
        return saldo;
    }

    public void Depositar(double valor)
    {
        saldo = saldo + valor;
    }

    public bool Sacar(double valor)
    {
        if (valor <= saldo)
        {
            saldo = saldo - valor;
            return true;
        }
        else
        {
            return false;
        }
    }
}
