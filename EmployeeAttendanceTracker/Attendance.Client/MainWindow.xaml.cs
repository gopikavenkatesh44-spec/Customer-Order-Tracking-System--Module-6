using System;
using System.Windows;

namespace Attendance.Client
{
    public partial class MainWindow : Window
    {
        private readonly ServiceHelper serviceHelper;

        public MainWindow()
        {
            InitializeComponent();
            serviceHelper = new ServiceHelper();
            LoadAttendance();
        }

        private void LoadAttendance()
        {
            dgAttendance.ItemsSource = serviceHelper.GetAttendanceRecords(null, null, null, null);
        }

        private void btnCheckIn_Click(object sender, RoutedEventArgs e)
        {
            var record = new Attendance.Contracts.AttendanceRecordDto
            {
                EmployeeId = txtEmployeeId.Text,
                Date = DateTime.Now.Date,
                CheckInTime = DateTime.Now,
                Status = "Present"
            };
            serviceHelper.AddAttendance(record);
            LoadAttendance();
        }

        private void btnCheckOut_Click(object sender, RoutedEventArgs e)
        {
            var record = serviceHelper.GetOpenAttendanceForEmployee(txtEmployeeId.Text);
            if (record != null)
            {
                serviceHelper.UpdateAttendanceStatus(record.AttendanceId, DateTime.Now, "Out", "");
                LoadAttendance();
            }
            else
            {
                MessageBox.Show("No open attendanc found for this employee.");
}
        }
    }
}


