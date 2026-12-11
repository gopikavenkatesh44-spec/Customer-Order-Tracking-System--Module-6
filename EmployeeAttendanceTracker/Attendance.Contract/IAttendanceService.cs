using System;
using System.Collections.Generic;
using CoreWCF; // for [ServiceContract] and [OperationContract]

namespace Attendance.Contracts
{
    // DTO: Attendance Record
    public class AttendanceRecord
    {
        public int AttendanceId { get; set; }
        public string EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
    }

    // WCF Service Contract
    [ServiceContract]
    public interface IAttendanceService
    {
        [OperationContract]
        void AddAttendanceRecord(AttendanceRecord record);

        [OperationContract]
        List<AttendanceRecord> GetAttendanceRecords();

        [OperationContract]
        void UpdateAttendanceRecord(AttendanceRecord record);

        [OperationContract]
        void DeleteAttendanceRecord(int attendanceId);
    }
}

