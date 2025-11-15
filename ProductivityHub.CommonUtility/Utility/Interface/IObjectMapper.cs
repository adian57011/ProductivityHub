
namespace ProductivityHub.CommonUtility.Utility.Interface
{
    public interface IObjectMapper
    {
        TDestination Map<TSource, TDestination>(TSource source) where TDestination : new();
        List<TDestination> MapList<TSource, TDestination>(IEnumerable<TSource> list) where TDestination : new();
    }
}
