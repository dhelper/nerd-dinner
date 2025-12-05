using System;
using System.Collections.Generic;
using Microsoft.SqlServer.Types;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;


namespace NerdDinner
{
    public class DbGeographyModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (valueProviderResult != ValueProviderResult.None)
            {
                string[] latLongStr = valueProviderResult.FirstValue.Split(',');
                string point = string.Format("POINT ({0} {1})", latLongStr[1], latLongStr[0]);
                //4326 format puts LONGITUDE first then LATITUDE
                SqlGeography result = SqlGeography.STGeomFromText(new System.Data.SqlTypes.SqlChars(point), 4326);
                bindingContext.Result = ModelBindingResult.Success(result);
            }
            else
            {
                bindingContext.Result = ModelBindingResult.Failed();
            }
            return Task.CompletedTask;
        }
    }

    public class EFModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context.Metadata.ModelType == typeof(SqlGeography))
            {
                return new DbGeographyModelBinder();
            }
            return null;
        }
    }
}
