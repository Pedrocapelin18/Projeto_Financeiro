class ContaPoupanca : ContaBancaria
{
    public double TaxaJuros { get; set; }

    public ContaPoupanca(double saldoInicial, double taxaJuros)
        : base(saldoInicial)
    {
        TaxaJuros = taxaJuros;
    }

    public void AplicarJuros()
    {
        double juros = ConsultarSaldo() * TaxaJuros;
        Depositar(juros);
    }
}