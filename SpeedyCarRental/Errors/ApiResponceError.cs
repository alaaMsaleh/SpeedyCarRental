
using Microsoft.AspNetCore.Http;

namespace SpeedyCarRental.Errors
{
    public class ApiResponceError
    {
        public ApiResponceError(int stateCode , string? message = null)
        {
            StatusCode = stateCode;
            Message = message ?? GetMessageDefault(StatusCode);
        }

        private string? GetMessageDefault(int StatusCode)
        {

            return StatusCode switch
            {

                400 => "A Bad Request",
                401 => "Authorized , you are not",
                404 => "Resource was not fount :(",
                500 => "Error are the Path to dark side , Errors lead to anger , anger leads to hate, Hate leads Career Change!!!",
                _ => null
            };


        }

        public int StatusCode { get; set; }

        public string? Message { get; set; }
    }
}
