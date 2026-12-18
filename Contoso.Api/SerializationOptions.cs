using Contoso.Domain.Entities;
using LogicBuilder.App.Bsl.Business.Responses;
using LogicBuilder.App.Utils.Json;
using LogicBuilder.Domain.Json;
using LogicBuilder.Expressions.Utils.Json;
using System.Text.Json;

namespace Contoso.Api
{
    public static class SerializationOptions
    {
        private static JsonSerializerOptions? _default;
        public static JsonSerializerOptions Default
        {
            get
            {
                if (_default != null)
                    return _default;

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                options.Converters.Add(new DescriptorConverter());
                options.Converters.Add(new ModelConverter(typeof(StudentModel).Assembly));
                options.Converters.Add(new ObjectConverter(typeof(WeatherForecast).Assembly, typeof(DescriptorConverter).Assembly, typeof(StudentModel).Assembly, typeof(GetListResponse).Assembly, typeof(string).Assembly));

                _default = options;

                return _default;
            }
        }
    }
}
