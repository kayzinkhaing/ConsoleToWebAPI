using Microsoft.AspNetCore.Mvc.ModelBinding;
using ConsoleToWebAPI.Models;

namespace ConsoleToWebAPI
{
    public class CustomBinderCountryDetails : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            var query = bindingContext.HttpContext.Request.Query;

            if (query.TryGetValue("country", out var value))
            {
                var data = value.ToString().Split(',');

                var model = new CountriesModel
                {
                    Name = data.Length > 0 ? data[0] : "",
                };

                bindingContext.Result = ModelBindingResult.Success(model);
            }

            return Task.CompletedTask;
        }
    }
}