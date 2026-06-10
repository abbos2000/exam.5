
using exam._5.Interface;
using exam._5.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<AppDbContext>();
builder.Services.AddScoped<IPatientServices, PatientServices>();
builder.Services.AddScoped<IDoctorServices, DoctorServices>();

builder.Services.AddScoped<IRoomServices, RoomServices>();

builder.Services.AddScoped<IScheduleSlotServices, ScheduleSlotServices>();

builder.Services.AddScoped<IApointmentServices, AppointmentServices>();

builder.Services.AddScoped<IQueueEventServices, QueueEventServices>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();