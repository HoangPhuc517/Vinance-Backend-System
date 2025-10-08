global using MediatR;
global using Microsoft.EntityFrameworkCore;
global using System.ComponentModel.DataAnnotations;
global using ExpenseAssistant.Application.DTOs.Requests;
global using ExpenseAssistant.Application.DTOs.Responses;
global using ExpenseAssistant.Application.Commands.Account;
global using ExpenseAssistant.Application.Services;
global using ExpenseAssistant.Domain.Entities;
global using ExpenseAssistant.Domain.Enums.Account;
global using ExpenseAssistant.Domain.Stores;
global using Microsoft.AspNetCore.Identity;
global using MediatR.NotificationPublishers;
global using Microsoft.Extensions.DependencyInjection;
global using System.Text.Json.Serialization;
 