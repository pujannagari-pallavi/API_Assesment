using Microsoft.EntityFrameworkCore;
using API_Assesment.Services;
using API_Assesment.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();



// Database context
builder.Services.AddDbContext<API_Assesment.Data.AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register services with interfaces
builder.Services.AddScoped<IEvent, EventService>();
builder.Services.AddScoped<IParticipants, ParticipantService>();
builder.Services.AddScoped<ISessions, SessionService>();
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        options.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
    });



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseAuthentication();

app.MapControllers();

app.Run();
