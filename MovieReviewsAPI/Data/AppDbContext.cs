using Entities;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Actor> Actors => Set<Actor>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<Genre> Genres => Set<Genre>();

        public DbSet<MovieActor> MovieActors => Set<MovieActor>();
        public DbSet<MovieGenre> MovieGenres => Set<MovieGenre>();
        public DbSet<AccountGenre> AccountGenres => Set<AccountGenre>();
        public DbSet<Series> Series { get; set; }
        public DbSet<Season> Seasons { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<SeriesGenre> SeriesGenres { get; set; }
        public DbSet<SeriesActor> SeriesActors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action" },
                new Genre { Id = 2, Name = "Comedy" },
                new Genre { Id = 3, Name = "Drama" },
                new Genre { Id = 4, Name = "Horror" },
                new Genre { Id = 5, Name = "Sci-Fi" },
                new Genre { Id = 6, Name = "Romance" }
            );

            modelBuilder.Entity<Actor>().HasData(
                new Actor { Id = 1, Name = "Vin Diesel", Birthday = new DateOnly(1967, 7, 18) },
                new Actor { Id = 2, Name = "Paul Walker", Birthday = new DateOnly(1973, 9, 12) },
                new Actor { Id = 3, Name = "Tom Cruise", Birthday = new DateOnly(1962, 7, 3) },
                new Actor { Id = 4, Name = "Bruce Willis", Birthday = new DateOnly(1955, 3, 19) },
                new Actor { Id = 5, Name = "Chris Rock", Birthday = new DateOnly(1965, 2, 7) },
                new Actor { Id = 6, Name = "Anthony Hopkins", Birthday = new DateOnly(1937, 12, 31) },
                new Actor { Id = 7, Name = "Jennifer Aniston", Birthday = new DateOnly(1969, 2, 11) },
                new Actor { Id = 8, Name = "Mahershala Ali", Birthday = new DateOnly(1974, 2, 16) },
                new Actor { Id = 9, Name = "Viggo Mortensen", Birthday = new DateOnly(1958, 10, 20) },
                new Actor { Id = 10, Name = "Matthew McConaughey", Birthday = new DateOnly(1969, 11, 4) },
                new Actor { Id = 11, Name = "Anne Hathaway", Birthday = new DateOnly(1982, 11, 12) },
                new Actor { Id = 12, Name = "Chris Pine", Birthday = new DateOnly(1980, 8, 26) },
                new Actor { Id = 13, Name = "Zoe Saldana", Birthday = new DateOnly(1978, 6, 19) },
                new Actor { Id = 14, Name = "Vera Farmiga", Birthday = new DateOnly(1973, 8, 6) },
                new Actor { Id = 15, Name = "Patrick Wilson", Birthday = new DateOnly(1973, 7, 3) },
                new Actor { Id = 16, Name = "Bill Skarsgård", Birthday = new DateOnly(1990, 8, 9) },
                new Actor { Id = 17, Name = "Ryan Gosling", Birthday = new DateOnly(1980, 11, 12) },
                new Actor { Id = 18, Name = "Rachel McAdams", Birthday = new DateOnly(1978, 11, 17) },
                new Actor { Id = 19, Name = "Sandra Bullock", Birthday = new DateOnly(1964, 7, 26) },
                new Actor { Id = 20, Name = "Ryan Reynolds", Birthday = new DateOnly(1976, 10, 23) }
            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "Fast & Furious", ReleaseYear = 2009, Description = "An undercover cop infiltrates the world of street racing." },
                new Movie { Id = 2, Title = "Mission: Impossible", ReleaseYear = 1996, Description = "A spy is framed and must uncover the mole who betrayed him." },
                new Movie { Id = 3, Title = "Die Hard", ReleaseYear = 1988, Description = "A cop tries to save his wife and others from terrorists." },
                new Movie { Id = 4, Title = "Bad Company", ReleaseYear = 2002, Description = "A streetwise hustler is recruited to replace a spy." },
                new Movie { Id = 5, Title = "Mother's Day", ReleaseYear = 2016, Description = "Intersecting lives leading up to Mother’s Day." },
                new Movie { Id = 6, Title = "Green Book", ReleaseYear = 2018, Description = "A working-class Italian-American drives an African-American pianist in the 1960s." },
                new Movie { Id = 7, Title = "Interstellar", ReleaseYear = 2014, Description = "Explorers travel through a wormhole in space to ensure humanity's survival." },
                new Movie { Id = 8, Title = "Star Trek", ReleaseYear = 2009, Description = "The crew of the Enterprise begins its maiden voyage." },
                new Movie { Id = 9, Title = "The Conjuring", ReleaseYear = 2013, Description = "Paranormal investigators help a family terrorized by a dark presence." },
                new Movie { Id = 10, Title = "It", ReleaseYear = 2017, Description = "A group of kids face an evil clown haunting their town." },
                new Movie { Id = 11, Title = "The Notebook", ReleaseYear = 2004, Description = "A young couple fall in love in the 1940s." },
                new Movie { Id = 12, Title = "The Proposal", ReleaseYear = 2009, Description = "A pushy boss forces her assistant to marry her to avoid deportation." }
            );

            modelBuilder.Entity<MovieGenre>().HasData(
                new MovieGenre { MovieId = 1, GenreId = 1 },
                new MovieGenre { MovieId = 2, GenreId = 1 },
                new MovieGenre { MovieId = 3, GenreId = 1 },
                new MovieGenre { MovieId = 3, GenreId = 3 },
                new MovieGenre { MovieId = 4, GenreId = 2 },
                new MovieGenre { MovieId = 5, GenreId = 2 },
                new MovieGenre { MovieId = 5, GenreId = 3 },
                new MovieGenre { MovieId = 6, GenreId = 3 },
                new MovieGenre { MovieId = 7, GenreId = 4 },
                new MovieGenre { MovieId = 7, GenreId = 3 },
                new MovieGenre { MovieId = 8, GenreId = 4 },
                new MovieGenre { MovieId = 9, GenreId = 4 },
                new MovieGenre { MovieId = 9, GenreId = 5 },
                new MovieGenre { MovieId = 10, GenreId = 5 },
                new MovieGenre { MovieId = 11, GenreId = 6 },
                new MovieGenre { MovieId = 11, GenreId = 3 },
                new MovieGenre { MovieId = 12, GenreId = 6 },
                new MovieGenre { MovieId = 12, GenreId = 2 }
            );

            modelBuilder.Entity<MovieActor>().HasData(
                new MovieActor { MovieId = 1, ActorId = 1 },
                new MovieActor { MovieId = 1, ActorId = 2 },
                new MovieActor { MovieId = 2, ActorId = 3 },
                new MovieActor { MovieId = 3, ActorId = 4 },
                new MovieActor { MovieId = 4, ActorId = 5 },
                new MovieActor { MovieId = 4, ActorId = 6 },
                new MovieActor { MovieId = 5, ActorId = 7 },
                new MovieActor { MovieId = 6, ActorId = 8 },
                new MovieActor { MovieId = 6, ActorId = 9 },
                new MovieActor { MovieId = 7, ActorId = 10 },
                new MovieActor { MovieId = 7, ActorId = 11 },
                new MovieActor { MovieId = 8, ActorId = 12 },
                new MovieActor { MovieId = 8, ActorId = 13 },
                new MovieActor { MovieId = 9, ActorId = 14 },
                new MovieActor { MovieId = 9, ActorId = 15 },
                new MovieActor { MovieId = 10, ActorId = 16 },
                new MovieActor { MovieId = 11, ActorId = 17 },
                new MovieActor { MovieId = 11, ActorId = 18 },
                new MovieActor { MovieId = 12, ActorId = 19 },
                new MovieActor { MovieId = 12, ActorId = 20 }
            );

            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    Id = 8,
                    Username = "CEO",
                    PasswordHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", // admin123
                    Role = "Admin",
                }
            );

            modelBuilder.Entity<UserProfile>().HasData(
                new UserProfile
                {
                    Id = 2,
                    FirstName = "Boris",
                    LastName = "Petrov",
                    Birthday = new DateOnly(2001, 5, 12),
                    Bio = "CEO of MovieReviews",
                    AccountId = 8
                }
            );

            modelBuilder.Entity<Actor>().HasData(
                new Actor { Id = 23, Name = "Úrsula Corberó", Birthday = new DateOnly(1989, 8, 11) },
                new Actor { Id = 24, Name = "Álvaro Morte", Birthday = new DateOnly(1975, 2, 23) },
                new Actor { Id = 25, Name = "Emilia Clarke", Birthday = new DateOnly(1986, 10, 23) },
                new Actor { Id = 26, Name = "Kit Harington", Birthday = new DateOnly(1986, 12, 26) }
            );

            modelBuilder.Entity<Series>().HasData(
                new Series { Id = 1, Title = "Money Heist", Description = "A criminal mastermind plans the biggest heist.", ReleaseYear = 2017 },
                new Series { Id = 2, Title = "Game of Thrones", Description = "Nine noble families wage war for control over the lands of Westeros.", ReleaseYear = 2011 }
            );

            modelBuilder.Entity<Season>().HasData(
                new Season { Id = 1, Number = 1, SeriesId = 1 },
                new Season { Id = 2, Number = 2, SeriesId = 1 },
                new Season { Id = 3, Number = 1, SeriesId = 2 },
                new Season { Id = 4, Number = 2, SeriesId = 2 }
            );

            modelBuilder.Entity<Episode>().HasData(
                new Episode { Id = 1, Number = 1, Title = "Episode 1", SeasonId = 1 },
                new Episode { Id = 2, Number = 2, Title = "Episode 2", SeasonId = 1 },
                new Episode { Id = 3, Number = 1, Title = "Winter Is Coming", SeasonId = 3 },
                new Episode { Id = 4, Number = 2, Title = "The Kingsroad", SeasonId = 3 }
            );

            modelBuilder.Entity<SeriesActor>().HasData(
                new SeriesActor { SeriesId = 1, ActorId = 23 },
                new SeriesActor { SeriesId = 1, ActorId = 24 },
                new SeriesActor { SeriesId = 2, ActorId = 25 },
                new SeriesActor { SeriesId = 2, ActorId = 26 }
            );

            
            modelBuilder.Entity<SeriesGenre>().HasData(
                new SeriesGenre { SeriesId = 1, GenreId = 3 },
                new SeriesGenre { SeriesId = 2, GenreId = 1 }
            );

            modelBuilder.Entity<Account>()
                .HasOne(a => a.User)
                .WithOne(p => p.Account)
                .HasForeignKey<UserProfile>(p => p.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Account)
                .WithMany(a => a.Reviews)
                .HasForeignKey(r => r.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Season)
                .WithMany(s => s.Reviews)
                .HasForeignKey(r => r.SeasonId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MovieActor>()
                .HasKey(ma => new { ma.MovieId, ma.ActorId });
            modelBuilder.Entity<MovieActor>()
                .HasOne(ma => ma.Movie)
                .WithMany(m => m.MovieActors)
                .HasForeignKey(ma => ma.MovieId);
            modelBuilder.Entity<MovieActor>()
                .HasOne(ma => ma.Actor)
                .WithMany(a => a.MovieActors)
                .HasForeignKey(ma => ma.ActorId);

            modelBuilder.Entity<MovieGenre>()
                .HasKey(mg => new { mg.MovieId, mg.GenreId });
            modelBuilder.Entity<MovieGenre>()
                .HasOne(mg => mg.Movie)
                .WithMany(m => m.MovieGenres)
                .HasForeignKey(mg => mg.MovieId);
            modelBuilder.Entity<MovieGenre>()
                .HasOne(mg => mg.Genre)
                .WithMany(g => g.MovieGenres)
                .HasForeignKey(mg => mg.GenreId);

            modelBuilder.Entity<AccountGenre>()
                .HasKey(ag => new { ag.AccountId, ag.GenreId });
            modelBuilder.Entity<AccountGenre>()
                .HasOne(ag => ag.Account)
                .WithMany(a => a.AccountGenres)
                .HasForeignKey(ag => ag.AccountId);
            modelBuilder.Entity<AccountGenre>()
                .HasOne(ag => ag.Genre)
                .WithMany(g => g.AccountGenres)
                .HasForeignKey(ag => ag.GenreId);

            modelBuilder.Entity<SeriesGenre>().HasKey(sg => new { sg.SeriesId, sg.GenreId });
            modelBuilder.Entity<SeriesActor>().HasKey(sa => new { sa.SeriesId, sa.ActorId });

            modelBuilder.Entity<AccountGenre>().HasKey(ag => new { ag.AccountId, ag.GenreId });
        }
    }
}

