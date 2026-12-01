using System.Text.Json.Serialization;

namespace SportSphere.Models;

public sealed class Profile
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string StudentId { get; set; } = "";
    public string Department { get; set; } = "";
    public string Role { get; set; } = "Student";
}
public sealed class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sport { get; set; } = "Football";
    public string Format { get; set; } = "Knockout";
    public string Venue { get; set; } = "";
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(14);
    public DateTime RegistrationDeadline { get; set; } = DateTime.Today.AddDays(7);
    public string Description { get; set; } = "";
    public int MaxParticipants { get; set; } = 32;
    [JsonIgnore] public string ArtClass => Sport.ToLowerInvariant().Replace(" ", "-");
    [JsonIgnore] public string SportIcon => Sport switch { "Football" => "dribbble", "Badminton" => "award", "Basketball" => "dribbble", "Cricket" => "bullseye", "Table Tennis" => "record-circle", "Volleyball" => "globe2", "Athletics" => "stopwatch", _ => "trophy" };
}
public sealed class TournamentRegistration
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public string UserId { get; set; } = "";
    public string TeamName { get; set; } = "";
    public string Status { get; set; } = "Confirmed";
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
public sealed class MatchFixture
{
    public int Id { get; set; }
    public int TournamentId { get; set; }
    public string RoundName { get; set; } = "Opening Round";
    public string ParticipantA { get; set; } = "";
    public string ParticipantB { get; set; } = "";
    public DateTime ScheduledAt { get; set; } = DateTime.Today.AddDays(14).AddHours(10);
    public string Venue { get; set; } = "";
    public int? ScoreA { get; set; }
    public int? ScoreB { get; set; }
    public string Status { get; set; } = "Scheduled";
}
public sealed class CampusData
{
    public List<Profile> Users { get; set; } = new();
    public List<Tournament> Tournaments { get; set; } = new();
    public List<TournamentRegistration> Registrations { get; set; } = new();
    public List<MatchFixture> Fixtures { get; set; } = new();
    public string? ActiveUserId { get; set; }
}
[JsonSerializable(typeof(CampusData))]
internal partial class CampusJsonContext : JsonSerializerContext { }
