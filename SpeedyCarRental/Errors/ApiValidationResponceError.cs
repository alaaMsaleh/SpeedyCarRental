namespace SpeedyCarRental.Errors
{
    public class ApiValidationResponceError : ApiResponceError
    {
        public ApiValidationResponceError() : base(400)
        {
            Message = new List<string>();
        }

        public IEnumerable<string> Message { get; set; }
    }
}
