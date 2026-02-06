namespace Entities.Exceptions
{
    public sealed  class PriceOutofRangeBadRequestException : BadRequestException
    {
        public PriceOutofRangeBadRequestException() : base("Maximum Price Should be less than 1000 and greater than 10")
        {

        }
    }
}