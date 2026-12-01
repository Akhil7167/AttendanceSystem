namespace AttendanceSystem.Models;

// ---- Event argument classes ----
public class AttendanceEventArgs : EventArgs
{
    public Employee Employee { get; }
    public AttendanceRecord Record { get; }
    public bool IsCheckOut { get; }
    public AttendanceEventArgs(Employee e, AttendanceRecord r, bool isCheckOut = false)
        => (Employee, Record, IsCheckOut) = (e, r, isCheckOut);
}

public class LeaveEventArgs : EventArgs
{
    public Employee Employee { get; }
    public LeaveRequest Request { get; }
    public LeaveEventArgs(Employee e, LeaveRequest r) => (Employee, Request) = (e, r);
}

// ---- Delegates ----
public delegate void AttendanceEventHandler(object? sender, AttendanceEventArgs e);
public delegate void LeaveEventHandler(object? sender, LeaveEventArgs e);
/// <summary>Lets AttendanceService ask "is this employee on approved leave?" without knowing LeaveService.</summary>
public delegate bool LeaveChecker(int employeeId, DateOnly date);
