using System;
using System.ServiceModel;
using Attendance.Contracts;

namespace Attendance.ServiceHost
{
    class Program
    {
        static void Main(string[] args)
        {
            using (ServiceHost host = new ServiceHost(typeof(AttendanceService)))
            {
                host.Open();
                Console.WriteLine("Attendance Service is running at http://localhost:8000/AttendanceService");
                Console.WriteLine("Press ENTER to stop...");
                Console.ReadLine();
                host.Close();
            }
        }
    }
}
