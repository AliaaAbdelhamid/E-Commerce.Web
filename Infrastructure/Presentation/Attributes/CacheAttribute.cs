using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServicesAbstraction;
using System.Net.Mime;
using System.Text;

namespace Presentation.Attributes
{
	class CacheAttribute(int DurationInSec = 90) : ActionFilterAttribute
	{
		public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			ICacheService CacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
			//  Create Cache Key 
			string CacheKey = CreateCacheKey(context.HttpContext.Request);
			//  Search For Value With Key 
			var cacheValue = await CacheService.GetAsync(CacheKey);

			if (cacheValue is not null)
			{
			//  Return Value if not null
				context.Result = new ContentResult() { Content = cacheValue, ContentType = "application/json", StatusCode =StatusCodes.Status200OK };
				return;
			}
			var ExecutedContext = await next.Invoke();
			if(ExecutedContext.Result is OkObjectResult result)
			{
				await CacheService.SetAsync(CacheKey, result.Value, TimeSpan.FromSeconds(DurationInSec));
			}
		}

		private string CreateCacheKey(HttpRequest request)
		{
			StringBuilder Key = new StringBuilder();
			Key.Append(request.Path + "?");
			foreach (var item in request.Query.OrderBy(Q=>Q.Key))
				Key.Append($"{item.Key}={item.Value}&");
			return Key.ToString();
		}
	}
}
