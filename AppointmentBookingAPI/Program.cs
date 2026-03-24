using AppointmentBookingAPI.Data;
using AppointmentBookingAPI.DTOs;
using AppointmentBookingAPI.Repositories.Interfaces;
using AppointmentBookingAPI.Repositories.Implementations;
using AppointmentBookingAPI.Services;
using AppointmentBookingAPI.Helpers;
using AppointmentBookingAPI.Middleware;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;

using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DbConnection>();


builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<ISlotRepository, SlotRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();


builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DoctorService>();
builder.Services.AddScoped<SlotService>();
builder.Services.AddScoped<AppointmentService>();

builder.Services.AddSingleton<JwtHelper>();

var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer <token>"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseMiddleware<ErrorMiddleware>();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();


app.MapPost("/api/auth/login", async (LoginDto dto, AuthService service) =>
{
    var token = await service.Login(dto);
    return Results.Ok(new { Token = token });
});


app.MapPost("/api/doctors",
    [Authorize(Roles = "Admin")]
async (DoctorDto dto, DoctorService service) =>
    {
        await service.AddDoctor(dto);
        return Results.Ok("Doctor added successfully");
    });


app.MapPost("/api/slots",
    [Authorize(Roles = "Admin")]
async (SlotDto dto, SlotService service) =>
    {
        await service.AddSlot(dto);
        return Results.Ok("Slot added successfully");
    });


app.MapGet("/api/doctor/schedule",
    [Authorize(Roles = "Doctor")]
async () =>
    {
        return Results.Ok("Doctor schedule API working");
    });


app.MapPost("/api/appointments",
    [Authorize(Roles = "User")]
async (AppointmentDto dto, AppointmentService service, HttpContext http) =>
    {
        var result = await service.BookAppointment(dto, http.User);
        return Results.Ok(result);
    });

app.Run();