using System.Data;
using Npgsql;
public class AppDbContext
{
    private readonly string connectionString = "Host=localhost;Port=5432;Database=exam.5;Username=postgres;Password=1234";
    public IDbConnection Connection() => new NpgsqlConnection(connectionString);

}