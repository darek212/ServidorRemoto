namespace ProyecoDeAplicaciones
{
    public static class ServiceHelper
    {
        public static T GetService<T>() =>
            Current.GetRequiredService<T>();

        public static IServiceProvider Current =>
            IPlatformApplication.Current.Services;
    }
}
