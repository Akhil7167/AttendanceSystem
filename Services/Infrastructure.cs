using System.Text.Json;
using AttendanceSystem.Models;
namespace AttendanceSystem.Services;

/// <summary>Generic repository storing a List&lt;T&gt; as a JSON file (our "database").</summary>
public class JsonRepository<T> : IRepository<T>
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };
    public JsonRepository(string path)
    {
        _path = path;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
    }
    public List<T> LoadAll() =>
        File.Exists(_path) ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_path), Opts) ?? new() : new();
    public void SaveAll(IEnumerable<T> items) =>
        File.WriteAllText(_path, JsonSerializer.Serialize(items, Opts));
}

/// <summary>Working-day rules: Sat/Sun off, plus a HashSet of public holidays.</summary>
public class WorkingCalendar
{
    public HashSet<DateOnly> Holidays { get; } = new();
    public TimeOnly LateAfter { get; set; } = new(9, 30);

    public bool IsWorkingDay(DateOnly d) =>
        d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday && !Holidays.Contains(d);

    public IEnumerable<DateOnly> WorkingDays(DateOnly from, DateOnly to)
    {
        for (var d = from; d <= to; d = d.AddDays(1))
            if (IsWorkingDay(d)) yield return d;
    }
}

/// <summary>Employee master data kept in a Dictionary for O(1) lookup.</summary>
public class EmployeeService
{
    private readonly Dictionary<int, Employee> _employees;
    private readonly IRepository<Employee> _repo;

    public EmployeeService(IRepository<Employee> repo)
    {
        _repo = repo;
        _employees = repo.LoadAll().ToDictionary(e => e.Id);
    }
    public IEnumerable<Employee> All => _employees.Values.OrderBy(e => e.Id);

    public Employee Add(string name, string dept, Role role)
    {
        int id = _employees.Count == 0 ? 101 : _employees.Keys.Max() + 1;
        var e = new Employee { Id = id, Name = name, Department = dept, Role = role };
        _employees[id] = e;
        Save();
        return e;
    }
    public Employee GetOrThrow(int id) =>
        _employees.TryGetValue(id, out var e) ? e : throw new AttendanceException($"Employee {id} not found.");
    public void Save() => _repo.SaveAll(_employees.Values);
}

/// <summary>Observer: subscribes to events of both services and keeps a notification log.</summary>
public class NotificationService
{
    public List<string> Log { get; } = new();

    public void Attach(IAttendanceService att, ILeaveService leave)
    {
        att.AttendanceMarked += OnAttendance;
        leave.LeaveApplied += (s, e) => Push($"LEAVE APPLIED   : {e.Employee.Name} - {e.Request.Type}, {e.Request.From:dd-MMM} to {e.Request.To:dd-MMM} ({e.Request.Days} day(s))");
        leave.LeaveDecided += (s, e) => Push($"LEAVE {e.Request.Status.ToString().ToUpper(),-9}: {e.Employee.Name} - request #{e.Request.Id}");
    }

    private void OnAttendance(object? sender, AttendanceEventArgs e)
    {
        string what = e.IsCheckOut ? $"checked out at {e.Record.CheckOut:HH\\:mm}"
                                   : $"checked in at {e.Record.CheckIn:HH\\:mm} [{e.Record.Status}]";
        Push($"ATTENDANCE     : {e.Employee.Name} {what} on {e.Record.Date:dd-MMM-yyyy}");
    }

    private void Push(string msg)
    {
        string line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
        Log.Add(line);
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  >> " + line);
        Console.ResetColor();
    }
}
