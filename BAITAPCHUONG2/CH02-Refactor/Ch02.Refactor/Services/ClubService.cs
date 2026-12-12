
using EduHub.Ch02.Domain;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;

namespace EduHub.Ch02.Services;

public class ClubService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IAppLogger _logger;
    private readonly INotificationServiceFactory _notificationFactory;

    public ClubService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IAppLogger logger,
        INotificationServiceFactory notificationFactory)
    {
        _clubRepository = clubRepository;
        _memberRepository = memberRepository;
        _logger = logger;
        _notificationFactory = notificationFactory;
    }

    public Club CreateClub(
        string name,
        string description,
        string recipient)
    {
        var club = Club.Create(name, description);

        _clubRepository.Add(club);

        _logger.Log($"Created club: {club.Name}");

        var channel = ResolveChannel(recipient);
        var notification = _notificationFactory.Create(channel);

        notification.Send(
            recipient,
            "Club created",
            $"Club {club.Name} has been created.");

        return club;
    }

    public Member AddMemberToClub(
        Guid clubId,
        string name,
        string email)
    {
        var club = _clubRepository.GetById(clubId);

        if (club == null)
            throw new InvalidOperationException("Club not found.");

        var currentCount = _memberRepository.CountByClubId(clubId);

        if (!club.HasRoom(currentCount))
            throw new InvalidOperationException("Club is full.");

        var member = new Member
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Name = name,
            Email = email
        };

        _memberRepository.Add(member);

        _logger.Log($"Added member {name} to club {club.Name}");

        var channel = ResolveChannel(email);
        var notification = _notificationFactory.Create(channel);

        notification.Send(
            email,
            "Welcome to club",
            $"You have joined {club.Name}.");

        return member;
    }

    public List<Club> GetAllClubs()
    {
        return _clubRepository.GetAll();
    }

    private static NotificationChannel ResolveChannel(string email)
    {
        if (email.EndsWith("@gmail.com",
                StringComparison.OrdinalIgnoreCase))
            return NotificationChannel.Gmail;

        if (email.EndsWith("@yahoo.com",
                StringComparison.OrdinalIgnoreCase))
            return NotificationChannel.Yahoo;

        return NotificationChannel.Generic;
    }
}
