using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Presentation.MiddleWares
{
	public class ResponseWrapperMiddleware
	{
		private readonly RequestDelegate _next;

		public ResponseWrapperMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			// Skip wrapping for non-API requests
			if (ShouldSkipWrapping(context))
			{
				await _next(context);
				return;
			}

			var originalBodyStream = context.Response.Body;
			using var newBody = new MemoryStream();
			context.Response.Body = newBody;

			try
			{
				await _next(context);

				// Check if response has already started
				if (context.Response.HasStarted)
				{
					return;
				}

				context.Response.Body.Seek(0, SeekOrigin.Begin);
				var bodyText = await new StreamReader(context.Response.Body).ReadToEndAsync();
				context.Response.Body.Seek(0, SeekOrigin.Begin);

				object? originalResult = null;
				if (!string.IsNullOrWhiteSpace(bodyText))
				{
					try
					{
						originalResult = JsonSerializer.Deserialize<object>(bodyText, new JsonSerializerOptions
						{
							PropertyNameCaseInsensitive = true
						});
					}
					catch
					{
						originalResult = bodyText;
					}
				}

				// Xử lý validation errors và các lỗi khác
				BaseResponse<object> baseResponse;
				if (context.Response.StatusCode >= 400)
				{
					// Nếu là validation ProblemDetails -> trích xuất lỗi và đưa vào error message, không nhét ProblemDetails vào result
					if (originalResult is JsonElement problem && TryExtractValidationMessage(problem, out var combinedMessage))
					{
						baseResponse = BaseResponse<object>.Fail(
							combinedMessage,
							context.Response.StatusCode
						);
					}
					else
					{
						// Lỗi khác
						baseResponse = BaseResponse<object>.Fail(
							GetErrorMessage(originalResult, context.Response.StatusCode),
							context.Response.StatusCode
						);
					}
				}
				else
				{
					// Success response -> wrap thành Ok
					baseResponse = BaseResponse<object>.Ok(originalResult);
				}

				var wrappedJson = JsonSerializer.Serialize(baseResponse, new JsonSerializerOptions
				{
					PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
					WriteIndented = true
				});

				context.Response.ContentType = "application/json";
				// Write to the original response stream to avoid Content-Length mismatch
				context.Response.Body = originalBodyStream;
				await context.Response.WriteAsync(wrappedJson);
			}
			catch (Exception ex)
			{
				// Check if response has already started
				if (context.Response.HasStarted)
				{
					return;
				}

				// Bắt BaseException để lấy đúng code/message do ứng dụng ném ra
				if (ex is BaseException bex)
				{
					context.Response.StatusCode = bex.ErrorCode ?? (int)HttpStatusCode.BadRequest;
					var bexMessage = bex.ErrorMessage?.ToString() ?? "An error occurred";
					var errorResponse = BaseResponse<object>.Fail(bexMessage, context.Response.StatusCode);
					var errorJson = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
					{
						PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
						WriteIndented = true
					});

					context.Response.ContentType = "application/json";
					context.Response.Body = originalBodyStream;
					await context.Response.WriteAsync(errorJson);
				}
				else
				{
					context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
					var errorResponse = BaseResponse<object>.Fail(ex.Message, context.Response.StatusCode);
					var errorJson = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
					{
						PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
						WriteIndented = true
					});

					context.Response.ContentType = "application/json";
					context.Response.Body = originalBodyStream;
					await context.Response.WriteAsync(errorJson);
				}
			}
			finally
			{
				context.Response.Body = originalBodyStream;
			}
		}

		private static string GetErrorMessage(object? originalResult, int statusCode)
		{
			if (originalResult == null)
			{
				return statusCode switch
				{
					400 => "Bad Request",
					401 => "Unauthorized",
					403 => "Forbidden",
					404 => "Not Found",
					500 => "Internal Server Error",
					_ => "An error occurred"
				};
			}

			// Nếu là validation error, trích xuất thông báo lỗi
			if (originalResult is JsonElement jsonElement)
			{
				if (jsonElement.TryGetProperty("title", out var titleElement))
				{
					return titleElement.GetString() ?? "Validation Error";
				}
			}

			return originalResult.ToString() ?? "An error occurred";
		}

		private static bool TryExtractValidationMessage(JsonElement problemDetails, out string message)
		{
			message = string.Empty;
			try
			{
				if (problemDetails.ValueKind != JsonValueKind.Object)
				{
					return false;
				}

				// Theo chuẩn ProblemDetails của ASP.NET Core: có field "errors": { key: [messages] }
				if (!problemDetails.TryGetProperty("errors", out var errorsElement) || errorsElement.ValueKind != JsonValueKind.Object)
				{
					return false;
				}

				var messages = new List<string>();
				foreach (var prop in errorsElement.EnumerateObject())
				{
					if (prop.Value.ValueKind == JsonValueKind.Array)
					{
						foreach (var item in prop.Value.EnumerateArray())
						{
							if (item.ValueKind == JsonValueKind.String)
							{
								var text = item.GetString();
								if (!string.IsNullOrWhiteSpace(text))
								{
									messages.Add(text);
								}
							}
						}
					}
				}

				message = messages.Count > 0 ? string.Join(" | ", messages.Distinct()) : string.Empty;
				return !string.IsNullOrWhiteSpace(message);
			}
			catch
			{
				message = string.Empty;
				return false;
			}
		}

		private static bool ShouldSkipWrapping(HttpContext context)
		{
			var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

			// Skip wrapping for:
			// - Swagger UI and related files
			// - Static files (CSS, JS, images, etc.)
			// - Health checks
			// - SignalR hubs
			return path.StartsWith("/swagger") ||
				   path.StartsWith("/docs") ||
				   path.StartsWith("/_framework") ||
				   path.StartsWith("/css") ||
				   path.StartsWith("/js") ||
				   path.StartsWith("/images") ||
				   path.StartsWith("/favicon") ||
				   path.StartsWith("/health") ||
				   path.StartsWith("/hubs") ||
				   path.EndsWith(".css") ||
				   path.EndsWith(".js") ||
				   path.EndsWith(".png") ||
				   path.EndsWith(".jpg") ||
				   path.EndsWith(".jpeg") ||
				   path.EndsWith(".gif") ||
				   path.EndsWith(".ico") ||
				   path.EndsWith(".svg") ||
				   path.EndsWith(".woff") ||
				   path.EndsWith(".woff2") ||
				   path.EndsWith(".ttf") ||
				   path.EndsWith(".eot");
		}
	}
}
