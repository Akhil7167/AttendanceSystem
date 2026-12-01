using AttendanceSystem.Models;
using AttendanceSystem.Services;

// ---------- Composition root ----------
string data = Path.Combine(Directory.GetCurrentDirectory(), "Data");
var calendar = new WorkingCalendar();
foreach (var h in new[] { "2026-01-26", "2026-08-15", "2026-10-02", "2026-12-25" })
    calendar.Holidays.Add(DateOnly.Parse(h));

var employees = new EmployeeService(new JsonRepository<Employee>(Path.Combine(data, "employees.json")));
var leave = new LeaveService(employees, new JsonRepository<LeaveRequest>(Path.Combine(data, "leaves.json")), calendar);
var attendance = new AttendanceService(employees, new JsonRepository<AttendanceRecord>(Path.Combine(data, "attendance.json")),
                                       calendar, leave.IsOnLeave);           // method group -> LeaveChecker delegate
var reports = new ReportGenerator(employees, attendance);
var notifier = new NotificationService();
notifier.Attach(attendance, leave);

if (!employees.All.Any())                                                    // seed demo data
{
    employees.Add("Anita Sharma", "HR", Role.Manager);
    employees.Add("Rahul Verma", "IT", Role.Employee);
    employees.Add("Priya Singh", "IT", Role.Employee);
}

// ---------- Menu loop ----------
while (true)
{
    Console.WriteLine("\n===== EMPLOYEE ATTENDANCE & LEAVE MANAGEMENT =====");
    Console.WriteLine("1. List employees        5. Review next pending leave (manager)");
    Console.WriteLine("2. Add employee          6. Monthly report");
    Console.WriteLine("3. Check-in / Check-out  7. My records & leave balance");
    Console.WriteLine("4. Apply for leave       8. Notification log");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine()?.Trim();
    if (choice == "0") break;

    try
    {
        switch (choice)
        {
            case "1":
                foreach (var e in employees.All) Console.WriteLine("  " + e.Describe());
                break;
            case "2":
                var emp = employees.Add(Ask("Name: "), Ask("Department: "), AskEnum<Role>("Role"));
                Console.WriteLine("Added " + emp.Describe());
                break;
            case "3":
                int id = AskInt("Employee ID: ");
                bool isOut = Ask("(I)n or (O)ut: ").StartsWith("o", StringComparison.OrdinalIgnoreCase);
                var at = AskDateTime();
                if (isOut) attendance.CheckOut(id, at); else attendance.CheckIn(id, at);
                break;
            case "4":
                int eid = AskInt("Employee ID: ");
                var type = AskEnum<LeaveType>("Leave type");
                var req = leave.Apply(eid, type, AskDate("From (yyyy-MM-dd): "), AskDate("To   (yyyy-MM-dd): "), Ask("Reason: "));
                Console.WriteLine($"Request #{req.Id} submitted for {req.Days} working day(s).");
                break;
            case "5":
                if (leave.PendingRequests.Count == 0) { Console.WriteLine("No pending requests."); break; }
                var next = leave.PendingRequests.First();
                Console.WriteLine($"Next: #{next.Id} emp {next.EmployeeId} {next.Type} {next.From}..{next.To} '{next.Reason}'");
                int mgr = AskInt("Manager ID: ");
                bool ok = Ask("Approve? (y/n): ").StartsWith("y", StringComparison.OrdinalIgnoreCase);
                leave.ReviewNext(mgr, ok);
                break;
            case "6":
                int y = AskInt("Year: "), m = AskInt("Month (1-12): ");
                Console.WriteLine(reports.BuildMonthlyReport(y, m));
                break;
            case "7":
                var me = employees.GetOrThrow(AskInt("Employee ID: "));
                Console.WriteLine(me.Describe());
                foreach (var kv in me.LeaveBalance) Console.WriteLine($"  {kv.Key,-7} balance: {kv.Value}");
                foreach (var r in attendance.GetRecords(me.Id, DateTime.Today.Year, DateTime.Today.Month))
                    Console.WriteLine($"  {r.Date:ddd dd-MMM}  in {r.CheckIn:HH\\:mm}  out {(r.CheckOut?.ToString("HH\\:mm") ?? "--:--")}  {r.Status}");
                foreach (var l in leave.GetByEmployee(me.Id))
                    Console.WriteLine($"  Leave #{l.Id} {l.Type} {l.From:dd-MMM}..{l.To:dd-MMM} -> {l.Status}");
                break;
            case "8":
                notifier.Log.ForEach(Console.WriteLine);
                if (notifier.Log.Count == 0) Console.WriteLine("(empty)");
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (AttendanceException ex) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Error: " + ex.Message); Console.ResetColor(); }
    catch (FormatException) { Console.WriteLine("Error: invalid input format."); }
}

// ---------- Input helpers ----------
static string Ask(string prompt) { Console.Write(prompt); return Console.ReadLine()?.Trim() ?? ""; }
static int AskInt(string prompt) => int.TryParse(Ask(prompt), out var v) ? v : throw new FormatException();
static DateOnly AskDate(string prompt) => DateOnly.Parse(Ask(prompt));
static DateTime AskDateTime()
{
    string s = Ask("Date & time 'yyyy-MM-dd HH:mm' (blank = now): ");
    return s == "" ? DateTime.Now : DateTime.Parse(s);
}
static T AskEnum<T>(string label) where T : struct, Enum
{
    Console.WriteLine($"{label}: {string.Join(" / ", Enum.GetNames<T>())}");
    return Enum.TryParse<T>(Ask("> "), true, out var v) ? v : throw new FormatException();
}
