using FilmLogg.Models;
using Npgsql;

namespace FilmLogg.Data;

public class ActorDal
{
    private readonly string _connectionString;

    public ActorDal(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("MovieDb")
            ?? throw new InvalidOperationException("Anslutningssträngen MovieDb saknas.");
    }

    public List<Actor> GetNotInMovie(int movieId)
    {
        var actors = new List<Actor>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "SELECT actor_id, first_name, last_name, birth_year FROM actor " +
            "WHERE actor_id NOT IN (SELECT actor_id FROM movie_actor WHERE movie_id = @movieId) " +
            "ORDER BY last_name, first_name";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("movieId", movieId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            actors.Add(new Actor
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                BirthYear = reader.IsDBNull(3) ? null : reader.GetInt32(3)
            });
        }

        return actors;
    }

    public List<Actor> GetAll()
    {
        var actors = new List<Actor>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql = "SELECT actor_id, first_name, last_name, birth_year FROM actor ORDER BY last_name, first_name";
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            actors.Add(new Actor
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                BirthYear = reader.IsDBNull(3) ? null : reader.GetInt32(3)
            });
        }

        return actors;
    }
}