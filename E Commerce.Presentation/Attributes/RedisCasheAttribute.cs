using E_Commerce.Services_Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Attributes
{
    internal class RedisCasheAttribute : ActionFilterAttribute
    {
        private readonly int durationInMin; 
        public RedisCasheAttribute(int DurationInMin = 5 )
        {
            durationInMin = DurationInMin; 
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {



            var CasheService = context.HttpContext.RequestServices.GetRequiredService<ICasheService>();
            var CasheKey = CreateCasheKey(context.HttpContext.Request);

            var CasheValue = await CasheService.GetAsync(CasheKey); 
            if ( CasheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = CasheValue,
                    ContentType = "application/json",
                    StatusCode = 200
                };
                return; 
            }


            var ExcutedContext = await next.Invoke(); 
            if (ExcutedContext.Result is OkObjectResult result)
            {
                await CasheService.SetAsync(CasheKey, result.Value, TimeSpan.FromMinutes(durationInMin)); 
            }




        }




        private string CreateCasheKey (HttpRequest request)
        {

            StringBuilder Key = new StringBuilder();
            Key.Append(request.Path);
            foreach (var item in request.Query.OrderBy(x => x.Key))
                Key.Append($"|{item.Key}-{item.Value}");
            return Key.ToString(); 
            
                
           

        }



    }
}
