using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EmployeeAttendanceTracker
{
    public partial class MainWindow : Window
    {
        // Observable collection to hold employee records
        private ObservableCollection<EmployeeAttendance> attendanceList = new ObservableCollection<EmployeeAttendance>();

        public MainWindow()
        {
            InitializeComponent();
            dgAttendance.ItemsSource = attendanceList;
        }

        // Class for employee data
        public class EmployeeAttendance
        {
            public string Name { get; set; }
            public string CheckIn { get; set; }
            public string CheckOut { get; set; }
            public string TotalHours { get; set; }
            public bool Attended { get; set; }
        }

        // ADD new record
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
            {
                MessageBox.Show("Please enter Employee Name.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            attendanceList.Add(new EmployeeAttendance()
            {
                Name = txtEmployeeName.Text,
                CheckIn = txtCheckIn.Text,
                CheckOut = txtCheckOut.Text,
                TotalHours = txtTotalHours.Text,
                Attended = chkAttended.IsChecked == true
            });

            ClearFields();
        }

        // UPDATE selected record
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (dgAttendance.SelectedItem is EmployeeAttendance selected)
            {
                selected.Name = txtEmployeeName.Text;
                selected.CheckIn = txtCheckIn.Text;
                selected.CheckOut = txtCheckOut.Text;
                selected.TotalHours = txtTotalHours.Text;
                selected.Attended = chkAttended.IsChecked == true;
                dgAttendance.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Please select a record to update.", "Update Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // DELETE selected record
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgAttendance.SelectedItem is EmployeeAttendance selected)
            {
                attendanceList.Remove(selected);
            }
            else
            {
                MessageBox.Show("Please select a record to delete.", "Delete Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // FILTER employees by name
        private void txtFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = txtFilter.Text.ToLower();
            if (string.IsNullOrEmpty(filter))
            {
                dgAttendance.ItemsSource = attendanceList;
            }
            else
            {
                dgAttendance.ItemsSource = attendanceList
                    .Where(emp => emp.Name != null && emp.Name.ToLower().Contains(filter))
                    .ToList();
            }
        }

        // SAVE all (dummy function for now)
        private void btnSaveAll_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("All attendance records saved successfully!", "Save Complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Helper: clear text fields after Add
        private void ClearFields()
        {
            txtEmployeeName.Clear();
            txtCheckIn.Clear();
            txtCheckOut.Clear();
            txtTotalHours.Clear();
            chkAttended.IsChecked = false;
        }
    }
}