using APIUI.Utilities.Formatters;

namespace APIUI.Extensions
{
    public static class IMvcBuilderExtensionsBuilder
    {
        public static IMvcBuilder AddCustomCsvFormatter(this IMvcBuilder builder)
        {
            return builder.AddMvcOptions(config =>
             {
                 config.OutputFormatters.Add(new CvOutputFormatter());
             });
        }
    }
}