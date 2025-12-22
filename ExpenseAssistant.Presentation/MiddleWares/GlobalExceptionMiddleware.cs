using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Presentation.MiddleWares
{
	public class GlobalExceptionMiddleware
	{
		private readonly RequestDelegate _next;

		public GlobalExceptionMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context)
		{

			var originalBodyStream = context.Response.Body;
			using var newBody = new MemoryStream();
			context.Response.Body = newBody;

			try
			{
				await _next(context);

                var contentType = context.Response.ContentType;
                if (!string.IsNullOrEmpty(contentType) &&
                    (contentType.Contains("application/vnd.openxmlformats") || // Excel .xlsx
                     contentType.Contains("application/vnd.ms-excel") ||       // Excel .xls
                     contentType.Contains("application/octet-stream") ||       // Binary chung
                     contentType.Contains("application/pdf") ||                // PDF
                     contentType.Contains("image/")))                          // Ảnh
                {
                    newBody.Seek(0, SeekOrigin.Begin);
                    await newBody.CopyToAsync(originalBodyStream);
                    return;
                }

                if (context.Response.HasStarted)
				{
					return;
				}

				context.Response.Body.Seek(0, SeekOrigin.Begin);
				var bodyText = await new StreamReader(context.Response.Body).ReadToEndAsync();
				context.Response.Body.Seek(0, SeekOrigin.Begin);

				if (context.Response.StatusCode >= 400 && !string.IsNullOrWhiteSpace(bodyText))
				{
					try
					{
						var problemDetails = JsonSerializer.Deserialize<JsonElement>(bodyText);

						if (problemDetails.TryGetProperty("errors", out var errorsElement) &&
							errorsElement.ValueKind == JsonValueKind.Object)
						{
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

							var errorResponse = new
							{
								code = context.Response.StatusCode,
								message = messages.ToArray()
							};

							context.Response.ContentType = "application/json";
							context.Response.Body = originalBodyStream;
							await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
							return;
						}
					}
					catch
					{

					}
				}

				context.Response.ContentType = "application/json";
				context.Response.Body = originalBodyStream;
				await context.Response.WriteAsync(bodyText);
			}
			catch (Exception ex)
			{
				if (context.Response.HasStarted)
				{
					return;
				}

				if (ex is BaseException bex)
				{
					context.Response.StatusCode = bex.ErrorCode ?? (int)HttpStatusCode.BadRequest;
					context.Response.ContentType = "application/json";
					context.Response.Body = originalBodyStream;

					var errorResponse = new
					{
						code = context.Response.StatusCode,
						message = bex.ErrorMessage?.ToString() ?? "An error occurred"
					};
					await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
				}
				else
				{
					context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
					context.Response.ContentType = "application/json";
					context.Response.Body = originalBodyStream;

					var errorResponse = new
					{
						code = context.Response.StatusCode,
						message = ex.Message
					};
					await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
				}
			}
			finally
			{
				context.Response.Body = originalBodyStream;
			}
		}


	}
}
