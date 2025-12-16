
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ExpenseAssistant.Domain.Entities;
using ExpenseAssistant.Domain.ValueObjects;
using ExpenseAssistant.Domain.Enums.Feature;

namespace ExpenseAssistant.Infrastructure.Persistence.SeedData
{
    public static class SeedDataHelper
	{
	public static void SeedAllEntities(DatabaseContext context)
	{
		SeedRoles(context);
		SeedEntity(context, context.Users, "user.json");
		SeedUserRoles(context);

		SeedEntity(context, context.DefaultCategories, "defaultcategory.json");
		SeedEntity(context, context.PersonalCategories, "personalcategory.json");
		SeedEntity(context, context.SavingTypes, "savingtype.json");
		SeedEntity(context, context.ReportTypes, "reporttype.json");
		SeedEntity(context, context.SystemConfigs, "systemconfig.json");
		SeedSubscriptions(context);
		SeedEntity(context, context.Advertises, "advertise.json");
		SeedEntity(context, context.UserDevices, "userdevice.json");
		SeedEntity(context, context.UserProfiles, "userprofile.json");
		SeedEntity(context, context.Memberships, "membership.json");
		SeedEntity(context, context.Budgets, "budget.json");
		SeedEntity(context, context.Debts, "debt.json");
		SeedEntity(context, context.Events, "event.json");
		SeedEntity(context, context.Transactions, "transaction.json");
		SeedEntity(context, context.PeriodicTransactions, "periodictransaction.json");
        SeedEntity(context, context.WalletTypes, "wallettype.json");
        SeedEntity(context, context.Wallets, "wallet.json");
		SeedEntity(context, context.SavingGoals, "savinggoal.json");
		SeedInvoices(context);
		SeedBlogs(context);
		SeedEntity(context, context.Reports, "report.json");
	}

		private static void SeedEntity<T>(DatabaseContext context, DbSet<T> dbSet, string fileName) where T : class
		{
			if (!dbSet.Any())
			{
				var jsonPath = ResolveSeedFilePath(fileName);
				if (jsonPath != null)
				{
					var json = File.ReadAllText(jsonPath);
					var entities = JsonSerializer.Deserialize<List<T>>(json);
					if (entities != null)
					{
						dbSet.AddRange(entities);
						context.SaveChanges();
					}
				}
			}
		}

		private static void SeedRoles(DatabaseContext context)
		{
			var dbSet = context.Set<IdentityRole<Guid>>();
			if (!dbSet.Any())
			{
				var jsonPath = ResolveSeedFilePath("role.json");
				if (jsonPath != null)
				{
					var json = File.ReadAllText(jsonPath);
					var roles = JsonSerializer.Deserialize<List<IdentityRole<Guid>>>(json);
					if (roles != null)
					{
						dbSet.AddRange(roles);
						context.SaveChanges();
					}
				}
			}
		}

		private static void SeedUserRoles(DatabaseContext context)
		{
			var dbSet = context.Set<IdentityUserRole<Guid>>();
			if (!dbSet.Any())
			{
				var jsonPath = ResolveSeedFilePath("userrole.json");
				if (jsonPath != null)
				{
					var json = File.ReadAllText(jsonPath);
					var userRoles = JsonSerializer.Deserialize<List<IdentityUserRole<Guid>>>(json);
					if (userRoles != null)
					{
						dbSet.AddRange(userRoles);
						context.SaveChanges();
					}
				}
			}
		}

		private static void SeedInvoices(DatabaseContext context)
		{
			if (!context.Invoices.Any())
			{
				var jsonPath = ResolveSeedFilePath("invoice.json");
				if (jsonPath != null)
				{
					var json = File.ReadAllText(jsonPath);
					using var document = JsonDocument.Parse(json);
					var invoices = new List<Invoice>();

					foreach (var element in document.RootElement.EnumerateArray())
					{
						var invoice = new Invoice
						{
							Id = Guid.Parse(element.GetProperty("Id").GetString()!),
							ImageByte = Convert.FromBase64String(element.GetProperty("ImageByte").GetString()!),
							Type = element.GetProperty("Type").GetString()!,
							AESKey = element.GetProperty("AESKey").GetString()!,
							SizeNumberKb = element.GetProperty("SizeNumberKb").GetDouble(),
							TransactionId = Guid.Parse(element.GetProperty("TransactionId").GetString()!),
							CreatedBy = element.GetProperty("CreatedBy").GetString()!,
							CreatedTime = element.GetProperty("CreatedTime").GetDateTimeOffset(),
							LastUpdatedTime = element.GetProperty("LastUpdatedTime").GetDateTimeOffset(),
							LastUpdatedBy = element.GetProperty("LastUpdatedBy").GetString()!
						};

						if (element.TryGetProperty("DeletedTime", out var deletedTime) && deletedTime.ValueKind != JsonValueKind.Null)
						{
							invoice.DeletedTime = deletedTime.GetDateTimeOffset();
						}

						if (element.TryGetProperty("DeletedBy", out var deletedBy) && deletedBy.ValueKind != JsonValueKind.Null)
						{
							invoice.DeletedBy = deletedBy.GetString();
						}

						invoices.Add(invoice);
					}

					context.Invoices.AddRange(invoices);
					context.SaveChanges();
				}
			}
		}

		private static void SeedSubscriptions(DatabaseContext context)
		{
			if (!context.Subscriptions.Any())
			{
				var jsonPath = ResolveSeedFilePath("subscription.json");
				if (jsonPath != null)
				{
					var json = File.ReadAllText(jsonPath);
					using var document = JsonDocument.Parse(json);
					var subscriptions = new List<Subscription>();

					foreach (var element in document.RootElement.EnumerateArray())
					{
						var subscription = new Subscription
						{
							Id = Guid.Parse(element.GetProperty("Id").GetString()!),
							Name = element.GetProperty("Name").GetString()!,
							Price = element.GetProperty("Price").GetDecimal(),
							DurationInDays = element.GetProperty("DurationInDays").GetInt32(),
							Description = element.TryGetProperty("Description", out var desc) ? desc.GetString() : null,
							IsActive = element.GetProperty("IsActive").GetBoolean(),
							CreatedBy = element.GetProperty("CreatedBy").GetString()!,
							CreatedTime = element.GetProperty("CreatedTime").GetDateTimeOffset(),
							LastUpdatedTime = element.GetProperty("LastUpdatedTime").GetDateTimeOffset(),
							LastUpdatedBy = element.GetProperty("LastUpdatedBy").GetString()!
						};

						// Parse Features list
						if (element.TryGetProperty("Features", out var features) && features.ValueKind == JsonValueKind.Array)
						{
							subscription.Features = features.EnumerateArray()
								.Select(f => f.GetString()!)
								.ToList();
						}

						// Parse FeaturePermissions
						if (element.TryGetProperty("FeaturePermissions", out var featurePermissions) && featurePermissions.ValueKind == JsonValueKind.Array)
						{
							subscription.FeaturePermissions = featurePermissions.EnumerateArray()
								.Select(fp =>
								{
									var featureTypeProp = fp.GetProperty("FeatureType");
									FeatureType featureType;
									
									// Support both string enum and integer (for backward compatibility)
									if (featureTypeProp.ValueKind == JsonValueKind.String)
									{
										var featureTypeString = featureTypeProp.GetString()!;
										if (!Enum.TryParse<FeatureType>(featureTypeString, ignoreCase: true, out featureType))
										{
											throw new InvalidOperationException($"Invalid FeatureType: {featureTypeString}");
										}
									}
									else
									{
										
										featureType = (FeatureType)featureTypeProp.GetInt32();
									}

									return new FeaturePermission
									{
										FeatureType = featureType,
										IsEnabled = fp.GetProperty("IsEnabled").GetBoolean(),
										MaxLimit = fp.TryGetProperty("MaxLimit", out var maxLimit) && maxLimit.ValueKind != JsonValueKind.Null 
											? maxLimit.GetInt32() 
											: null
									};
								})
								.ToList();
						}

						if (element.TryGetProperty("DeletedTime", out var deletedTime) && deletedTime.ValueKind != JsonValueKind.Null)
						{
							subscription.DeletedTime = deletedTime.GetDateTimeOffset();
						}

						if (element.TryGetProperty("DeletedBy", out var deletedBy) && deletedBy.ValueKind != JsonValueKind.Null)
						{
							subscription.DeletedBy = deletedBy.GetString();
						}

						subscriptions.Add(subscription);
					}

					context.Subscriptions.AddRange(subscriptions);
					context.SaveChanges();
				}
			}
		}

		private static void SeedBlogs(DatabaseContext context)
		{
			if (!context.Blogs.Any())
			{
				var jsonPath = ResolveSeedFilePath("blog.json");
				if (jsonPath != null)
				{
					var json = File.ReadAllText(jsonPath);
					using var document = JsonDocument.Parse(json);
					var blogs = new List<Blog>();

					foreach (var element in document.RootElement.EnumerateArray())
					{
						var blog = new Blog
						{
							Id = Guid.Parse(element.GetProperty("Id").GetString()!),
							Title = element.GetProperty("Title").GetString()!,
							ContentJson = JsonNode.Parse(element.GetProperty("ContentJson").GetString()!)!.AsObject(),
							ContentHtml = element.GetProperty("ContentHtml").GetString()!,
							IsPublished = element.GetProperty("IsPublished").GetBoolean(),
							ThumbnailUrl = element.GetProperty("ThumbnailUrl").GetString()!,
							CategoryId = Guid.Parse(element.GetProperty("CategoryId").GetString()!),
							CreatedBy = element.GetProperty("CreatedBy").GetString()!,
							CreatedTime = element.GetProperty("CreatedTime").GetDateTimeOffset(),
							LastUpdatedTime = element.GetProperty("LastUpdatedTime").GetDateTimeOffset(),
							LastUpdatedBy = element.GetProperty("LastUpdatedBy").GetString()!
						};

						if (element.TryGetProperty("DeletedTime", out var deletedTime) && deletedTime.ValueKind != JsonValueKind.Null)
						{
							blog.DeletedTime = deletedTime.GetDateTimeOffset();
						}

						if (element.TryGetProperty("DeletedBy", out var deletedBy) && deletedBy.ValueKind != JsonValueKind.Null)
						{
							blog.DeletedBy = deletedBy.GetString();
						}

						blogs.Add(blog);
					}

					context.Blogs.AddRange(blogs);
					context.SaveChanges();
				}
			}
		}

		private static string? ResolveSeedFilePath(string fileName)
		{
			var baseDir = AppDomain.CurrentDomain.BaseDirectory;
			var candidates = new List<string>
			{
				Path.Combine(baseDir, "Persistence", "SeedData", fileName),
				Path.Combine(baseDir, "SeedData", fileName)
			};

			foreach (var path in candidates)
			{
				if (File.Exists(path))
				{
					return path;
				}
			}

			return null;
		}
	}
}