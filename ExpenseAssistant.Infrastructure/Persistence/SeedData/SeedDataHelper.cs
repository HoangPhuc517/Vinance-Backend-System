
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseAssistant.Infrastructure.Persistence.SeedData
{
    public static class SeedDataHelper
	{
	public static void SeedAllEntities(DatabaseContext context)
	{
		SeedRoles(context);
		SeedEntity(context, context.Users, "user.json");
		SeedEntity(context, context.DefaultCategories, "defaultcategory.json");

		SeedUserRoles(context);
		
		BogusSeedData.SeedAllBogusEntities(context);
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