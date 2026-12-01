namespace AttendanceSystem.Models;

public interface IRepository<T>
{
    List<T> LoadAll();
    void SaveAll(IEnumerable<T> items);
}

public interface IAttendanceService
{
    event AttendanceEventHandler? AttendanceMarked;
    AttendanceRecord CheckIn(int employeeId, DateTime at);
    AttendanceRecord CheckOut(int employeeId, DateTime at);
    IReadOnlyList<AttendanceRecord> GetRecords(int employeeId, int year, int month);
    MonthlySummary GetSummary(int employeeId, int year, int month);
}

public interface ILeaveService
{
    event LeaveEventHandler? LeaveApplied;
    event LeaveEventHandler? LeaveDecided;
    LeaveRequest Apply(int employeeId, LeaveType type, DateOnly from, DateOnly to, string reason);
    LeaveRequest ReviewNext(int managerId, bool approve);
    IReadOnlyCollection<LeaveRequest> PendingRequests { get; }
    IEnumerable<LeaveRequest> GetByEmployee(int employeeId);
    bool IsOnLeave(int employeeId, DateOnly date);
}

public interface IReportGenerator
{
    string BuildMonthlyReport(int year, int month, Func<Employee, bool>? filter = null);
}
