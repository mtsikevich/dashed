using Dashed;
using MakeITeasy.QuartzNetAdminUI;
using Microsoft.AspNetCore.Builder;
using Quartz;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddQuartz(q =>
{
    q.ScheduleJob<Consoler>(trigger =>
        trigger.WithSimpleSchedule(s => 
            s.WithIntervalInSeconds(10).RepeatForever()));
});
builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);
var app = builder.Build();
app.UseRouting();
app.MapQuartzNetAdminUI(options =>
{
    options.UIPath = "/quartzo";
});
app.Run();

public class Consoler: IJob
{
    public Task Execute(IJobExecutionContext context)
    {
        Console.WriteLine("Executing job at: " + DateTime.Now);
        return Task.CompletedTask;
    }
}