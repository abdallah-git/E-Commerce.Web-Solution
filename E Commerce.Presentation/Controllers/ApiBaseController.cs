using E_Commerce.Shared.CommonResult;
using Microsoft.AspNetCore.Components.Forms.Mapping;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ApiBaseController : ControllerBase
    {


        // Handle Request Without Value 
        // if Result is success return No content 204 
        // if Result is fail return problem with statuscode with Error Details
        // 


        protected IActionResult HandleResult (Result result)
        {
            if (result.IsSuccess)
                return NoContent();
            else
                  return HandleProblem(result.Errors); 

            
        }



        // Handle Request With Value 
        // if Result is success return Ok 200 
        // if Result is fail return problem with statuscode with Error Details


     protected ActionResult<TValue> HandleResult<TValue> (Result<TValue> result)
        {

            if (result.IsSuccess)
                return Ok(result.Value);
            else
                return HandleProblem(result.Errors);


        }




        protected string GetEmailFromToken () => User.FindFirstValue(ClaimTypes.Email)!;



        private ActionResult HandleProblem(IReadOnlyList<Error> errors)
        {

         
            if (errors.Count == 0)
                return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "UnExpected Error Occur");
         
            if (errors.All(e => e.Type == ErrorType.Validation))
                return HandleValidationProblem(errors);

            return HandleSingleErrorProblem(errors[0]); 

       

        }


        private ActionResult HandleSingleErrorProblem (Error error)
        {
            return Problem(

                title: error.Code,
                detail: error.Description,
                type: error.Type.ToString(),
                statusCode: MapErrorTypeToStatusCode(error.Type)
                ); 

        }

        private static int MapErrorTypeToStatusCode(ErrorType errorType) => errorType switch
        {

            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthrized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.InvalidCrendentials => StatusCodes.Status401Unauthorized,
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError

        }; 


        private ActionResult HandleValidationProblem (IReadOnlyList<Error> errors )
        {

            var modelState = new ModelStateDictionary(); 

            foreach (var error in errors) 
                modelState.AddModelError(error.Code, error.Description);

            return ValidationProblem(modelState); 
               
            
        }


    }
}
