using System;
using MySql.Data.MySqlClient;

public class RegistroDAO
{
    public MeuDiarioSENACContext db = new MeuDiarioSENACContext();

    public void CriarRegistro()
    {
        Console.Write("Digite o Título: ");
        string titulo = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(titulo))
        {
            Console.WriteLine("O título não pode ser vazio.");
            return;
        }

        Console.Write("Digite o Conteúdo: ");
        string conteudo = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(conteudo))
        {
            Console.WriteLine("O conteúdo não pode ser vazio.");
            return;
        }

        Nota novaNota = new Nota(titulo, conteudo);

        using (var conn = db.GetConnection())
        {
            conn.Open();

            string sql = @"
                INSERT INTO Nota (Titulo, Data, Conteudo)
                VALUES (@titulo, @data, @conteudo)";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@titulo", novaNota.Titulo);
                cmd.Parameters.AddWithValue("@data", novaNota.Data);
                cmd.Parameters.AddWithValue("@conteudo", novaNota.Conteudo);

                cmd.ExecuteNonQuery();
            }
        }

        Console.WriteLine("Registro criado com sucesso!");
        Console.WriteLine("Voltando ao menu principal...");
    }

    private void ListarRegistros()
    {
        using (var conn = db.GetConnection())
        {
            conn.Open();

            string sql = "SELECT * FROM Nota";

            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                if (!reader.HasRows)
                {
                    Console.WriteLine("Nenhum registro encontrado.");
                    return;
                }

                while (reader.Read())
                {
                    Nota nota = new Nota(
                        reader["Titulo"].ToString(),
                        reader["Conteudo"].ToString()
                    )
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Data = (DateTime)reader["Data"]
                    };

                    Console.WriteLine($"\nID: {nota.Id}");
                    Console.WriteLine($"Título: {nota.Titulo}");
                    Console.WriteLine($"Data: {nota.Data:dd/MM/yyyy HH:mm}");
                    Console.WriteLine($"Conteúdo: {nota.Conteudo}");
                }
            }
        }

        Console.WriteLine("\nVoltando ao menu principal...");
    }

    private void BuscarRegistroPorId()
    {
        Console.Write("Digite o ID do registro: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        using (var conn = db.GetConnection())
        {
            conn.Open();

            string sql = "SELECT * FROM Nota WHERE id = @id";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Nota nota = new Nota(
                            reader["Titulo"].ToString(),
                            reader["Conteudo"].ToString()
                        )
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Data = (DateTime)reader["Data"]
                        };

                        Console.WriteLine($"\nID: {nota.Id}");
                        Console.WriteLine($"Título: {nota.Titulo}");
                        Console.WriteLine($"Data: {nota.Data:dd/MM/yyyy HH:mm}");
                        Console.WriteLine($"Conteúdo: {nota.Conteudo}");
                    }
                    else
                    {
                        Console.WriteLine("Registro não encontrado.");
                    }
                }
            }
        }

        Console.WriteLine("\nVoltando ao menu principal...");
    }

    private void DeletarRegistroPorId()
    {
        Console.Write("Digite o ID do registro que deseja deletar: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        using (var conn = db.GetConnection())
        {
            conn.Open();

            string sql = "DELETE FROM Nota WHERE id = @id";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);

                int linhasAfetadas = cmd.ExecuteNonQuery();

                if (linhasAfetadas > 0)
                {
                    Console.WriteLine("Registro deletado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Registro não encontrado.");
                }
            }
        }

        Console.WriteLine("\nVoltando ao menu principal...");
    }
}