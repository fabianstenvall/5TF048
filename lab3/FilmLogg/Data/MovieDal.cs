using FilmLogg.Models;
using FilmLogg.ViewModels;
using Npgsql;
using NpgsqlTypes;

namespace FilmLogg.Data;

public class MovieDal
{
    private readonly string _connectionString;

    public MovieDal(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("MovieDb")
            ?? throw new InvalidOperationException("Anslutningssträngen MovieDb saknas.");
    }

    public List<Movie> GetAll()
    {
        var movies = new List<Movie>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "SELECT movie_id, title, release_year, runtime_minutes, studio_id " +
            "FROM movie ORDER BY title";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            movies.Add(MapMovie(reader));
        }

        return movies;
    }

    public int Create(Movie movie)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "INSERT INTO movie (title, release_year, runtime_minutes, studio_id) " +
            "VALUES (@title, @year, @runtime, @studioId) " +
            "RETURNING movie_id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("title", movie.Title);
        cmd.Parameters.AddWithValue("year", movie.ReleaseYear);
        cmd.Parameters.AddWithValue("runtime", movie.RuntimeMinutes);
        cmd.Parameters.Add(new NpgsqlParameter("studioId", NpgsqlDbType.Integer)
        {
            Value = (object?)movie.StudioId ?? DBNull.Value
        });

        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(Movie movie)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "UPDATE movie SET title = @title, release_year = @year, " +
            "runtime_minutes = @runtime, studio_id = @studioId " +
            "WHERE movie_id = @id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("title", movie.Title);
        cmd.Parameters.AddWithValue("year", movie.ReleaseYear);
        cmd.Parameters.AddWithValue("runtime", movie.RuntimeMinutes);
        cmd.Parameters.Add(new NpgsqlParameter("studioId", NpgsqlDbType.Integer)
        {
            Value = (object?)movie.StudioId ?? DBNull.Value
        });
        cmd.Parameters.AddWithValue("id", movie.Id);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql = "DELETE FROM movie WHERE movie_id = @id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    public List<Movie> Search(string? search, int? studioId, string? sortOrder)
    {
        var movies = new List<Movie>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        var sql =
            "SELECT movie_id, title, release_year, runtime_minutes, studio_id " +
            "FROM movie WHERE 1 = 1";

        using var cmd = new NpgsqlCommand();
        cmd.Connection = conn;

        // Sökning: värdet skickas som parameter
        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND title ILIKE @search";
            cmd.Parameters.AddWithValue("search", "%" + search.Trim() + "%");
        }

        // Filtrering: värdet skickas som parameter
        if (studioId.HasValue)
        {
            sql += " AND studio_id = @studioId";
            cmd.Parameters.AddWithValue("studioId", studioId.Value);
        }

        // Sortering: kolumnnamn går inte att skicka som parameter,
        // så vi väljer bland fasta alternativ (whitelist)
        string orderBy = sortOrder switch
        {
            "title_desc" => "title DESC",
            "year" => "release_year ASC, title ASC",
            "year_desc" => "release_year DESC, title ASC",
            "runtime" => "runtime_minutes ASC, title ASC",
            "runtime_desc" => "runtime_minutes DESC, title ASC",
            _ => "title ASC"
        };

        sql += " ORDER BY " + orderBy;

        cmd.CommandText = sql;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            movies.Add(MapMovie(reader));
        }

        return movies;
    }

    public Movie? GetById(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "SELECT movie_id, title, release_year, runtime_minutes, studio_id " +
            "FROM movie WHERE movie_id = @id";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();

        return reader.Read() ? MapMovie(reader) : null;
    }

    public List<CastMemberViewModel> GetCast(int movieId)
    {
        var cast = new List<CastMemberViewModel>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "SELECT a.actor_id, a.first_name, a.last_name, ma.role_name " +
            "FROM movie_actor ma " +
            "JOIN actor a ON a.actor_id = ma.actor_id " +
            "WHERE ma.movie_id = @movieId " +
            "ORDER BY a.last_name";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("movieId", movieId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            cast.Add(new CastMemberViewModel
            {
                ActorId = reader.GetInt32(0),
                ActorName = reader.GetString(1) + " " + reader.GetString(2),
                RoleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            });
        }

        return cast;
    }

    public void AddCast(int movieId, int actorId, string roleName)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "INSERT INTO movie_actor (movie_id, actor_id, role_name) " +
            "VALUES (@movieId, @actorId, @role)";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("movieId", movieId);
        cmd.Parameters.AddWithValue("actorId", actorId);
        cmd.Parameters.AddWithValue("role", roleName);
        cmd.ExecuteNonQuery();
    }

    public bool RemoveCast(int movieId, int actorId)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql = "DELETE FROM movie_actor WHERE movie_id = @movieId AND actor_id = @actorId";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("movieId", movieId);
        cmd.Parameters.AddWithValue("actorId", actorId);

        return cmd.ExecuteNonQuery() > 0;
    }

    public List<MovieOverviewRow> GetOverview()
    {
        var rows = new List<MovieOverviewRow>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "SELECT movie_id, title, release_year, runtime_minutes, studio_name, actor_count " +
            "FROM movie_overview ORDER BY title";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            rows.Add(new MovieOverviewRow
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                ReleaseYear = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                RuntimeMinutes = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                StudioName = reader.GetString(4),
                ActorCount = reader.GetInt64(5)
            });
        }

        return rows;
    }

    public int AddMovieWithLead(Movie movie, int actorId, string role)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "CALL add_movie_with_lead(@title, @year, @runtime, @studioId, @actorId, @role, NULL::integer)";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("title", movie.Title);
        cmd.Parameters.AddWithValue("year", movie.ReleaseYear);
        cmd.Parameters.AddWithValue("runtime", movie.RuntimeMinutes);
        cmd.Parameters.Add(new NpgsqlParameter("studioId", NpgsqlDbType.Integer)
        {
            Value = (object?)movie.StudioId ?? DBNull.Value
        });
        cmd.Parameters.AddWithValue("actorId", actorId);
        cmd.Parameters.AddWithValue("role", role);

        return (int)cmd.ExecuteScalar()!;
    }

    private static Movie MapMovie(NpgsqlDataReader reader)
    {
        return new Movie
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            ReleaseYear = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
            RuntimeMinutes = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
            StudioId = reader.IsDBNull(4) ? null : reader.GetInt32(4)
        };
    }

    public bool Exists(string title, int year, int excludeId = 0)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        const string sql =
            "SELECT EXISTS (SELECT 1 FROM movie " +
            "WHERE lower(title) = lower(@title) AND release_year = @year AND movie_id <> @id)";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("title", title);
        cmd.Parameters.AddWithValue("year", year);
        cmd.Parameters.AddWithValue("id", excludeId);

        return (bool)cmd.ExecuteScalar()!;
    }
}