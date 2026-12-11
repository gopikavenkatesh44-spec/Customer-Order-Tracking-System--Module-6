using System;

namespace Attendance.Contracts
{
    public class AttendanceRecordDto
    {
        public int AttendanceId { get; set; }
        public string EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
    }
}
