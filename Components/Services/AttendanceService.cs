using EventEase.Models;

namespace EventEase.Services;

public class AttendanceService
{
    private readonly Dictionary<int, List<RegistrationModel>> _attendees = new();

    public void Register(int eventId, RegistrationModel user)
    {
        if (!_attendees.ContainsKey(eventId))
        {
            _attendees[eventId] = new List<RegistrationModel>();
        }

        _attendees[eventId].Add(new RegistrationModel
        {
            FullName = user.FullName,
            Email = user.Email
        });
    }

    public List<RegistrationModel> GetAttendees(int eventId)
    {
        return _attendees.TryGetValue(eventId, out var attendees)
            ? attendees
            : new List<RegistrationModel>();
    }
}