using CoreWCF;
using CoreWCF.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace Attendance.ServiceHost
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseUrls("http://localhost:8000");
                    webBuilder.ConfigureServices(services =>
                    {
                        services.AddServiceModelServices();
                        services.AddServiceModelMetadata();
                    });
                    webBuilder.Configure(app =>
                    {
                        app.UseServiceModel(serviceBuilder =>
                        {
                            serviceBuilder.AddService<AttendanceService>();
                            serviceBuilder.AddServiceEndpoint<AttendanceService, IAttendanceService>(
                                new CoreWCF.BasicHttpBinding(), "/AttendanceService");
                        });

                        app.UseServiceModelMetadata();
                    });
                });
    }
}
