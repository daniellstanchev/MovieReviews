using Data.Repositories.IRepositories;
using DTOs;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IActorRepository _actorRepository;
        private readonly IGenreRepository _genreRepository;

        public MovieService(IMovieRepository movieRepository, IActorRepository actorRepository,
            IGenreRepository genreRepository)
        {
            _movieRepository = movieRepository;
            _actorRepository = actorRepository;
            _genreRepository = genreRepository;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync() => await _movieRepository.GetAllAsync();

        public async Task<Movie?> GetByIdAsync(int id) => await _movieRepository.GetByIdAsync(id);

        public async Task<Movie?> GetDetailsAsync(int id) => await _movieRepository.GetMovieWithDetailsAsync(id);

        public async Task<Movie> CreateAsync(Movie movie)
        {
            await _movieRepository.AddAsync(movie);
            await _movieRepository.SaveChangesAsync();
            return movie;
        }

        public async Task UpdateAsync(Movie movie)
        {
            _movieRepository.Update(movie);
            await _movieRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie != null)
            {
                _movieRepository.Remove(movie);
                await _movieRepository.SaveChangesAsync();
            }
        }
        public async Task<List<Movie>> SearchByTitleAsync(string title)
        {
            return await _movieRepository.SearchByTitleAsync(title);
        }

        public async Task<List<Movie>> SearchByActorNameAsync(string actorName)
        {
            return await _movieRepository.SearchByActorNameAsync(actorName);
        }
        public async Task<List<Movie>> GetMoviesByGenreAsync(List<int> genreIds)
        {
            return await _movieRepository.GetMoviesByGenresAsync(genreIds);
        }
        public async Task<Movie> AddMovieByNameAsync(AddMovieDto dto)
        {
            var newMovie = new Movie
            {
                Title = dto.Title,
                Description = dto.Description,
                ReleaseYear = dto.ReleaseYear,
                MovieGenres = new List<MovieGenre>(),
                MovieActors = new List<MovieActor>()
            };

            foreach (var genreName in dto.GenreNames)
            {
                var genre = await _genreRepository.GetByNameAsync(genreName);
                if (genre == null)
                {
                    genre = new Genre { Name = genreName };
                    await _genreRepository.AddAsync(genre);
                    await _genreRepository.SaveChangesAsync();
                }
                newMovie.MovieGenres.Add(new MovieGenre { Genre = genre });
            }

            foreach (var actorDto in dto.Actors)
            {
                var actor = await _actorRepository.GetByNameAsync(actorDto.Name);
                if (actor == null)
                {
                    actor = new Actor { Name = actorDto.Name, Birthday = actorDto.Birthday };
                    await _actorRepository.AddAsync(actor);
                    await _actorRepository.SaveChangesAsync();
                }
                newMovie.MovieActors.Add(new MovieActor { Actor = actor });
            }

            await _movieRepository.AddAsync(newMovie);
            await _movieRepository.SaveChangesAsync();

            return newMovie;
        }

        public async Task<MessageResponse> DeleteMovieAsync(int id)
        {
            Movie? movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
                return new MessageResponse
                {
                    Success = false,
                    Message = $"There is no movie with id {id}!"
                };

            _movieRepository.Remove(movie);
            await _movieRepository.SaveChangesAsync();
            return new MessageResponse
            {
                Success = true,
                Message = $"Movie {movie.Title} was deleted successfully!"
            };
        }
    }
}

