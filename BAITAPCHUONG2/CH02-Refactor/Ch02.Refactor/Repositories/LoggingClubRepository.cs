
using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

public class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _repository;
    private readonly IAppLogger _logger;

    public LoggingClubRepository(
        IClubRepository repository,
        IAppLogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public void Add(Club club)
    {
        _logger.Log($"Adding club: {club.Name}");

        _repository.Add(club);

        _logger.Log($"Added club successfully: {club.Name}");
    }

    public Club? GetById(Guid id)
    {
        _logger.Log($"Getting club by ID: {id}");

        var club = _repository.GetById(id);

        _logger.Log(
            club == null
                ? $"Club not found: {id}"
                : $"Found club: {club.Name}");

        return club;
    }

    public List<Club> GetAll()
    {
        _logger.Log("Getting all clubs");

        var clubs = _repository.GetAll();

        _logger.Log($"Retrieved {clubs.Count} clubs");

        return clubs;
    }
}
