using Attendance.Contracts;
using CoreWCF;
using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace Attendance.Client
{
    public class ServiceHelper
    {
        private readonly IAttendanceService _client;

        public ServiceHelper()
        {
            var binding = new BasicHttpBinding();
            var endpoint = new EndpointAddress("http://localhost:8000/AttendanceService");
            var factory = new ChannelFactory<IAttendanceService>(binding, endpoint);
            _client = factory.CreateChannel();
        }

        public AttendanceRecordDto AddAttendance(AttendanceRecordDto record) => _client.AddAttendance(record);
        public AttendanceRecordDto UpdateAttendanceStatus(int id, DateTime? checkout, string status, string remarks) =>
            _client.UpdateAttendanceStatus(id, checkout, status, remarks);
        public List<AttendanceRecordDto> GetAttendanceRecords(DateTime? from, DateTime? to, string empId, string status) =>
            new List<AttendanceRecordDto>(_client.GetAttendanceRecords(from, to, empId, status));
        public AttendanceRecordDto GetOpenAttendanceForEmployee(string empId) =>
            _client.GetOpenAttendanceForEmployee(empId);
    }
}


