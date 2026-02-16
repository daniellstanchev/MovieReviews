using Data.Repositories.IRepositories;
using DTOs;
using Entities;
using Services.IServices;

namespace Services.ServiceBase
{
    public class SeriesService : ISeriesService
    {
        private readonly ISeriesRepository _seriesRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IActorRepository _actorRepository;
        private readonly ISeasonRepository _seasonRepository;
        private readonly IEpisodeRepository _episodeRepository;

        public SeriesService(ISeriesRepository seriesRepository, IGenreRepository genreRepository,
            IActorRepository actorRepository, ISeasonRepository seasonRepository, IEpisodeRepository episodeRepository)
        {
            _seriesRepository = seriesRepository;
            _genreRepository = genreRepository;
            _actorRepository = actorRepository;
            _seasonRepository = seasonRepository;
            _episodeRepository = episodeRepository;
        }

        public async Task<IEnumerable<Series>> GetAllSeriesAsync()
        {
            return await _seriesRepository.GetAllAsync();
        }

        public async Task<Series?> GetSeriesDetailsAsync(int id)
        {
            return await _seriesRepository.GetSeriesWithDetailsAsync(id);
        }

        public async Task<Series> AddSeriesAsync(CreateSeriesDto dto)
        {
            var newSeries = new Series
            {
                Title = dto.Title,
                Description = dto.Description,
                ReleaseYear = dto.ReleaseYear,
                SeriesGenres = new List<SeriesGenre>(),
                SeriesActors = new List<SeriesActor>()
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
                newSeries.SeriesGenres.Add(new SeriesGenre { Genre = genre });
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
                newSeries.SeriesActors.Add(new SeriesActor { Actor = actor });
            }

            await _seriesRepository.AddAsync(newSeries);
            await _seriesRepository.SaveChangesAsync();

            return newSeries;
        }

        public async Task<Series> AddSeasonWithEpisodesAsync(int seriesId, CreateSeasonDto dto)
        {
            var series = await _seriesRepository.GetByIdAsync(seriesId);
            if (series == null)
            {
                throw new ArgumentException($"Series with id {seriesId} not found.");
            }

            var season = new Season
            {
                Number = dto.SeasonNumber,
                SeriesId = seriesId,
                Episodes = new List<Episode>()
            };

            foreach (var episodeDto in dto.Episodes)
            {
                var episode = new Episode
                {
                    Title = episodeDto.Title,
                    Description = episodeDto.Description,
                    Number = episodeDto.EpisodeNumber
                };

                season.Episodes.Add(episode);
            }

            await _seasonRepository.AddAsync(season);

            await _seasonRepository.SaveChangesAsync();

            await _episodeRepository.SaveChangesAsync();

            series.Seasons.Add(season);
            _seriesRepository.Update(series);
            await _seriesRepository.SaveChangesAsync();

            return series;
        }

        public async Task UpdateSeriesAsync(Series series)
        {
            _seriesRepository.Update(series);
            await _seriesRepository.SaveChangesAsync();
        }

        public async Task<MessageResponse> DeleteSeriesAsync(int id)
        {
            var series = await _seriesRepository.GetByIdAsync(id);

            if (series != null)
            {
                _seriesRepository.Remove(series);
                await _seriesRepository.SaveChangesAsync();
                return new MessageResponse
                {
                    Success = true,
                    Message = $"Series {series.Title} was deleted successfully!"
                };
            }
            else
            {
                return new MessageResponse
                {
                    Success = false,
                    Message = $"There is no series with id {id}"
                };
            }
        }

        public async Task<Series?> GetByIdAsync(int id)
        {
            return await _seriesRepository.GetByIdAsync(id);
        }
    }
}
