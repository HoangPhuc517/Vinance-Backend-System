global using System.Text.Json.Serialization;
global using System.ComponentModel.DataAnnotations;
global using ExpenseAssistant.Application.DTOs.Requests;
global using ExpenseAssistant.Application.DTOs.Responses;
global using ExpenseAssistant.Application.Commands.Account;
global using ExpenseAssistant.Application.Commands.Expense;
global using ExpenseAssistant.Application.Commands.DefaultCategory;
global using ExpenseAssistant.Application.Commands.PersonalCategory;
global using ExpenseAssistant.Application.Queries.DefaultCategorys;
global using ExpenseAssistant.Application.Queries.PersonalCategorys;
global using ExpenseAssistant.Application.Queries.Expense;
global using ExpenseAssistant.Application.Services;
global using ExpenseAssistant.Domain.Entities;
global using ExpenseAssistant.Domain.Enums.Account;
global using ExpenseAssistant.Domain.Enums.Category;
global using ExpenseAssistant.Domain.Stores;
global using ExpenseAssistant.Domain.Interfaces.UnitOfWork;
global using ExpenseAssistant.Domain.Bases;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Http;
global using MediatR;
global using MediatR.NotificationPublishers;
global using AutoMapper;


