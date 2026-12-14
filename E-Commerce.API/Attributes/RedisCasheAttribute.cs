using E_Commerce._ِApplication.Contracts;
using E_Commerce._ِApplication.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSec;
        public RedisCacheAttribute(int durationInSec = 90)
        {
            _durationInSec = durationInSec;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //Get Cashe Service From Container [Not Injection Direct Into Constructor]
            var casheservice = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cashekey = CreateCasheKey(context.HttpContext.Request);
            var cashed = await casheservice.GetAsync(cashekey);

            // If Data Exists InCache => Get From Cache And Skip Endpoint
            if (!string.IsNullOrEmpty(cashed))
            {
                context.Result = new ContentResult
                {
                    Content = cashed,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            //If Not Exists => Execute Endpoint And Store Result In Cache If Result Is OK
            var executed = await next.Invoke();
            if (executed.Result is OkObjectResult { Value: not null } ok)
                await casheservice.SetAsync(cashekey, ok.Value, TimeSpan.FromSeconds(_durationInSec));
        }

        private string CreateCasheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path).Append('?');
            foreach (var (k, v) in request.Query.OrderBy(q => q.Key))
                key.Append(k).Append('=').Append(v).Append('&');
            return key.ToString();
        }
    }
}
