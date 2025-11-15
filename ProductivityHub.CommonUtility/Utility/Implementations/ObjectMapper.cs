using ProductivityHub.CommonUtility.Utility.Interface;
using System.Reflection;

namespace ProductivityHub.CommonUtility.Utility.Implementations
{
    public class ObjectMapper : IObjectMapper
    {
        public TDestination Map<TSource, TDestination>(TSource source) where TDestination : new()
        {
            if (source == null) throw new ArgumentNullException(nameof(source));

            TDestination destination = new();

            var sourceProps = typeof(TSource).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var destProps = typeof(TDestination).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var destProp in destProps)
            {
                var sourceProp = sourceProps
                    .FirstOrDefault(sp => sp.Name.Equals(destProp.Name, StringComparison.OrdinalIgnoreCase));

                if (sourceProp == null || !destProp.CanWrite)
                    continue;

                var value = sourceProp.GetValue(source);
                if (value == null)
                    continue;

                if (destProp.PropertyType == sourceProp.PropertyType)
                {
                    destProp.SetValue(destination, value);
                }
            }

            return destination;
        }

        public List<TDestination> MapList<TSource, TDestination>(IEnumerable<TSource> list) where TDestination : new()
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            return list.Select(item => Map<TSource, TDestination>(item)).ToList();
        }
    }
}
