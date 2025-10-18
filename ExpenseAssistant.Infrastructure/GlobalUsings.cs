global using Serilog;
global using Microsoft.AspNetCore.Identity;
global using ExpenseAssistant.Domain.Interfaces.Repositories;
global using ExpenseAssistant.Domain.Interfaces.UnitOfWork;
global using ExpenseAssistant.Domain.Bases;
global using Microsoft.EntityFrameworkCore;
global using System.Linq.Expressions;
global using ExpenseAssistant.Domain.Entities;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using ExpenseAssistant.Application.DTOs.Requests;
global using ExpenseAssistant.Application.DTOs.Responses;
global using ExpenseAssistant.Application.Services;
global using Microsoft.Extensions.Options;
global using System.Security.Claims;
global using System.Text;
global using ExpenseAssistant.Domain.Options;
global using Microsoft.IdentityModel.Tokens;
global using System.IdentityModel.Tokens.Jwt;
global using System.Security.Cryptography;
global using ExpenseAssistant.Infrastructure.Persistence;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;



