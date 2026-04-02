using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HotelReservationsManager
{
    /// <summary>
    /// Custom model binder for DateOnly type.
    /// Required because ASP.NET Core does not bind DateOnly from HTML date inputs by default.
    /// </summary>
    public class DateOnlyModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;

            if (string.IsNullOrWhiteSpace(value))
            {
                bindingContext.Result = ModelBindingResult.Success(default(DateOnly));
                return Task.CompletedTask;
            }

            if (DateOnly.TryParse(value, out var date))
            {
                bindingContext.Result = ModelBindingResult.Success(date);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(
                    bindingContext.ModelName,
                    $"Invalid date format: {value}");
            }

            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Provider that registers DateOnlyModelBinder for all DateOnly and DateOnly? properties.
    /// </summary>
    public class DateOnlyModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            if (context.Metadata.ModelType == typeof(DateOnly) ||
                context.Metadata.ModelType == typeof(DateOnly?))
            {
                return new DateOnlyModelBinder();
            }

            return null;
        }
    }
}
