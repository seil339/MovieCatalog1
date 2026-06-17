using MovieCatalog.Models;

namespace MovieCatalog.Data
{
    public static class DataStore
    {
        public static List<User> Users = new();
        public static List<Role> Roles = new();
        public static List<Movie> Movies = new();
        public static List<Director> Directors = new();
        public static List<Rating> Ratings = new();
        public static List<MovieSession> Sessions = new();

        public static User? CurrentUser { get; set; }

        public static void SeedDatabase()
        {
            Roles = DatabaseHelper.GetRoles();
            Users = DatabaseHelper.GetUsers();
            Movies = DatabaseHelper.GetMovies();
            Directors = DatabaseHelper.GetDirectors();
            Ratings = DatabaseHelper.GetRatings();
            Sessions = DatabaseHelper.GetSessions();
        }

        public static void RefreshUsers() => Users = DatabaseHelper.GetUsers();
        public static void RefreshMovies() => Movies = DatabaseHelper.GetMovies();
        public static void RefreshDirectors() => Directors = DatabaseHelper.GetDirectors();
        public static void RefreshRatings() => Ratings = DatabaseHelper.GetRatings();
        public static void RefreshSessions() => Sessions = DatabaseHelper.GetSessions();

        // ============ MOVIES ============
        public static void AddMovie(Movie movie) { DatabaseHelper.AddMovie(movie); RefreshMovies(); }
        public static void UpdateMovie(Movie movie) { DatabaseHelper.UpdateMovie(movie); RefreshMovies(); }
        public static void DeleteMovie(int id) { DatabaseHelper.DeleteMovie(id); RefreshMovies(); }
        public static int NextMovieId() => DatabaseHelper.GetNextId("movies");

        // ============ DIRECTORS ============
        public static void AddDirector(Director director) { DatabaseHelper.AddDirector(director); RefreshDirectors(); }
        public static void UpdateDirector(Director director) { DatabaseHelper.UpdateDirector(director); RefreshDirectors(); }
        public static void DeleteDirector(int id) { DatabaseHelper.DeleteDirector(id); RefreshDirectors(); }
        public static int NextDirectorId() => DatabaseHelper.GetNextId("directors");

        // ============ RATINGS ============
        public static void AddRating(Rating rating) { DatabaseHelper.AddRating(rating); RefreshRatings(); RefreshMovies(); }
        public static void UpdateRating(Rating rating) { DatabaseHelper.UpdateRating(rating); RefreshRatings(); RefreshMovies(); }
        public static void DeleteRating(int id) { DatabaseHelper.DeleteRating(id); RefreshRatings(); RefreshMovies(); }
        public static int NextRatingId() => DatabaseHelper.GetNextId("ratings");
        public static Rating? GetUserRating(int userId, int movieId) => DatabaseHelper.GetUserRatingForMovie(userId, movieId);

        // ============ SESSIONS ============
        public static void AddSession(MovieSession session) { DatabaseHelper.AddSession(session); RefreshSessions(); }
        public static void UpdateSession(MovieSession session) { DatabaseHelper.UpdateSession(session); RefreshSessions(); }
        public static void DeleteSession(int id) { DatabaseHelper.DeleteSession(id); RefreshSessions(); }
        public static int NextSessionId() => DatabaseHelper.GetNextId("movie_sessions");

        // ============ USERS ============
        public static User? GetUserByLogin(string login, string password) => DatabaseHelper.GetUserByLogin(login, password);
        public static void UpdateUserRole(int userId, int roleId) { DatabaseHelper.UpdateUserRole(userId, roleId); RefreshUsers(); }
    }
}