using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;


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
                var reader = new WKTReader();
                Point result = (Point)reader.Read(point);
                result.SRID = 4326;
                bindingContext.Result = ModelBindingResult.Success(result);
                return Task.CompletedTask;
            }
            return Task.CompletedTask;
        }
    }

    public class EFModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context.Metadata.ModelType == typeof(Point))
            {
                return new DbGeographyModelBinder();
            }
            return null;
        }
    }
}
