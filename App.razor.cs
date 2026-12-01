using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SportSphere.Models;
using SportSphere.Services;

namespace SportSphere;

public partial class App
{
    [Inject] public CampusStore Store { get; set; } = default!;
    [Inject] public IJSRuntime JS { get; set; } = default!;
    private bool ready;
    private string page = "home", notice = "", search = "", sport = "", availability = "", fixtureStatus = "", teamName = "";
    private bool warning;
    private int fixtureEvent, selectedId, returnEvent;
    private string email = "", password = "", fullName = "", roll = "", department = "";
    private Tournament draft = new();
    private MatchFixture newFixture = new();
    private MatchFixture? fixtureDraft;
    private static readonly string[] Sports = { "Football", "Badminton", "Basketball", "Cricket", "Table Tennis", "Volleyball", "Athletics", "Other" };
    private static readonly string[] Formats = { "Knockout", "Singles", "Doubles", "Team (3v3)", "League", "League + Knockout" };
    private static readonly string[] Statuses = { "Scheduled", "Live", "Completed" };
    private CampusData Data => Store.Data;
    private Profile? User => Store.CurrentUser;
    private bool Admin => Store.IsAdmin;
    private Tournament? Selected => Data.Tournaments.FirstOrDefault(t => t.Id == selectedId);
    private IEnumerable<Tournament> Upcoming => Data.Tournaments.Where(t => t.StartDate.Date >= DateTime.Today).OrderBy(t => t.StartDate);
    private IEnumerable<MatchFixture> NextMatches => Data.Fixtures.Where(f => f.Status != "Completed" && f.ScheduledAt >= DateTime.Now).OrderBy(f => f.ScheduledAt);
    private IEnumerable<TournamentRegistration> MyRegs => Data.Registrations.Where(r => r.UserId == User?.Id);
    private IEnumerable<Tournament> FilteredEvents => Data.Tournaments.Where(t => (string.IsNullOrWhiteSpace(search) || $"{t.Name} {t.Sport} {t.Venue}".Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)) && (sport == "" || t.Sport == sport) && (availability == "" || Store.IsOpen(t))).OrderBy(t => t.StartDate);
    private IEnumerable<MatchFixture> FilteredFixtures => Data.Fixtures.Where(f => (fixtureEvent == 0 || f.TournamentId == fixtureEvent) && (fixtureStatus == "" || f.Status == fixtureStatus)).OrderBy(f => f.ScheduledAt);
    private TournamentRegistration? CurrentReg => MyRegs.FirstOrDefault(r => r.TournamentId == selectedId);
    protected override async Task OnInitializedAsync() { await Store.InitializeAsync(); ready = true; }
    private void Go(string target) { page = target; notice = ""; warning = false; if (target == "login" || target == "register") { email = password = fullName = roll = department = ""; returnEvent = 0; } if (target == "profile" && User is not null) { fullName = User.FullName; roll = User.StudentId; department = User.Department; } }
    private void OpenEvent(int id) { selectedId = id; teamName = ""; Go("detail"); }
    private void LoginForEvent() { Go("login"); returnEvent = selectedId; }
    private void Message(string msg, bool error = false) { notice = msg; warning = error; }
    private async Task SaveMessage(string message) { await Store.SaveAsync(); Message(Store.StorageAvailable ? message : message + " Browser storage unavailable; changes are temporary.", !Store.StorageAvailable); }
    private void FillDemo(bool admin) { email = admin ? "admin@sportsphere.local" : "student@sportsphere.local"; password = admin ? "Admin123!" : "Student123!"; }
    private async Task LoginAsync() { var account = Data.Users.FirstOrDefault(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)); if (account is null || password != (account.Role == "Admin" ? "Admin123!" : "Student123!")) { Message("Demo email or password is incorrect.", true); return; } Data.ActiveUserId = account.Id; password = ""; if (returnEvent != 0) { var id = returnEvent; returnEvent = 0; OpenEvent(id); } else Go(account.Role == "Admin" ? "admin" : "dashboard"); await SaveMessage("Signed in to the local demonstration."); }
    private async Task CreateProfile() { if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || Data.Users.Any(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase))) { Message("Enter a name and an unused demo email.", true); return; } var u = new Profile { FullName=fullName.Trim(), Email=email.Trim(), StudentId=roll.Trim(), Department=department.Trim() }; Data.Users.Add(u); Data.ActiveUserId = u.Id; Go("dashboard"); await SaveMessage("Demo student profile created. Use Student123! to sign in again on this browser."); }
    private async Task Logout() { Data.ActiveUserId = null; Go("home"); await SaveMessage("Signed out."); }
    private async Task SaveProfile() { if (User is null || string.IsNullOrWhiteSpace(fullName)) return; User.FullName=fullName.Trim(); User.StudentId=roll.Trim(); User.Department=department.Trim(); await SaveMessage("Profile updated."); }
    private async Task RegisterEvent() { var t = Selected; if (User?.Role != "Student" || t is null || !Store.IsOpen(t) || CurrentReg is not null) { Message("Registration is not available.", true); return; } Data.Registrations.Add(new TournamentRegistration { Id=NextId(Data.Registrations.Select(r=>r.Id)), TournamentId=t.Id, UserId=User.Id, TeamName=teamName.Trim() }); await SaveMessage("Registration confirmed! See My registrations for details."); }
    private bool CanWithdraw(TournamentRegistration r) => Data.Tournaments.Any(t=>t.Id==r.TournamentId && DateTime.Today < t.StartDate.Date);
    private async Task Withdraw(TournamentRegistration r) { if (r.UserId != User?.Id || !CanWithdraw(r)) return; if (!await JS.InvokeAsync<bool>("confirm", "Withdraw this registration?")) return; Data.Registrations.Remove(r); await SaveMessage("Registration withdrawn."); }
    private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max()+1;
    private void EditEvent(Tournament? t) { if (!Admin) return; draft = t is null ? new() : new Tournament { Id=t.Id, Name=t.Name, Sport=t.Sport, Format=t.Format, Venue=t.Venue, StartDate=t.StartDate, RegistrationDeadline=t.RegistrationDeadline, Description=t.Description, MaxParticipants=t.MaxParticipants }; Go("edit"); }
    private async Task SaveEvent() { if (!Admin) return; if (string.IsNullOrWhiteSpace(draft.Name) || string.IsNullOrWhiteSpace(draft.Venue) || draft.RegistrationDeadline.Date > draft.StartDate.Date || draft.MaxParticipants < 2 || draft.MaxParticipants > 500 || draft.MaxParticipants < Store.Count(draft.Id)) { Message("Check the name, venue, deadline and participant limit (2–500; not below registrations).", true); return; } if (draft.Id == 0) { draft.Id=NextId(Data.Tournaments.Select(t=>t.Id)); Data.Tournaments.Add(draft); } else { var index=Data.Tournaments.FindIndex(t=>t.Id==draft.Id); if(index<0)return; Data.Tournaments[index]=draft; } Go("admin"); await SaveMessage("Tournament saved."); }
    private async Task DeleteEvent(Tournament t) { if (!Admin || !await JS.InvokeAsync<bool>("confirm", $"Delete {t.Name} and its registrations and fixtures?")) return; Data.Tournaments.Remove(t); Data.Registrations.RemoveAll(r=>r.TournamentId==t.Id); Data.Fixtures.RemoveAll(f=>f.TournamentId==t.Id); await SaveMessage("Tournament deleted."); }
    private void OpenParticipants(int id) { if(!Admin)return; selectedId=id; Go("participants"); }
    private void OpenFixtures(int id) { if(!Admin)return; selectedId=id; newFixture=new MatchFixture { TournamentId=id, ScheduledAt=(Selected?.StartDate ?? DateTime.Today).Date.AddHours(10) }; fixtureDraft=null; Go("managefixtures"); }
    private Profile? FindUser(string id) => Data.Users.FirstOrDefault(u=>u.Id==id);
    private async Task ToggleCheckIn(TournamentRegistration r) { if(!Admin)return; r.Status=r.Status=="Checked In" ? "Confirmed" : "Checked In"; await SaveMessage("Check-in updated."); }
    private async Task RemoveParticipant(TournamentRegistration r) { if(!Admin || !await JS.InvokeAsync<bool>("confirm", "Remove this participant?"))return; Data.Registrations.Remove(r); await SaveMessage("Participant removed."); }
    private Task PrintRoster() => JS.InvokeVoidAsync("print").AsTask();
    private bool ValidFixture(MatchFixture f) => !string.IsNullOrWhiteSpace(f.RoundName) && !string.IsNullOrWhiteSpace(f.ParticipantA) && !string.IsNullOrWhiteSpace(f.ParticipantB) && f.ScoreA is not < 0 && f.ScoreB is not < 0 && (f.Status != "Completed" || (f.ScoreA.HasValue && f.ScoreB.HasValue));
    private async Task AddFixture() { if(!Admin || Selected is null)return; if(!ValidFixture(newFixture)){Message("Enter round and participants; completed matches require both scores.",true);return;} newFixture.Id=NextId(Data.Fixtures.Select(f=>f.Id)); newFixture.TournamentId=selectedId; Data.Fixtures.Add(newFixture); newFixture=new MatchFixture { TournamentId=selectedId, ScheduledAt=Selected.StartDate.Date.AddHours(10) }; await SaveMessage("Fixture added."); }
    private void EditFixture(MatchFixture f) { if(!Admin)return; fixtureDraft=new MatchFixture { Id=f.Id,TournamentId=f.TournamentId,RoundName=f.RoundName,ParticipantA=f.ParticipantA,ParticipantB=f.ParticipantB,ScheduledAt=f.ScheduledAt,Venue=f.Venue,ScoreA=f.ScoreA,ScoreB=f.ScoreB,Status=f.Status }; }
    private async Task UpdateFixture() { if(!Admin || fixtureDraft is null)return; if(!ValidFixture(fixtureDraft)){Message("Complete the fixture details and use non-negative scores.",true);return;} var index=Data.Fixtures.FindIndex(f=>f.Id==fixtureDraft.Id); if(index<0)return; Data.Fixtures[index]=fixtureDraft; fixtureDraft=null; await SaveMessage("Fixture updated."); }
    private async Task DeleteFixture(MatchFixture f) { if(!Admin || !await JS.InvokeAsync<bool>("confirm", "Delete this match fixture?"))return; Data.Fixtures.Remove(f); if(fixtureDraft?.Id==f.Id) fixtureDraft=null; await SaveMessage("Fixture deleted."); }
    private async Task ResetDemo() { if(!Admin || !await JS.InvokeAsync<bool>("confirm", "Reset all local demonstration data?"))return; await Store.ResetAsync(); Go("home"); Message("Demo data reset."); }
    private Task SaveFixture() => fixtureDraft is null ? AddFixture() : UpdateFixture();
    private void CancelFixture() => fixtureDraft = null;
    private void ResetEvents() { search=sport=availability=""; }
    private void ResetFixtures() { fixtureEvent=0;fixtureStatus=""; }
}
