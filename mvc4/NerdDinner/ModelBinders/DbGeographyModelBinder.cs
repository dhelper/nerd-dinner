using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.SqlServer.Types;


namespace NerdDinner
{
    public class DbGeographyModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (valueProviderResult != ValueProviderResult.None)
            {
                bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);

                var value = valueProviderResult.FirstValue;
                if (!string.IsNullOrEmpty(value))
                {
                    string[] latLongStr = value.Split(',');
                    string point = string.Format("POINT ({0} {1})", latLongStr[1], latLongStr[0]);
                    //4326 format puts LONGITUDE first then LATITUDE
                    SqlGeography result = SqlGeography.STGeomFromText(new System.Data.SqlTypes.SqlChars(point), 4326);
                    bindingContext.Result = ModelBindingResult.Success(result);
                    return Task.CompletedTask;
                }
            }

            return Task.CompletedTask;
        }
    }

    public class EFModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (context.Metadata.ModelType == typeof(SqlGeography))
            {
                return new DbGeographyModelBinder();
            }
            return null;
        }
    }
}
