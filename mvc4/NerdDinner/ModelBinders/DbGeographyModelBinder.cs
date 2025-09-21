using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Threading.Tasks;


namespace NerdDinner
{
    public class DbGeographyModelBinder : Microsoft.AspNetCore.Mvc.ModelBinding.IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (valueProviderResult != ValueProviderResult.None)
            {
                string[] latLongStr = valueProviderResult.FirstValue.Split(',');
                var factory = new GeometryFactory(new PrecisionModel(), 4326);
                var reader = new WKTReader(factory);
                string point = string.Format("POINT ({0} {1})", latLongStr[1], latLongStr[0]);
                //4326 format puts LONGITUDE first then LATITUDE
                var result = reader.Read(point);
                bindingContext.Result = ModelBindingResult.Success(result);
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
