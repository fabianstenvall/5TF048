using FilmLogg.Models;
using Npgsql;

namespace FilmLogg.Data;

public class StudioDal
{
    private readonly string _connectionString;

    public StudioDal(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("MovieDb")
            ?? throw new InvalidOperationException("Anslutningssträngen MovieDb saknas.");
    }

    public List<Studio> GetAll()
    {
        var studios = new List<Studio>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql = "SELECT studio_id, name, country_code FROM studio ORDER BY name";
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            studios.Add(MapStudio(reader));
        }

        return studios;
    }

    public Studio? GetById(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql = "SELECT studio_id, name, country_code FROM studio WHERE studio_id = @id";
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();

        return reader.Read() ? MapStudio(reader) : null;
    }

    private static Studio MapStudio(NpgsqlDataReader reader)
    {
        return new Studio
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            CountryCode = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
        };
    }
}