using AttendanceSystem.Models;
namespace AttendanceSystem.Services;

public class AttendanceService : IAttendanceService
{
    private readonly EmployeeService _employees;
    private readonly IRepository<AttendanceRecord> _repo;
    private readonly WorkingCalendar _calendar;
    private readonly LeaveChecker _isOnLeave;                 // delegate injected from LeaveService
    private readonly List<AttendanceRecord> _records;

    public event AttendanceEventHandler? AttendanceMarked;

    public AttendanceService(EmployeeService employees, IRepository<AttendanceRecord> repo,
                             WorkingCalendar calendar, LeaveChecker isOnLeave)
    {
        (_employees, _repo, _calendar, _isOnLeave) = (employees, repo, calendar, isOnLeave);
        _records = repo.LoadAll();
    }

    public AttendanceRecord CheckIn(int employeeId, DateTime at)
    {
        var emp = _employees.GetOrThrow(employeeId);
        var date = DateOnly.FromDateTime(at);
        if (!_calendar.IsWorkingDay(date)) throw new AttendanceException("That day is a weekend/holiday.");
        if (_isOnLeave(employeeId, date)) throw new AttendanceException("Employee is on approved leave that day.");
        if (_records.Any(r => r.EmployeeId == employeeId && r.Date == date))
            throw new AttendanceException("Already checked in for that day.");

        var time = TimeOnly.FromDateTime(at);
        var rec = new AttendanceRecord
        {
            EmployeeId = employeeId, Date = date, CheckIn = time,
            Status = time > _calendar.LateAfter ? AttendanceStatus.Late : AttendanceStatus.Present
        };
        _records.Add(rec);
        _repo.SaveAll(_records);
        AttendanceMarked?.Invoke(this, new AttendanceEventArgs(emp, rec));   // raise event
        return rec;
    }

    public AttendanceRecord CheckOut(int employeeId, DateTime at)
    {
        var emp = _employees.GetOrThrow(employeeId);
        var date = DateOnly.FromDateTime(at);
        var rec = _records.FirstOrDefault(r => r.EmployeeId == employeeId && r.Date == date)
                  ?? throw new AttendanceException("No check-in found for that day.");
        if (rec.CheckOut is not null) throw new AttendanceException("Already checked out.");
        var time = TimeOnly.FromDateTime(at);
        if (time <= rec.CheckIn) throw new AttendanceException("Check-out must be after check-in.");
        rec.CheckOut = time;
        _repo.SaveAll(_records);
        AttendanceMarked?.Invoke(this, new AttendanceEventArgs(emp, rec, isCheckOut: true));
        return rec;
    }

    public IReadOnlyList<AttendanceRecord> GetRecords(int employeeId, int year, int month) =>
        _records.Where(r => r.EmployeeId == employeeId && r.Date.Year == year && r.Date.Month == month)
                .OrderBy(r => r.Date).ToList();

    public MonthlySummary GetSummary(int employeeId, int year, int month)
    {
        var first = new DateOnly(year, month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (last > today) last = today;                       // don't count future days as absent
        if (last < first) return new MonthlySummary(0, 0, 0, 0, 0);

        var days = _calendar.WorkingDays(first, last).ToList();
        var recs = GetRecords(employeeId, year, month);
        int present = recs.Count(r => r.Status == AttendanceStatus.Present);
        int late = recs.Count(r => r.Status == AttendanceStatus.Late);
        int leave = days.Count(d => _isOnLeave(employeeId, d));
        int absent = Math.Max(0, days.Count - present - late - leave);
        return new MonthlySummary(days.Count, present, late, leave, absent);
    }
}
