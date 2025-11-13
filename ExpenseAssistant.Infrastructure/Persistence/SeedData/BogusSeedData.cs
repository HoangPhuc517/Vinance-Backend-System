using Bogus;
using ExpenseAssistant.Domain.Entities;
using ExpenseAssistant.Domain.Enums.Budget;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Nodes;

namespace ExpenseAssistant.Infrastructure.Persistence.SeedData
{
    public static class BogusSeedData
    {
        private static DateTimeOffset ToUtc(DateTime dateTime)
        {
            var utc = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
            return new DateTimeOffset(utc);
        }

        private static DateTimeOffset? ToUtcNullable(DateTime? dateTime)
        {
            return dateTime.HasValue ? ToUtc(dateTime.Value) : null;
        }

        private static bool TableExists(DatabaseContext context, string tableName)
        {
            try
            {
                // Simple approach: try to access the table and catch exception if it doesn't exist
                var sql = $"SELECT 1 FROM \"{tableName}\" LIMIT 1";
                context.Database.ExecuteSqlRaw(sql);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void SeedAllBogusEntities(DatabaseContext context)
        {
            SeedCurrencies(context);
            SeedSystemConfigs(context);
            SeedAdvertises(context);
            SeedSubscriptions(context);
            SeedSavingTypes(context);
            SeedReportTypes(context);
            SeedMemberships(context);
            SeedPersonalCategories(context);
            SeedSavingGoals(context); 
            SeedBudgets(context);
            SeedTransactions(context);
            SeedEvents(context);
            SeedReports(context);
            SeedBlogs(context);
            SeedInvoices(context);
        }

        private static void SeedCurrencies(DatabaseContext context)
        {
            if (TableExists(context, "Currencies") && !context.Currencies.Any())
            {
                var currencyNames = new[]
                {
                    "VND", "USD", "EUR", "JPY", "GBP", "AUD", "CAD", "CHF", "CNY", "KRW"
                };

                var currencies = new List<Currency>();
                for (int i = 0; i < currencyNames.Length; i++)
                {
                    var faker = new Faker();
                    currencies.Add(new Currency
                    {
                        Id = Guid.NewGuid(),
                        Name = currencyNames[i],
                        ExchangeRate = faker.Random.Decimal(0.01m, 500.0m),
                        IsActive = faker.Random.Bool(0.8f),
                        CreatedBy = "System",
                        CreatedTime = ToUtc(faker.Date.Past(2)),
                        LastUpdatedTime = ToUtc(faker.Date.Recent(30)),
                        LastUpdatedBy = "System"
                    });
                }

                context.Currencies.AddRange(currencies);
                context.SaveChanges();
            }
        }

        //private static void SeedSystemConfigs(DatabaseContext context)
        //{
        //    if (TableExists(context, "SystemConfigurations") && !context.SystemConfigs.Any())
        //    {
        //        var configData = new[]
        //        {
        //            new { Key = "app_version", Value = "1.0.0", ValueType = "string", Category = "app" },
        //            new { Key = "maintenance_mode", Value = "false", ValueType = "boolean", Category = "app" },
        //            new { Key = "max_file_size", Value = "10485760", ValueType = "number", Category = "security" },
        //            new { Key = "email_smtp_host", Value = "smtp.gmail.com", ValueType = "email", Category = "email" },
        //            new { Key = "payment_gateway_url", Value = "https://payment.example.com", ValueType = "url", Category = "payment" },
        //            new { Key = "backup_retention_days", Value = "30", ValueType = "number", Category = "backup" },
        //            new { Key = "session_timeout", Value = "3600", ValueType = "number", Category = "session" },
        //            new { Key = "max_login_attempts", Value = "5", ValueType = "number", Category = "security" },
        //            new { Key = "password_min_length", Value = "8", ValueType = "number", Category = "security" },
        //            new { Key = "api_rate_limit", Value = "1000", ValueType = "number", Category = "api" }
        //        };

        //        var faker = new Faker();
        //        var systemConfigs = configData.Select(config => new SystemConfig
        //        {
        //            Id = Guid.NewGuid(),
        //            Key = config.Key,
        //            Value = config.Value,
        //            ValueType = config.ValueType,
        //            Category = config.Category,
        //            Description = faker.Lorem.Sentence(),
        //            CreatedBy = "System",
        //            CreatedTime = ToUtc(faker.Date.Past(2)),
        //            LastUpdatedTime = ToUtc(faker.Date.Recent(30)),
        //            LastUpdatedBy = "System"
        //        }).ToList();

        //        context.SystemConfigs.AddRange(systemConfigs);
        //        context.SaveChanges();
        //    }
        //}
        private static void SeedSystemConfigs(DatabaseContext context)
        {
            if (TableExists(context, "SystemConfigurations") && !context.SystemConfigs.Any())
            {
                var configData = new[]
                {
            new
            {
                Key = "LockoutEnabled",
                Value = "true",
                ValueType = "bool",
                Category = "Security",
                Description = "Bật khóa tài khoản"
            },
            new
            {
                Key = "MaxFailedAttempts",
                Value = "5",
                ValueType = "int",
                Category = "Security",
                Description = "Số lần nhập sai tối đa"
            },
            new
            {
                Key = "LockoutMinutes",
                Value = "5",
                ValueType = "int",
                Category = "Security",
                Description = "Thời gian khóa tài khoản (phút)"
            },
            new
            {
                Key = "SystemMaintenanceMode",
                Value = "false",
                ValueType = "bool",
                Category = "System",
                Description = "Chế độ bảo trì"
            }
        };

                var faker = new Faker();
                var systemConfigs = configData.Select(config => new SystemConfig
                {
                    Id = Guid.NewGuid(),
                    Key = config.Key,
                    Value = config.Value,
                    ValueType = config.ValueType,
                    Category = config.Category,
                    Description = config.Description,
                    CreatedBy = "System",
                    CreatedTime = ToUtc(faker.Date.Past(1)),
                    LastUpdatedTime = DateTimeOffset.UtcNow,
                    LastUpdatedBy = "System"
                }).ToList();

                context.SystemConfigs.AddRange(systemConfigs);
                context.SaveChanges();
            }
        }


        private static void SeedAdvertises(DatabaseContext context)
        {
            if (TableExists(context, "Advertises") && !context.Advertises.Any())
            {
                var advertiseFaker = new Faker<Advertise>()
                    .RuleFor(a => a.Id, f => Guid.NewGuid())
                    .RuleFor(a => a.Title, f => f.Lorem.Sentence(4))
                    .RuleFor(a => a.Description, f => f.Lorem.Paragraph())
                    .RuleFor(a => a.ImageUrl, f => f.Image.PicsumUrl())
                    .RuleFor(a => a.RedirectUrl, f => f.Internet.Url())
                    .RuleFor(a => a.StartDate, f => ToUtc(f.Date.Past(1)))
                    .RuleFor(a => a.EndDate, f => ToUtc(f.Date.Future(1)))
                    .RuleFor(a => a.Status, f => f.PickRandom(new[] { "Active", "NotStarted", "Stopped" }))
                    .RuleFor(a => a.ClickCount, f => f.Random.Int(0, 1000))
                    .RuleFor(a => a.CreatedBy, "System")
                    .RuleFor(a => a.CreatedTime, f => ToUtc(f.Date.Past(1)))
                    .RuleFor(a => a.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                    .RuleFor(a => a.LastUpdatedBy, "System");

                var advertises = advertiseFaker.Generate(5);
                context.Advertises.AddRange(advertises);
                context.SaveChanges();
            }
        }

        private static void SeedSubscriptions(DatabaseContext context)
        {
            if (TableExists(context, "Subscriptions") && !context.Subscriptions.Any())
            {
                var subscriptionFaker = new Faker<Subscription>()
                    .RuleFor(s => s.Id, f => Guid.NewGuid())
                    .RuleFor(s => s.Name, f => f.PickRandom(new[]
                    {
                        "Gói Basic", "Gói Premium", "Gói Pro", "Gói Enterprise"
                    }))
                    .RuleFor(s => s.Price, f => f.PickRandom(new decimal[] { 0, 99000, 199000, 299000, 499000 }))
                    .RuleFor(s => s.DurationInDays, f => f.PickRandom(new[] { 0, 30, 90, 365 }))
                    .RuleFor(s => s.Description, f => f.Lorem.Sentence())
                    .RuleFor(s => s.IsActive, f => f.Random.Bool(0.8f))
                    .RuleFor(s => s.CreatedBy, "System")
                    .RuleFor(s => s.CreatedTime, f => ToUtc(f.Date.Past(2)))
                    .RuleFor(s => s.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                    .RuleFor(s => s.LastUpdatedBy, "System")
                    .RuleFor(s => s.DeletedTime, (f, s) => s.IsActive ? null : ToUtc(f.Date.Recent(10)))
                    .RuleFor(s => s.DeletedBy, (f, s) => s.IsActive ? null : "System");

                var subscriptions = subscriptionFaker.Generate(4);
                context.Subscriptions.AddRange(subscriptions);
                context.SaveChanges();
            }
        }

        private static void SeedSavingTypes(DatabaseContext context)
        {
            if (TableExists(context, "SavingTypes") && !context.SavingTypes.Any())
            {
                var savingTypeFaker = new Faker<SavingType>()
                    .RuleFor(st => st.Id, f => Guid.NewGuid())
                    .RuleFor(st => st.Name, f => f.PickRandom(new[]
                    {
                        "Quỹ khẩn cấp", "Mua nhà", "Mua xe", "Du lịch", "Học tập", "Nghỉ hưu", "Đầu tư"
                    }))
                    .RuleFor(st => st.Icon, f => f.PickRandom(new[]
                    {
                        "🏠", "🚗", "✈️", "📚", "💰", "📈", "🚨"
                    }))
                    .RuleFor(st => st.Status, f => f.PickRandom(new[] { "Active", "Inactive" }))
                    .RuleFor(st => st.CreatedBy, "System")
                    .RuleFor(st => st.CreatedTime, f => ToUtc(f.Date.Past(2)))
                    .RuleFor(st => st.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                    .RuleFor(st => st.LastUpdatedBy, "System");

                var savingTypes = savingTypeFaker.Generate(7);
                context.SavingTypes.AddRange(savingTypes);
                context.SaveChanges();
            }
        }

        private static void SeedReportTypes(DatabaseContext context)
        {
            if (TableExists(context, "ReportTypes") && !context.ReportTypes.Any())
            {
                var reportTypeFaker = new Faker<ReportType>()
                    .RuleFor(rt => rt.Id, f => Guid.NewGuid())
                    .RuleFor(rt => rt.Name, f => f.PickRandom(new[]
                    {
                        "Báo cáo lỗi", "Yêu cầu tính năng", "Hỗ trợ kỹ thuật", "Góp ý", "Khiếu nại"
                    }))
                    .RuleFor(rt => rt.Description, f => f.Lorem.Sentence())
                    .RuleFor(rt => rt.CreatedBy, "System")
                    .RuleFor(rt => rt.CreatedTime, f => ToUtc(f.Date.Past(2)))
                    .RuleFor(rt => rt.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                    .RuleFor(rt => rt.LastUpdatedBy, "System");

                var reportTypes = reportTypeFaker.Generate(5);
                context.ReportTypes.AddRange(reportTypes);
                context.SaveChanges();
            }
        }

        private static void SeedMemberships(DatabaseContext context)
        {
            if (TableExists(context, "Memberships") && !context.Memberships.Any())
            {
                var users = context.Users.ToList();
                var subscriptions = context.Subscriptions.ToList();

                if (users.Any() && subscriptions.Any())
                {
                    var membershipFaker = new Faker<Membership>()
                        .RuleFor(m => m.Id, f => Guid.NewGuid())
                        .RuleFor(m => m.StartDate, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(m => m.EndDate, (f, m) => ToUtc(m.StartDate.DateTime.AddDays(f.Random.Int(30, 365))))
                        .RuleFor(m => m.IsAutoRenew, f => f.Random.Bool())
                        .RuleFor(m => m.UserId, f => f.PickRandom(users).Id)
                        .RuleFor(m => m.SubscriptionId, f => f.PickRandom(subscriptions).Id)
                        .RuleFor(m => m.CreatedBy, "System")
                        .RuleFor(m => m.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(m => m.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(m => m.LastUpdatedBy, "System");

                    var memberships = membershipFaker.Generate(Math.Min(users.Count * 2, 20));
                    context.Memberships.AddRange(memberships);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedPersonalCategories(DatabaseContext context)
        {
            if (TableExists(context, "PersonalCategories") && !context.PersonalCategories.Any())
            {
                var users = context.Users.ToList();
                var defaultCategories = context.DefaultCategories.ToList();

                if (users.Any() && defaultCategories.Any())
                {
                    var personalCategoryFaker = new Faker<PersonalCategory>()
                        .RuleFor(pc => pc.Id, f => Guid.NewGuid())
                        .RuleFor(pc => pc.Name, f => f.Commerce.Categories(1)[0])
                        .RuleFor(pc => pc.Type, f => f.PickRandom(new[] { "Income", "Expense" }))
                        .RuleFor(pc => pc.Icon, f => f.PickRandom(new[]
                        {
                            "💰", "💸", "🍽️", "🚗", "🏥", "🎬", "📚", "🛍️", "⚡", "💧"
                        }))
                        .RuleFor(pc => pc.ParentId, f => null) // No parent for initial seeding
                        .RuleFor(pc => pc.DefaultParentId, f => f.Random.Bool(0.6f) ? f.PickRandom(defaultCategories).Id : null)
                        .RuleFor(pc => pc.UserId, f => f.PickRandom(users).Id)
                        .RuleFor(pc => pc.CreatedBy, "System")
                        .RuleFor(pc => pc.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(pc => pc.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(pc => pc.LastUpdatedBy, "System");

                    var personalCategories = personalCategoryFaker.Generate(Math.Min(users.Count * 5, 50));
                    context.PersonalCategories.AddRange(personalCategories);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedBudgets(DatabaseContext context)
        {
            if (TableExists(context, "Budgets") && !context.Budgets.Any())
            {
                var users = context.Users.ToList();
                var defaultCategories = context.DefaultCategories.Where(dc => dc.Type == "Expense").ToList();
                var personalCategories = context.PersonalCategories.Where(pc => pc.Type == "Expense").ToList();

                if (users.Any() && (defaultCategories.Any() || personalCategories.Any()))
                {
                    var budgetFaker = new Faker<Budget>()
                        .RuleFor(b => b.Id, f => Guid.NewGuid())
                        .RuleFor(b => b.Note, f => f.Lorem.Sentence())
                        .RuleFor(b => b.Amount, f => f.Random.Decimal(100000, 5000000))
                        .RuleFor(b => b.AmountUsed, f => f.Random.Decimal(0, 3000000))
                        .RuleFor(b => b.StartDate, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(b => b.EndDate, (f, b) => ToUtc(b.StartDate.DateTime.AddDays(f.Random.Int(30, 90))))
                        .RuleFor(b => b.Status, f => f.PickRandom(new[] { "Active", "NotStarted", "Completed" }))
                        .RuleFor(b => b.UserId, f => f.PickRandom(users).Id)
                        .RuleFor(b => b.CategoryId, f => 
                        {
                            var allCategories = defaultCategories.Cast<object>().Concat(personalCategories.Cast<object>()).ToList();
                            return f.PickRandom(allCategories) switch
                            {
                                DefaultCategory dc => dc.Id,
                                PersonalCategory pc => pc.Id,
                                _ => defaultCategories.First().Id
                            };
                        })
                        .RuleFor(b => b.CreatedBy, "System")
                        .RuleFor(b => b.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(b => b.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(b => b.LastUpdatedBy, "System");

                    var budgets = budgetFaker.Generate(Math.Min(users.Count * 3, 30));
                    context.Budgets.AddRange(budgets);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedTransactions(DatabaseContext context)
        {
            if (TableExists(context, "Transactions") && !context.Transactions.Any())
            {
                var users = context.Users.ToList();
                var defaultCategories = context.DefaultCategories.ToList();
                var personalCategories = context.PersonalCategories.ToList();
                var savingGoals = context.SavingGoals.ToList();

                if (users.Any() && (defaultCategories.Any() || personalCategories.Any()))
                {
                    var transactionFaker = new Faker<Transaction>()
                        .RuleFor(t => t.Id, f => Guid.NewGuid())
                        .RuleFor(t => t.CategoryId, f => 
                        {
                            var allCategories = defaultCategories.Cast<object>().Concat(personalCategories.Cast<object>()).ToList();
                            return f.PickRandom(allCategories) switch
                            {
                                DefaultCategory dc => dc.Id,
                                PersonalCategory pc => pc.Id,
                                _ => defaultCategories.First().Id
                            };
                        })
                        .RuleFor(t => t.SavingGoalId, f => 
                        {
                            // 30% chance to associate with a saving goal
                            return f.Random.Bool(0.3f) && savingGoals.Any() ? f.PickRandom(savingGoals).Id : null;
                        })
                        .RuleFor(t => t.Note, f => f.Lorem.Sentence())
                        .RuleFor(t => t.Amount, f => f.Random.Decimal(10000, 2000000))
                        .RuleFor(t => t.TransactionDate, f => ToUtc(f.Date.Past(30)))
                        .RuleFor(t => t.UserId, f => f.PickRandom(users).Id)
                        .RuleFor(t => t.CreatedBy, "System")
                        .RuleFor(t => t.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(t => t.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(t => t.LastUpdatedBy, "System");

                    var transactions = transactionFaker.Generate(Math.Min(users.Count * 10, 100));
                    context.Transactions.AddRange(transactions);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedSavingGoals(DatabaseContext context)
        {
            if (TableExists(context, "SavingGoals") && !context.SavingGoals.Any())
            {
                var users = context.Users.ToList();
                var savingTypes = context.SavingTypes.ToList();

                if (users.Any() && savingTypes.Any())
                {
                    var savingGoalFaker = new Faker<SavingGoal>()
                        .RuleFor(sg => sg.Id, f => Guid.NewGuid())
                        .RuleFor(sg => sg.TargetAmount, f => f.Random.Decimal(1000000, 50000000))
                        .RuleFor(sg => sg.AmountAvailable, f => f.Random.Decimal(0, 25000000))
                        .RuleFor(sg => sg.Note, f => f.Lorem.Sentence())
                        .RuleFor(sg => sg.StartDate, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(sg => sg.EndDate, (f, sg) => ToUtc(sg.StartDate.DateTime.AddDays(f.Random.Int(180, 1095))))
                        .RuleFor(sg => sg.CompleteDate, f => f.Random.Bool(0.2f) ? ToUtc(f.Date.Recent(30)) : null)
                        .RuleFor(sg => sg.Status, f => f.PickRandom(new[] { "Active", "Completed", "Paused" }))
                        .RuleFor(sg => sg.UserId, f => f.PickRandom(users).Id)
                        .RuleFor(sg => sg.SavingTypeId, f => f.PickRandom(savingTypes).Id)
                        .RuleFor(sg => sg.CreatedBy, "System")
                        .RuleFor(sg => sg.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(sg => sg.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(sg => sg.LastUpdatedBy, "System");

                    var savingGoals = savingGoalFaker.Generate(Math.Min(users.Count * 2, 20));
                    context.SavingGoals.AddRange(savingGoals);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedEvents(DatabaseContext context)
        {
            if (TableExists(context, "Events") && !context.Events.Any())
            {
                var users = context.Users.ToList();

                if (users.Any())
                {
                    var eventFaker = new Faker<Event>()
                        .RuleFor(e => e.Id, f => Guid.NewGuid())
                        .RuleFor(e => e.Name, f => f.PickRandom(new[]
                        {
                            "Sinh nhật", "Lễ cưới", "Tiệc công ty", "Hội nghị", "Du lịch", "Học tập"
                        }))
                        .RuleFor(e => e.Amount, f => f.Random.Decimal(500000, 10000000))
                        .RuleFor(e => e.Note, f => f.Lorem.Sentence())
                        .RuleFor(e => e.StartDate, f => ToUtc(f.Date.Future(1)))
                        .RuleFor(e => e.EndDate, (f, e) => ToUtc(e.StartDate.DateTime.AddDays(f.Random.Int(1, 7))))
                        .RuleFor(e => e.Status, f => f.PickRandom(new[] { "Active", "NotStarted", "Completed" }))
                        .RuleFor(e => e.UserId, f => f.PickRandom(users).Id)
                        .RuleFor(e => e.CreatedBy, "System")
                        .RuleFor(e => e.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(e => e.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(e => e.LastUpdatedBy, "System");

                    var events = eventFaker.Generate(Math.Min(users.Count * 2, 15));
                    context.Events.AddRange(events);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedReports(DatabaseContext context)
        {
            if (TableExists(context, "Reports") && !context.Reports.Any())
            {
                var users = context.Users.ToList();
                var reportTypes = context.ReportTypes.ToList();

                if (users.Any() && reportTypes.Any())
                {
                    var reportFaker = new Faker<Report>()
                        .RuleFor(r => r.Id, f => Guid.NewGuid())
                        .RuleFor(r => r.Title, f => f.Lorem.Sentence(3))
                        .RuleFor(r => r.Content, f => f.Lorem.Paragraphs(2))
                        .RuleFor(r => r.Attachment, f => f.Random.Bool(0.3f) ? f.Internet.Url() : null)
                        .RuleFor(r => r.Reply, f => f.Random.Bool(0.6f) ? f.Lorem.Paragraph() : null)
                        .RuleFor(r => r.ReplyDate, (f, r) => r.Reply != null ? ToUtc(f.Date.Recent(10)) : null)
                        .RuleFor(r => r.Status, f => f.PickRandom(new[] { "Pending", "In Progress", "Resolved", "Closed" }))
                        .RuleFor(r => r.UserId, f => f.PickRandom(users).Id)
                        .RuleFor(r => r.ReportTypeId, f => f.PickRandom(reportTypes).Id)
                        .RuleFor(r => r.CreatedBy, "System")
                        .RuleFor(r => r.CreatedTime, f => ToUtc(f.Date.Past(30)))
                        .RuleFor(r => r.LastUpdatedTime, f => ToUtc(f.Date.Recent(10)))
                        .RuleFor(r => r.LastUpdatedBy, "System");

                    var reports = reportFaker.Generate(Math.Min(users.Count * 2, 20));
                    context.Reports.AddRange(reports);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedBlogs(DatabaseContext context)
        {
            if (TableExists(context, "Blogs") && !context.Blogs.Any())
            {
                var categories = context.DefaultCategories.ToList();
                if (categories.Any())
                {
                    var blogFaker = new Faker<Blog>()
                        .RuleFor(b => b.Id, f => Guid.NewGuid())
                        .RuleFor(b => b.Title, f =>
                        {
                            var t = f.Lorem.Sentence(5);
                            return t.Length <= 255 ? t : t.Substring(0, 255);
                        })
                        .RuleFor(b => b.ContentJson, f =>
                        {
                            var text = f.Lorem.Paragraphs(2);
                            return new JsonObject
                            {
                                ["type"] = "doc",
                                ["version"] = 1,
                                ["time"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                                ["data"] = new JsonObject
                                {
                                    ["text"] = text
                                }
                            };
                        })
                        .RuleFor(b => b.ContentHtml, f =>
                        {
                            var html = $"<p>{f.Lorem.Paragraphs(2, "</p><p>")}</p>";
                            return html;
                        })
                        .RuleFor(b => b.IsPublished, f => f.Random.Bool(0.85f))
                        .RuleFor(b => b.ThumbnailUrl, f =>
                        {
                            var url = f.Image.PicsumUrl();
                            return url.Length <= 255 ? url : url.Substring(0, 255);
                        })
                        .RuleFor(b => b.CategoryId, f => f.PickRandom(categories).Id)
                        .RuleFor(b => b.CreatedBy, "System")
                        .RuleFor(b => b.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(b => b.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(b => b.LastUpdatedBy, "System");

                    var blogs = blogFaker.Generate(8);
                    context.Blogs.AddRange(blogs);
                    context.SaveChanges();
                }
            }
        }

        private static void SeedInvoices(DatabaseContext context)
        {
            if (TableExists(context, "Invoices") && !context.Invoices.Any())
            {
                var transactions = context.Transactions.ToList();
                if (transactions.Any())
                {
                    var invoiceFaker = new Faker<Invoice>()
                        .RuleFor(i => i.Id, f => Guid.NewGuid())
                        .RuleFor(i => i.ImageByte, f => f.Random.Bytes(1024)) // 1KB random bytes
                        .RuleFor(i => i.Type, f => f.PickRandom(new[]
                        {
                            "receipt", "invoice", "bill", "statement", "voucher"
                        }))
                        .RuleFor(i => i.AESKey, f => Convert.ToBase64String(f.Random.Bytes(32))) // 256-bit key
                        .RuleFor(i => i.SizeNumberKb, f => f.Random.Double(0.1, 5.0))
                        .RuleFor(i => i.TransactionId, f => f.PickRandom(transactions).Id)
                        .RuleFor(i => i.CreatedBy, "System")
                        .RuleFor(i => i.CreatedTime, f => ToUtc(f.Date.Past(1)))
                        .RuleFor(i => i.LastUpdatedTime, f => ToUtc(f.Date.Recent(30)))
                        .RuleFor(i => i.LastUpdatedBy, "System");

                    var invoices = invoiceFaker.Generate(Math.Min(transactions.Count / 2, 20));
                    context.Invoices.AddRange(invoices);
                    context.SaveChanges();
                }
            }
        }
    }
}
