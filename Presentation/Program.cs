using Microsoft.AspNetCore.DataProtection;
using Application.UseCases;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Interfaces.Settings;
using Infrastructure.Services;
using Presentation.Jobs;
using Presentation.Jobs.Service;
using Presentation.Settings;
#if !DEMO
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Quartz;
#endif

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
services.AddControllersWithViews(options =>
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
services.AddScoped<IJobService, JobService>();
services.AddScoped<ReminderRunner>();
services.AddScoped<INotificationService, NotificationService>();
services.AddScoped<IEmailFormatterService, EmailFormatterService>();
services.AddScoped<IEmailTemplateService, EmailTemplateService>();
services.AddScoped<ISmtpSettings, SmtpSettings>();
#if DEMO
builder.Logging.ClearProviders().AddConsole();
services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo("obj/demo/local-keys")).UseEphemeralDataProtectionProvider();
services.AddSingleton<IJobScheduleRepository, DemoSchedules>();
services.AddSingleton<IJobRunLogRepository, DemoRuns>();
services.AddScoped<IEmailService, PreviewMail>();
#else
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection or build with -p:Demo=true.");
services.AddDbContext<ApplicationDbContext>(db => db.UseSqlServer(connection));
services.AddScoped<IJobScheduleRepository, JobScheduleRepository>();
services.AddScoped<IJobRunLogRepository, JobRunLogRepository>();
services.AddScoped<IExecutionLogRepository, ExecutionLogRepository>();
services.AddScoped<IEmailService, EmailService>();
services.AddQuartz();
services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);
#endif

var app = builder.Build();
#if DEMO
if (args.Contains("--self-test"))
{
    await DemoCheck.RunAsync(app.Services);
    return;
}
#endif
#if !DEMO
await using (var scope = app.Services.CreateAsyncScope())
{
    var schedules = scope.ServiceProvider.GetRequiredService<IJobScheduleRepository>();
    var jobs = scope.ServiceProvider.GetRequiredService<IJobService>();
    foreach (var schedule in await schedules.GetActiveJobSchedulesAsync())
        await jobs.SyncAsync(schedule);
}
#endif
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
