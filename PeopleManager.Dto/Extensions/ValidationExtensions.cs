using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Dto.Extensions
{
    public static class ValidationExtensions
    {
        public static ServiceResult<FunctionResult> Validate(this FunctionRequest request)
        {
            var serviceResult = new ServiceResult<FunctionResult>();

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                serviceResult.Required(nameof(request.Name));
            }

            return serviceResult;
        }

        public static ServiceResult<PersonResult> Validate(this PersonRequest request)
        {
            var serviceResult = new ServiceResult<PersonResult>();

            if (string.IsNullOrWhiteSpace(request.FirstName))
            {
                serviceResult.Required(nameof(request.FirstName));
            }

            if (string.IsNullOrWhiteSpace(request.LastName))
            {
                serviceResult.Required(nameof(request.LastName));
            }

            return serviceResult;
        }
    }
}
