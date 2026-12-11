using Attendance.Contracts;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace Attendance.ServiceHost
{
    public class AttendanceService : IAttendanceService
    {
        // Your implementation here...
        public AttendanceRecordDto AddAttendance(AttendanceRecordDto record)
        {
            throw new NotImplementedException();
        }
        public AttendanceRecordDto UpdateAttendanceStatus(int attendanceId, DateTime? checkOutTime, string status, string remarks)
        {
            throw new NotImplementedException();
        }
        public List<AttendanceRecordDto> GetAttendanceRecords(DateTime? fromDate, DateTime? toDate, string employeeId, string status)
        {
            throw new NotImplementedException();
        }
        public AttendanceRecordDto GetOpenAttendanceForEmployee(string employeeId)
        {
            throw new NotImplementedException();
        }
    }
}
