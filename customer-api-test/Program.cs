
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Application.Implementations.Services;
using Application.Implementations.Services.Interfaces;
using Domain.Services.Interface;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Repositories
builder.Services.AddScoped<IClientRepository, ClientRepository>();
//Services
builder.Services.AddScoped<IClientAppService,ClientAppService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

//// ---------------------- Models/DTOs ----------------------
//public record Cliente
//{
//    public int Id { get; init; }
//    public string Nome { get; init; } = default!;
//    public string Email { get; init; } = default!;
//    public DateTime CriadoEm { get; init; } // UTC
//}

//public record ClienteCreate([Required] string? Nome, [Required][EmailAddress] string? Email);
//public record ClienteUpdate([Required] string? Nome, [Required][EmailAddress] string? Email);

