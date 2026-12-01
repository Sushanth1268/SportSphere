using System.Text.Json;
using Microsoft.JSInterop;
using SportSphere.Models;

namespace SportSphere.Services;

public sealed class CampusStore(IJSRuntime js)
{
    private const string Key = "sportsphere.demo.v1";
    public CampusData Data { get; private set; } = new();
    public bool StorageAvailable { get; private set; } = true;
    public Profile? CurrentUser => Data.Users.FirstOrDefault(u => u.Id == Data.ActiveUserId);
    public bool IsAdmin => CurrentUser?.Role == "Admin";
    public int Count(int id) => Data.Registrations.Count(r => r.TournamentId == id);
    public int Spots(Tournament t) => Math.Max(0, t.MaxParticipants - Count(t.Id));
    public bool IsOpen(Tournament t) => DateTime.Today <= t.RegistrationDeadline.Date && DateTime.Today <= t.StartDate.Date && Spots(t) > 0;
    public string Availability(Tournament t) => Spots(t) == 0 ? "Full" : IsOpen(t) ? "Open" : "Closed";
    public string EventName(int id) => Data.Tournaments.FirstOrDefault(t => t.Id == id)?.Name ?? "Unknown event";
    public string SportName(int id) => Data.Tournaments.FirstOrDefault(t => t.Id == id)?.Sport ?? "Sports";
    public string Venue(MatchFixture f) => string.IsNullOrWhiteSpace(f.Venue) ? Data.Tournaments.FirstOrDefault(t => t.Id == f.TournamentId)?.Venue ?? "TBA" : f.Venue;
    public async Task InitializeAsync()
    {
        try
        {
            var raw = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (!string.IsNullOrEmpty(raw)) Data = JsonSerializer.Deserialize(raw, CampusJsonContext.Default.CampusData) ?? Seed();
            else { Data = Seed(); await SaveAsync(); }
        }
        catch { StorageAvailable = false; Data = Seed(); }
    }
    public async Task SaveAsync()
    {
        try { await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(Data, CampusJsonContext.Default.CampusData)); StorageAvailable = true; }
        catch { StorageAvailable = false; }
    }
    public async Task ResetAsync() { Data = Seed(); await SaveAsync(); }
    private static CampusData Seed()
    {
        var today = DateTime.Today;
        var data = new CampusData();
        data.Users.AddRange(new[] {
            new Profile { Id="admin", FullName="Campus Sports Admin", Email="admin@sportsphere.local", Department="Sports Committee", Role="Admin" },
            new Profile { Id="student", FullName="Demo Student", Email="student@sportsphere.local", StudentId="DEMO-001", Department="IT" },
            new Profile { Id="player2", FullName="Sample Player", Email="player2@sportsphere.local", StudentId="DEMO-002", Department="CSE" }
        });
        data.Tournaments.AddRange(new[] {
            new Tournament { Id=1, Name="Inter-Department Football Cup", Sport="Football", Format="Knockout", Venue="Campus Main Ground", StartDate=today.AddDays(12), RegistrationDeadline=today.AddDays(8), MaxParticipants=64, Description="Represent your department in a competitive campus football championship. Bring your squad and play for the title." },
            new Tournament { Id=2, Name="Campus Badminton Open", Sport="Badminton", Format="Singles", Venue="Indoor Sports Hall", StartDate=today.AddDays(16), RegistrationDeadline=today.AddDays(11), MaxParticipants=32, Description="Fast rallies and fierce competition. Open to players of all skill levels across campus." },
            new Tournament { Id=3, Name="Basketball 3x3 Challenge", Sport="Basketball", Format="Team (3v3)", Venue="Basketball Court", StartDate=today.AddDays(20), RegistrationDeadline=today.AddDays(15), MaxParticipants=48, Description="Three players. One court. Take on the campus in this fast-paced half-court tournament." },
            new Tournament { Id=4, Name="IARE Premier Box Cricket", Sport="Cricket", Format="League + Knockout", Venue="Box Cricket Arena", StartDate=today.AddDays(25), RegistrationDeadline=today.AddDays(19), MaxParticipants=80, Description="Build your team and compete in a campus cricket league followed by knockout finals." },
            new Tournament { Id=5, Name="Table Tennis Autumn Clash", Sport="Table Tennis", Format="Singles", Venue="Indoor Recreation Room", StartDate=today.AddDays(29), RegistrationDeadline=today.AddDays(24), MaxParticipants=24, Description="Showcase your reflexes, spins and strategy at the campus table tennis open." }
        });
        data.Registrations.AddRange(new[] { new TournamentRegistration { Id=1, TournamentId=1, UserId="student", TeamName="IT Strikers" }, new TournamentRegistration { Id=2, TournamentId=1, UserId="player2", TeamName="CSE United", Status="Checked In" } });
        data.Fixtures.AddRange(new[] {
            new MatchFixture { Id=1, TournamentId=1, RoundName="Opening Round", ParticipantA="IT Strikers", ParticipantB="CSE United", ScheduledAt=today.AddDays(12).AddHours(10) },
            new MatchFixture { Id=2, TournamentId=2, RoundName="Round of 16", ParticipantA="Player A", ParticipantB="Player B", ScheduledAt=today.AddDays(16).AddHours(11) },
            new MatchFixture { Id=3, TournamentId=3, RoundName="Group A · Match 1", ParticipantA="Hoop Squad", ParticipantB="Court Kings", ScheduledAt=today.AddDays(20).AddHours(15) },
            new MatchFixture { Id=4, TournamentId=1, RoundName="Exhibition Match", ParticipantA="ECE Eagles", ParticipantB="MECH Titans", ScheduledAt=today.AddDays(-1).AddHours(14), ScoreA=3, ScoreB=1, Status="Completed" }
        });
        return data;
    }
}
