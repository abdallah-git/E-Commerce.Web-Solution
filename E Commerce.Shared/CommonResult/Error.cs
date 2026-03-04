using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.CommonResult
{
    public class Error
    {

        public Error(string code , string description , ErrorType type)
        {
            Code = code;
            Description = description;
            Type = type; 
        }



        public string Code { get;  }

        public string Description { get;  } 

        public ErrorType Type { get;  }





        // static factory method to create error 



        public static Error Failure (string code = "Genral.Failure", string description = "Genral Failure Has Occured" )
        {
            return new Error(code, description, ErrorType.Failure); 
        }

        public static Error Validation(string code = "Genral.Validation", string description = "Validation Error Has Occured")
        {
            return new Error(code, description, ErrorType.Validation);
        }

        public static Error NotFound(string code = "Genral.NotFound", string description = "The Request Resource Has Not Found")
        {
            return new Error(code, description, ErrorType.NotFound);
        }
        public static Error Unauthrized(string code = "Genral.Failure", string description = "You are not Authrized")
        {
            return new Error(code, description, ErrorType.Unauthrized);
        }
        public static Error ForBidden(string code = "Genral.Failure", string description = "You do not have Permissions")
        {
            return new Error(code, description, ErrorType.Forbidden);
        }


        public static Error InvalidCrendentials(string code = "Genral.Failure", string description = "Genral Failure Has Occured")
        {
            return new Error(code, description, ErrorType.InvalidCrendentials);
        }









    }
}
