using System.Text.Json.Serialization;
namespace AttendanceSystem.Models;

public enum AttendanceStatus { Present, Late }
public enum LeaveType { Casual, Sick, Earned }
public enum LeaveStatus { Pending, Approved, Rejected }
public enum Role { Employee, Manager }

/// <summary>Abstract base class (abstraction + inheritance).</summary>
public abstract class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public abstract string Describe();            // polymorphic method
}

public class Employee : Person
{
    public string Department { get; set; } = "";
    public Role Role { get; set; } = Role.Employee;
    public Dictionary<LeaveType, int> LeaveBalance { get; set; } = new()
    {
        [LeaveType.Casual] = 12, [LeaveType.Sick] = 10, [LeaveType.Earned] = 15
    };
    public override string Describe() => $"#{Id} {Name} ({Department}, {Role})";
}

public class AttendanceRecord
{
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly CheckIn { get; set; }
    public TimeOnly? CheckOut { get; set; }
    public AttendanceStatus Status { get; set; }
    [JsonIgnore] public TimeSpan? Worked => CheckOut is null ? null : CheckOut.Value - CheckIn;
}

public class LeaveRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public LeaveType Type { get; set; }
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
    public int Days { get; set; }
    public string Reason { get; set; } = "";
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    public DateTime AppliedOn { get; set; } = DateTime.Now;
}

public record MonthlySummary(int WorkingDays, int Present, int Late, int Leave, int Absent);

public class AttendanceException : Exception
{
    public AttendanceException(string message) : base(message) { }
}
