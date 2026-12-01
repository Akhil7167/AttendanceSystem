using AttendanceSystem.Models;
namespace AttendanceSystem.Services;

public class LeaveService : ILeaveService
{
    private readonly EmployeeService _employees;
    private readonly IRepository<LeaveRequest> _repo;
    private readonly WorkingCalendar _calendar;
    private readonly List<LeaveRequest> _all;                 // full history
    private readonly Queue<LeaveRequest> _pending;            // FIFO review queue

    public event LeaveEventHandler? LeaveApplied;
    public event LeaveEventHandler? LeaveDecided;

    public LeaveService(EmployeeService employees, IRepository<LeaveRequest> repo, WorkingCalendar calendar)
    {
        (_employees, _repo, _calendar) = (employees, repo, calendar);
        _all = repo.LoadAll();
        _pending = new Queue<LeaveRequest>(_all.Where(r => r.Status == LeaveStatus.Pending).OrderBy(r => r.Id));
    }

    public IReadOnlyCollection<LeaveRequest> PendingRequests => _pending;

    public LeaveRequest Apply(int employeeId, LeaveType type, DateOnly from, DateOnly to, string reason)
    {
        var emp = _employees.GetOrThrow(employeeId);
        if (to < from) throw new AttendanceException("End date is before start date.");
        int days = _calendar.WorkingDays(from, to).Count();
        if (days == 0) throw new AttendanceException("Selected dates contain no working days.");
        if (emp.LeaveBalance[type] < days)
            throw new AttendanceException($"Insufficient {type} balance ({emp.LeaveBalance[type]} left, {days} requested).");
        bool overlap = _all.Any(r => r.EmployeeId == employeeId && r.Status != LeaveStatus.Rejected
                                     && from <= r.To && to >= r.From);
        if (overlap) throw new AttendanceException("Overlaps with an existing leave request.");

        var req = new LeaveRequest
        {
            Id = _all.Count == 0 ? 1 : _all.Max(r => r.Id) + 1,
            EmployeeId = employeeId, Type = type, From = from, To = to, Days = days, Reason = reason
        };
        _all.Add(req);
        _pending.Enqueue(req);
        _repo.SaveAll(_all);
        LeaveApplied?.Invoke(this, new LeaveEventArgs(emp, req));
        return req;
    }

    public LeaveRequest ReviewNext(int managerId, bool approve)
    {
        var mgr = _employees.GetOrThrow(managerId);
        if (mgr.Role != Role.Manager) throw new AttendanceException("Only a manager can review leave.");
        if (_pending.Count == 0) throw new AttendanceException("No pending requests.");

        var req = _pending.Peek();
        var emp = _employees.GetOrThrow(req.EmployeeId);
        if (approve)
        {
            if (emp.LeaveBalance[req.Type] < req.Days) throw new AttendanceException("Balance no longer sufficient.");
            emp.LeaveBalance[req.Type] -= req.Days;
            _employees.Save();
        }
        _pending.Dequeue();
        req.Status = approve ? LeaveStatus.Approved : LeaveStatus.Rejected;
        _repo.SaveAll(_all);
        LeaveDecided?.Invoke(this, new LeaveEventArgs(emp, req));
        return req;
    }

    public IEnumerable<LeaveRequest> GetByEmployee(int employeeId) =>
        _all.Where(r => r.EmployeeId == employeeId).OrderByDescending(r => r.Id);

    public bool IsOnLeave(int employeeId, DateOnly date) =>
        _all.Any(r => r.EmployeeId == employeeId && r.Status == LeaveStatus.Approved
                      && date >= r.From && date <= r.To);
}
