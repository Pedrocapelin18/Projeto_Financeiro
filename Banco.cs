using System.Collections.Generic;

class Banco
{
    private List<ContaBancaria> contas = new List<ContaBancaria>();

    public void AdicionarConta(ContaBancaria conta)
    {
        contas.Add(conta);
    }

    public int QuantidadeDeContas()
    {
        return contas.Count;
    }
}
