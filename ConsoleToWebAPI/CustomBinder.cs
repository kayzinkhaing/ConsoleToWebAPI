using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ConsoleToWebAPI
{
    public class CustomBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            var query = bindingContext.HttpContext.Request.Query;

            if (query.TryGetValue("countries", out var countryValues))
            {
                var countries = countryValues.ToString().Split('|');

                bindingContext.Result = ModelBindingResult.Success(countries);
            }

            return Task.CompletedTask;
        }
    }
}