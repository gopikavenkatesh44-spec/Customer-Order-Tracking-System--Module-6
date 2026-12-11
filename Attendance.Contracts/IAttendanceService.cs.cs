using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace Attendance.Contracts
{
    [ServiceContract]  // you can leave this, CoreWCF will understand it in ServiceHost
    public interface IAttendanceService
    {
        AttendanceRecordDto AddAttendance(AttendanceRecordDto record);
        AttendanceRecordDto UpdateAttendanceStatus(int attendanceId, DateTime? checkOutTime, string status, string remarks);
        List<AttendanceRecordDto> GetAttendanceRecords(DateTime? fromDate, DateTime? toDate, string employeeId, string status);
        AttendanceRecordDto GetOpenAttendanceForEmployee(string employeeId);
    }

    [DataContract]
    public class AttendanceRecordDto
    {
        [DataMember] public int AttendanceId { get; set; }
        [DataMember] public string EmployeeId { get; set; }
        [DataMember] public DateTime Date { get; set; }
        [DataMember] public DateTime? CheckInTime { get; set; }
        [DataMember] public DateTime? CheckOutTime { get; set; }
        [DataMember] public string Status { get; set; }
        [DataMember] public string Remarks { get; set; }
    }
}
