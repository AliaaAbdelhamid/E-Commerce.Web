using DomainLayer.Exceptions;
using Shared.ErrorModels;
using System.Net;
using System.Text.Json;

namespace E_Commerce.Web.CustomMiddleWares
{
	public class CustomExceptionHandlerMiddleWare
	{
		private readonly RequestDelegate next;
		private readonly ILogger<CustomExceptionHandlerMiddleWare> _logger;

		public CustomExceptionHandlerMiddleWare(RequestDelegate next, ILogger<CustomExceptionHandlerMiddleWare> logger)
		{
			this.next = next;
			this._logger = logger;
		}

		public async Task InvokeAsync(HttpContext httpContext)
		{
			try
			{
				await next.Invoke(httpContext);
				await HandleNotFoundEndPointAsync(httpContext);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Something Went Wrong");
				await HandleExceptionAsync(httpContext, ex);
			}
		}

		private static async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
		{
			httpContext.Response.ContentType = "application/Json";
			var Response = new ErrorToReturn()
			{
				ErrorMessage = ex.Message
			};
			Response.StatusCode = ex switch
			{
				NotFoundException => (int)HttpStatusCode.NotFound,
				UnauthorizedException => StatusCodes.Status401Unauthorized,
				BadRequestException  badRequestException => GetErrors(badRequestException , Response),
				_ => (int)HttpStatusCode.InternalServerError
			};

			httpContext.Response.StatusCode = Response.StatusCode;
			await httpContext.Response.WriteAsJsonAsync(Response);
		}

		private static int GetErrors(BadRequestException badRequestException, ErrorToReturn response)
		{
			response.Errors = badRequestException.Errors;
			return StatusCodes.Status400BadRequest;
		}

		private static async Task HandleNotFoundEndPointAsync(HttpContext httpContext)
		{
			if (httpContext.Response.StatusCode == (int)HttpStatusCode.NotFound)
			{
				httpContext.Response.ContentType = "application/json";
				var Response = new ErrorToReturn()
				{
					ErrorMessage = $"End Pint {httpContext.Request.Path} is Not Found",
					StatusCode = (int)HttpStatusCode.NotFound
				};

				await httpContext.Response.WriteAsJsonAsync(Response);
			}
		}
	}
}
