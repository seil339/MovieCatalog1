using Npgsql;
using MovieCatalog.Models;
using System.Data;

namespace MovieCatalog.Data
{
    public static class DatabaseHelper
    {
        // ИЗМЕНИТЕ ПАРОЛЬ ПОД СВОЮ БД!
        private static string ConnectionString = "Host=localhost;Port=5432;Database=MovieCatalog;Username=postgres;Password=1111";

        private static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        // ============ РОЛИ ============
        public static List<Role> GetRoles()
        {
            var roles = new List<Role>();
            using var conn = GetConnection();
            conn.Open();
            string sql = "SELECT * FROM roles ORDER BY Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                roles.Add(new Role
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString(reader.GetOrdinal("Description"))
                });
            }
            return roles;
        }

        // ============ ПОЛЬЗОВАТЕЛИ ============
        public static List<User> GetUsers()
        {
            var users = new List<User>();
            using var conn = GetConnection();
            conn.Open();
            string sql = @"SELECT u.*, r.Id as RoleId, r.Name as RoleName, r.Description as RoleDescription 
                          FROM users u 
                          LEFT JOIN roles r ON u.RoleId = r.Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Login = reader.GetString(reader.GetOrdinal("Login")),
                    Password = reader.GetString(reader.GetOrdinal("Password")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Position = reader.GetString(reader.GetOrdinal("Position")),
                    RoleId = reader.GetInt32(reader.GetOrdinal("RoleId")),
                    Role = new Role
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("RoleId")),
                        Name = reader.GetString(reader.GetOrdinal("RoleName")),
                        Description = reader.IsDBNull(reader.GetOrdinal("RoleDescription")) ? "" : reader.GetString(reader.GetOrdinal("RoleDescription"))
                    }
                });
            }
            return users;
        }

        public static User? GetUserByLogin(string login, string password)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"SELECT u.*, r.Id as RoleId, r.Name as RoleName, r.Description as RoleDescription 
                          FROM users u 
                          LEFT JOIN roles r ON u.RoleId = r.Id 
                          WHERE u.Login = @login AND u.Password = @password";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Login = reader.GetString(reader.GetOrdinal("Login")),
                    Password = reader.GetString(reader.GetOrdinal("Password")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Position = reader.GetString(reader.GetOrdinal("Position")),
                    RoleId = reader.GetInt32(reader.GetOrdinal("RoleId")),
                    Role = new Role
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("RoleId")),
                        Name = reader.GetString(reader.GetOrdinal("RoleName")),
                        Description = reader.IsDBNull(reader.GetOrdinal("RoleDescription")) ? "" : reader.GetString(reader.GetOrdinal("RoleDescription"))
                    }
                };
            }
            return null;
        }

        public static void UpdateUserRole(int userId, int roleId)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "UPDATE users SET RoleId = @roleId WHERE Id = @userId";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@roleId", roleId);
            cmd.ExecuteNonQuery();
        }

        // ============ ФИЛЬМЫ ============
        public static List<Movie> GetMovies()
        {
            var movies = new List<Movie>();
            using var conn = GetConnection();
            conn.Open();
            string sql = @"SELECT m.*, d.FullName as DirectorName 
                          FROM movies m
                          LEFT JOIN directors d ON m.director_id = d.Id
                          ORDER BY m.year DESC, m.Title";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                movies.Add(MapToMovie(reader));
            }
            return movies;
        }

        public static Movie? GetMovieById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"SELECT m.*, d.FullName as DirectorName 
                          FROM movies m
                          LEFT JOIN directors d ON m.director_id = d.Id
                          WHERE m.Id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return MapToMovie(reader);
            return null;
        }

        public static void AddMovie(Movie movie)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"INSERT INTO movies (Title, original_title, year, country, genre, director_id, 
                          duration, description, poster_path, release_date, rating_avg, rating_count, created_at)
                          VALUES (@Title, @OriginalTitle, @Year, @Country, @Genre, @DirectorId,
                          @Duration, @Description, @PosterPath, @ReleaseDate, @RatingAvg, @RatingCount, @CreatedAt)
                          RETURNING Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            AddMovieParameters(cmd, movie);
            movie.Id = (int)cmd.ExecuteScalar();
        }

        public static void UpdateMovie(Movie movie)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"UPDATE movies SET Title = @Title, original_title = @OriginalTitle, year = @Year,
                          country = @Country, genre = @Genre, director_id = @DirectorId,
                          duration = @Duration, description = @Description, poster_path = @PosterPath,
                          release_date = @ReleaseDate, rating_avg = @RatingAvg, rating_count = @RatingCount
                          WHERE Id = @Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            AddMovieParameters(cmd, movie);
            cmd.Parameters.AddWithValue("@Id", movie.Id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteMovie(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "DELETE FROM movies WHERE Id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateMovieRating(int movieId)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"UPDATE movies SET 
                          rating_avg = COALESCE((SELECT AVG(score) FROM ratings WHERE movie_id = @movieId), 0),
                          rating_count = (SELECT COUNT(*) FROM ratings WHERE movie_id = @movieId)
                          WHERE Id = @movieId";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@movieId", movieId);
            cmd.ExecuteNonQuery();
        }

        private static Movie MapToMovie(NpgsqlDataReader reader)
        {
            return new Movie
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                OriginalTitle = reader.IsDBNull(reader.GetOrdinal("original_title")) ? null : reader.GetString(reader.GetOrdinal("original_title")),
                Year = reader.GetInt32(reader.GetOrdinal("year")),
                Country = reader.IsDBNull(reader.GetOrdinal("country")) ? null : reader.GetString(reader.GetOrdinal("country")),
                Genre = reader.IsDBNull(reader.GetOrdinal("genre")) ? null : reader.GetString(reader.GetOrdinal("genre")),
                DirectorId = reader.IsDBNull(reader.GetOrdinal("director_id")) ? null : reader.GetInt32(reader.GetOrdinal("director_id")),
                DirectorName = reader.IsDBNull(reader.GetOrdinal("DirectorName")) ? null : reader.GetString(reader.GetOrdinal("DirectorName")),
                Duration = reader.IsDBNull(reader.GetOrdinal("duration")) ? null : reader.GetInt32(reader.GetOrdinal("duration")),
                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
                PosterPath = reader.IsDBNull(reader.GetOrdinal("poster_path")) ? null : reader.GetString(reader.GetOrdinal("poster_path")),
                ReleaseDate = reader.IsDBNull(reader.GetOrdinal("release_date")) ? null : reader.GetDateTime(reader.GetOrdinal("release_date")),
                RatingAvg = reader.GetDouble(reader.GetOrdinal("rating_avg")),
                RatingCount = reader.GetInt32(reader.GetOrdinal("rating_count")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
            };
        }

        private static void AddMovieParameters(NpgsqlCommand cmd, Movie movie)
        {
            cmd.Parameters.AddWithValue("@Title", movie.Title);
            cmd.Parameters.AddWithValue("@OriginalTitle", movie.OriginalTitle ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Year", movie.Year);
            cmd.Parameters.AddWithValue("@Country", movie.Country ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Genre", movie.Genre ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@DirectorId", movie.DirectorId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Duration", movie.Duration ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", movie.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PosterPath", movie.PosterPath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ReleaseDate", movie.ReleaseDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RatingAvg", movie.RatingAvg);
            cmd.Parameters.AddWithValue("@RatingCount", movie.RatingCount);
            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
        }

        // ============ РЕЖИССЁРЫ ============
        public static List<Director> GetDirectors()
        {
            var directors = new List<Director>();
            using var conn = GetConnection();
            conn.Open();
            string sql = "SELECT * FROM directors ORDER BY FullName";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                directors.Add(new Director
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    BirthDate = reader.IsDBNull(reader.GetOrdinal("birth_date")) ? null : reader.GetDateTime(reader.GetOrdinal("birth_date")),
                    Country = reader.IsDBNull(reader.GetOrdinal("country")) ? null : reader.GetString(reader.GetOrdinal("country")),
                    Bio = reader.IsDBNull(reader.GetOrdinal("bio")) ? null : reader.GetString(reader.GetOrdinal("bio")),
                    PhotoPath = reader.IsDBNull(reader.GetOrdinal("photo_path")) ? null : reader.GetString(reader.GetOrdinal("photo_path"))
                });
            }
            return directors;
        }

        public static void AddDirector(Director director)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"INSERT INTO directors (FullName, birth_date, country, bio, photo_path) 
                          VALUES (@FullName, @BirthDate, @Country, @Bio, @PhotoPath) RETURNING Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FullName", director.FullName);
            cmd.Parameters.AddWithValue("@BirthDate", director.BirthDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Country", director.Country ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Bio", director.Bio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PhotoPath", director.PhotoPath ?? (object)DBNull.Value);
            director.Id = (int)cmd.ExecuteScalar();
        }

        public static void UpdateDirector(Director director)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "UPDATE directors SET FullName = @FullName, birth_date = @BirthDate, country = @Country, bio = @Bio, photo_path = @PhotoPath WHERE Id = @Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FullName", director.FullName);
            cmd.Parameters.AddWithValue("@BirthDate", director.BirthDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Country", director.Country ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Bio", director.Bio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PhotoPath", director.PhotoPath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Id", director.Id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteDirector(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "DELETE FROM directors WHERE Id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ============ ОЦЕНКИ ============
        public static List<Rating> GetRatings()
        {
            var ratings = new List<Rating>();
            using var conn = GetConnection();
            conn.Open();
            string sql = @"SELECT r.*, u.FullName as UserName, m.Title as MovieTitle 
                          FROM ratings r
                          LEFT JOIN users u ON r.user_id = u.Id
                          LEFT JOIN movies m ON r.movie_id = m.Id
                          ORDER BY r.created_at DESC";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ratings.Add(new Rating
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                    MovieId = reader.GetInt32(reader.GetOrdinal("movie_id")),
                    Score = reader.GetInt32(reader.GetOrdinal("score")),
                    Review = reader.IsDBNull(reader.GetOrdinal("review")) ? null : reader.GetString(reader.GetOrdinal("review")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : reader.GetDateTime(reader.GetOrdinal("updated_at"))
                });
            }
            return ratings;
        }

        public static Rating? GetUserRatingForMovie(int userId, int movieId)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "SELECT * FROM ratings WHERE user_id = @userId AND movie_id = @movieId";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@movieId", movieId);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Rating
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                    MovieId = reader.GetInt32(reader.GetOrdinal("movie_id")),
                    Score = reader.GetInt32(reader.GetOrdinal("score")),
                    Review = reader.IsDBNull(reader.GetOrdinal("review")) ? null : reader.GetString(reader.GetOrdinal("review")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("updated_at")) ? null : reader.GetDateTime(reader.GetOrdinal("updated_at"))
                };
            }
            return null;
        }

        public static void AddRating(Rating rating)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"INSERT INTO ratings (user_id, movie_id, score, review, created_at, updated_at) 
                          VALUES (@UserId, @MovieId, @Score, @Review, @CreatedAt, @UpdatedAt) RETURNING Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", rating.UserId);
            cmd.Parameters.AddWithValue("@MovieId", rating.MovieId);
            cmd.Parameters.AddWithValue("@Score", rating.Score);
            cmd.Parameters.AddWithValue("@Review", rating.Review ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
            cmd.Parameters.AddWithValue("@UpdatedAt", DBNull.Value);
            rating.Id = (int)cmd.ExecuteScalar();
            UpdateMovieRating(rating.MovieId);
        }

        public static void UpdateRating(Rating rating)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "UPDATE ratings SET score = @Score, review = @Review, updated_at = @UpdatedAt WHERE Id = @Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Score", rating.Score);
            cmd.Parameters.AddWithValue("@Review", rating.Review ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);
            cmd.Parameters.AddWithValue("@Id", rating.Id);
            cmd.ExecuteNonQuery();
            UpdateMovieRating(rating.MovieId);
        }

        public static void DeleteRating(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            string getMovieSql = "SELECT movie_id FROM ratings WHERE Id = @id";
            using var getCmd = new NpgsqlCommand(getMovieSql, conn);
            getCmd.Parameters.AddWithValue("@id", id);
            var movieId = getCmd.ExecuteScalar();

            string sql = "DELETE FROM ratings WHERE Id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            if (movieId != null)
                UpdateMovieRating(Convert.ToInt32(movieId));
        }

        // ============ СЕАНСЫ ============
        public static List<MovieSession> GetSessions()
        {
            var sessions = new List<MovieSession>();
            using var conn = GetConnection();
            conn.Open();
            string sql = @"SELECT s.*, m.Title as MovieTitle 
                          FROM movie_sessions s
                          LEFT JOIN movies m ON s.movie_id = m.Id
                          ORDER BY s.session_date DESC";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                sessions.Add(new MovieSession
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    MovieId = reader.GetInt32(reader.GetOrdinal("movie_id")),
                    SessionDate = reader.GetDateTime(reader.GetOrdinal("session_date")),
                    Hall = reader.IsDBNull(reader.GetOrdinal("hall")) ? null : reader.GetString(reader.GetOrdinal("hall")),
                    Price = reader.IsDBNull(reader.GetOrdinal("price")) ? null : reader.GetDecimal(reader.GetOrdinal("price")),
                    IsPast = reader.GetBoolean(reader.GetOrdinal("is_past")),
                    Note = reader.IsDBNull(reader.GetOrdinal("note")) ? null : reader.GetString(reader.GetOrdinal("note"))
                });
            }
            return sessions;
        }

        public static void AddSession(MovieSession session)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = @"INSERT INTO movie_sessions (movie_id, session_date, hall, price, is_past, note) 
                          VALUES (@MovieId, @SessionDate, @Hall, @Price, @IsPast, @Note) RETURNING Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MovieId", session.MovieId);
            cmd.Parameters.AddWithValue("@SessionDate", session.SessionDate);
            cmd.Parameters.AddWithValue("@Hall", session.Hall ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Price", session.Price ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@IsPast", session.IsPast);
            cmd.Parameters.AddWithValue("@Note", session.Note ?? (object)DBNull.Value);
            session.Id = (int)cmd.ExecuteScalar();
        }

        public static void UpdateSession(MovieSession session)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "UPDATE movie_sessions SET movie_id = @MovieId, session_date = @SessionDate, hall = @Hall, price = @Price, is_past = @IsPast, note = @Note WHERE Id = @Id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MovieId", session.MovieId);
            cmd.Parameters.AddWithValue("@SessionDate", session.SessionDate);
            cmd.Parameters.AddWithValue("@Hall", session.Hall ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Price", session.Price ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@IsPast", session.IsPast);
            cmd.Parameters.AddWithValue("@Note", session.Note ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Id", session.Id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteSession(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = "DELETE FROM movie_sessions WHERE Id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ============ ВСПОМОГАТЕЛЬНЫЕ ============
        public static int GetNextId(string tableName)
        {
            using var conn = GetConnection();
            conn.Open();
            string sql = $"SELECT COALESCE(MAX(Id), 0) + 1 FROM {tableName}";
            using var cmd = new NpgsqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}