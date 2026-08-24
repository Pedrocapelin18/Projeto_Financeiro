using Microsoft.Data.SqlClient;

class UsuarioRepositorio
{
    private const string NomeBanco = "BancoDb";
    private const string ConexaoMaster = "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
    private const string ConexaoBanco = "Server=localhost;Database=BancoDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public void PrepararBanco()
    {
        using (SqlConnection conexao = new SqlConnection(ConexaoMaster))
        {
            conexao.Open();
            using SqlCommand comando = new SqlCommand(
                $"IF DB_ID(N'{NomeBanco}') IS NULL CREATE DATABASE [{NomeBanco}]", conexao);
            comando.ExecuteNonQuery();
        }

        using (SqlConnection conexao = new SqlConnection(ConexaoBanco))
        {
            conexao.Open();
            using SqlCommand comando = new SqlCommand("""
                IF OBJECT_ID('Usuarios', 'U') IS NULL
                BEGIN
                    CREATE TABLE Usuarios
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Nome NVARCHAR(100) NOT NULL,
                        Saldo DECIMAL(18,2) NOT NULL CHECK (Saldo >= 0),
                        CriadoEm DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                    )
                END
                """, conexao);
            comando.ExecuteNonQuery();
        }
    }

    public Usuario Cadastrar(Usuario usuario)
    {
        using SqlConnection conexao = new SqlConnection(ConexaoBanco);
        conexao.Open();
        using SqlCommand comando = new SqlCommand(
            "INSERT INTO Usuarios (Nome, Saldo) OUTPUT INSERTED.Id VALUES (@nome, @saldo)", conexao);
        comando.Parameters.AddWithValue("@nome", usuario.Nome);
        comando.Parameters.AddWithValue("@saldo", usuario.Saldo);
        usuario.Id = (int)comando.ExecuteScalar()!;
        return usuario;
    }

    public void AtualizarSaldo(Usuario usuario)
    {
        using SqlConnection conexao = new SqlConnection(ConexaoBanco);
        conexao.Open();
        using SqlCommand comando = new SqlCommand(
            "UPDATE Usuarios SET Saldo = @saldo WHERE Id = @id", conexao);
        comando.Parameters.AddWithValue("@saldo", usuario.Saldo);
        comando.Parameters.AddWithValue("@id", usuario.Id);
        comando.ExecuteNonQuery();
    }
}