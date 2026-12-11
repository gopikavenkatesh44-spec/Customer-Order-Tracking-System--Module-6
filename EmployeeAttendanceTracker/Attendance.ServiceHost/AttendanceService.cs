using Attendance.Contracts; // Your Contracts project reference
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Attendance.ServiceHost
{
    public class AttendanceService : IAttendanceService
    {
        private readonly string _connectionString;

        public AttendanceService()
        {
            // Reads your connection string from App.config
            _connectionString = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
        }

        public List<AttendanceRecordDTO> GetAttendanceRecords()
        {
            var records = new List<AttendanceRecordDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT AttendanceId, EmployeeId, Date, CheckInTime, CheckOutTime, Status, Remarks FROM AttendanceRecords",
                    conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new AttendanceRecordDTO
                        {
                            AttendanceId = (int)reader["AttendanceId"],
                            EmployeeId = reader["EmployeeId"].ToString(),
                            Date = (DateTime)reader["Date"],
                            CheckInTime = reader["CheckInTime"] as DateTime?,
                            CheckOutTime = reader["CheckOutTime"] as DateTime?,
                            Status = reader["Status"].ToString(),
                            Remarks = reader["Remarks"].ToString()
                        });
                    }
                }
            }

            return records;
        }

        public void AddAttendanceRecord(AttendanceRecordDTO record)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO AttendanceRecords (EmployeeId, Date, CheckInTime, CheckOutTime, Status, Remarks) " +
                    "VALUES (@EmployeeId, @Date, @CheckInTime, @CheckOutTime, @Status, @Remarks)",
                    conn);

                cmd.Parameters.AddWithValue("@EmployeeId", record.EmployeeId);
                cmd.Parameters.AddWithValue("@Date", record.Date);
                cmd.Parameters.AddWithValue("@CheckInTime", (object?)record.CheckInTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CheckOutTime", (object?)record.CheckOutTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", record.Status);
                cmd.Parameters.AddWithValue("@Remarks", (object?)record.Remarks ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
using Attendance.Contracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Attendance.ServiceHost1
{
    public class AttendanceService : IAttendanceService
    {
        private readonly string _connectionString;

        public AttendanceService()
        {
            // Read connection string from App.config
            _connectionString = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
        }

        public AttendanceRecordDto AddAttendance(AttendanceRecordDto record)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO AttendanceRecords (EmployeeId, Date, CheckInTime, Status, Remarks)
                                 VALUES (@EmployeeId, @Date, @CheckInTime, @Status, @Remarks);
                                 SELECT SCOPE_IDENTITY();";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", record.EmployeeId);
                    cmd.Parameters.AddWithValue("@Date", record.Date);
                    cmd.Parameters.AddWithValue("@CheckInTime", (object)record.CheckInTime ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", record.Status);
                    cmd.Parameters.AddWithValue("@Remarks", record.Remarks ?? (object)DBNull.Value);

                    record.AttendanceId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return record;
        }

        public AttendanceRecordDto UpdateAttendanceStatus(int attendanceId, DateTime? checkOutTime, string status, string remarks)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE AttendanceRecords
                                 SET CheckOutTime = @CheckOutTime,
                                     Status = @Status,
                                     Remarks = @Remarks
                                 WHERE AttendanceId = @AttendanceId";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CheckOutTime", (object)checkOutTime ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Remarks", remarks ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@AttendanceId", attendanceId);

                    cmd.ExecuteNonQuery();
                }
            }

            return new AttendanceRecordDto
            {
                AttendanceId = attendanceId,
                CheckOutTime = checkOutTime,
                Status = status,
                Remarks = remarks
            };
        }

        public List<AttendanceRecordDto> GetAttendanceRecords(DateTime? fromDate, DateTime? toDate, string employeeId, string status)
        {
            var records = new List<AttendanceRecordDto>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM AttendanceRecords WHERE 1=1";

                if (fromDate.HasValue) query += " AND Date >= @FromDate";
                if (toDate.HasValue) query += " AND Date <= @ToDate";
                if (!string.IsNullOrEmpty(employeeId)) query += " AND EmployeeId = @EmployeeId";
                if (!string.IsNullOrEmpty(status)) query += " AND Status = @Status";

                using (var cmd = new SqlCommand(query, conn))
                {
                    if (fromDate.HasValue) cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
                    if (toDate.HasValue) cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
                    if (!string.IsNullOrEmpty(employeeId)) cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    if (!string.IsNullOrEmpty(status)) cmd.Parameters.AddWithValue("@Status", status);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new AttendanceRecordDto
                            {
                                AttendanceId = Convert.ToInt32(reader["AttendanceId"]),
                                EmployeeId = reader["EmployeeId"].ToString(),
                                Date = Convert.ToDateTime(reader["Date"]),
                                CheckInTime = reader["CheckInTime"] as DateTime?,
                                CheckOutTime = reader["CheckOutTime"] as DateTime?,
                                Status = reader["Status"].ToString(),
                                Remarks = reader["Remarks"]?.ToString()
                            });
                        }
                    }
                }
            }

            return records;
        }

        public AttendanceRecordDto GetOpenAttendanceForEmployee(string employeeId)
        {
            AttendanceRecordDto record = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT TOP 1 * FROM AttendanceRecords
                                 WHERE EmployeeId = @EmployeeId AND Status = 'Present' AND CheckOutTime IS NULL
                                 ORDER BY Date DESC";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            record = new AttendanceRecordDto
                            {
                                AttendanceId = Convert.ToInt32(reader["AttendanceId"]),
                                EmployeeId = reader["EmployeeId"].ToString(),
                                Date = Convert.ToDateTime(reader["Date"]),
                                CheckInTime = reader["CheckInTime"] as DateTime?,
                                CheckOutTime = reader["CheckOutTime"] as DateTime?,
                                Status = reader["Status"].ToString(),
                                Remarks = reader["Remarks"]?.ToString()
                            };
                        }
                    }
                }
            }

            return record;
        }
    }
}