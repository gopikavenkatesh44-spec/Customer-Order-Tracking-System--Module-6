using System;
using System.Collections.Generic;
using System.Windows;
using Attendance.Contracts;

namespace Attendance.Client
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadMockAttendance();

            btnCheckIn.Click += (s, e) => MessageBox.Show("Check In clicked!");
            btnCheckOut.Click += (s, e) => MessageBox.Show("Check Out clicked!");
        }

        private void LoadMockAttendance()
        {
            var mockData = new List<AttendanceRecordDto>
            {
                new AttendanceRecordDto { AttendanceId=1, EmployeeId="EMP001", Date=DateTime.Today, CheckInTime=DateTime.Now.AddHours(-8), CheckOutTime=null, Status="Present", Remarks="" },
                new AttendanceRecordDto { AttendanceId=2, EmployeeId="EMP002", Date=DateTime.Today, CheckInTime=DateTime.Now.AddHours(-9), CheckOutTime=DateTime.Now.AddHours(-1), Status="Completed", Remarks="On time" }
            };

            dgAttendance.ItemsSource = mockData;
        }
    }
}
