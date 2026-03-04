using E_Commerce.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.CustomMiddlewares
{
    public class ExceptionHandlerMiddleWare
    {
        private readonly RequestDelegate next;

        private readonly ILogger<ExceptionHandlerMiddleWare> logger; 
        public ExceptionHandlerMiddleWare(RequestDelegate Next , ILogger<ExceptionHandlerMiddleWare> logger)
        {
            next = Next;
            this.logger = logger; 
        }


        public async Task InvokeAsync  (HttpContext httpContext)
        {
            
            
               try
            {
                await next.Invoke(httpContext);
               

                if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var Proplem = new ProblemDetails()
                    {

                        Title = "Error Will Processing The Http Request EndPoint Not Found ",
                        Status = StatusCodes.Status404NotFound,
                        Detail = $" Endpoint {httpContext.Request.Path}  Not found ",
                        Instance = httpContext.Request.Path

                    }; 

                }



            } 
            catch (Exception ex)
            {

                logger.LogError(ex, "Something Went Wrong");

              
                var Problem = new ProblemDetails()
                {

                    Title  = "UnEcpected Error Occured" , 
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path ,
                   Status = ex switch
                   {
                       NotFoundException => StatusCodes.Status404NotFound,
                       _=> StatusCodes.Status500InternalServerError,
                   }

                                  
                };
                httpContext.Response.StatusCode = Problem.Status.Value;
               await httpContext.Response.WriteAsJsonAsync(Problem); 


            }



            
        }





    }
}
