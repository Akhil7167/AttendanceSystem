using System.Text;
using AttendanceSystem.Models;
namespace AttendanceSystem.Services;

public class ReportGenerator : IReportGenerator
{
    private readonly EmployeeService _employees;
    private readonly IAttendanceService _attendance;
    public ReportGenerator(EmployeeService e, IAttendanceService a) => (_employees, _attendance) = (e, a);

    // 'filter' is a delegate (Func<Employee,bool>) so callers choose which employees appear.
    public string BuildMonthlyReport(int year, int month, Func<Employee, bool>? filter = null)
    {
        filter ??= _ => true;
        var sb = new StringBuilder();
        sb.AppendLine($"MONTHLY ATTENDANCE REPORT - {new DateTime(year, month, 1):MMMM yyyy}");
        sb.AppendLine(new string('=', 78));
        sb.AppendLine($"{"ID",-5}{"Name",-20}{"Dept",-12}{"WorkDays",9}{"Present",9}{"Late",6}{"Leave",7}{"Absent",8}{"  %",6}");
        sb.AppendLine(new string('-', 78));

        var rows = _employees.All.Where(filter)
            .Select(e => (Emp: e, S: _attendance.GetSummary(e.Id, year, month)))
            .OrderByDescending(x => x.S.Present + x.S.Late);

        foreach (var (e, s) in rows)
        {
            double pct = s.WorkingDays == 0 ? 0 : 100.0 * (s.Present + s.Late) / s.WorkingDays;
            sb.AppendLine($"{e.Id,-5}{e.Name,-20}{e.Department,-12}{s.WorkingDays,9}{s.Present,9}{s.Late,6}{s.Leave,7}{s.Absent,8}{pct,5:F0}%");
        }
        return sb.ToString();
    }
}
