class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public decimal Saldo { get; set; }

    public Usuario(string nome, decimal saldo)
    {
        Nome = nome;
        Saldo = saldo;
    }
}