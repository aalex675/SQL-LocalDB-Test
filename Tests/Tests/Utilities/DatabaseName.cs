namespace Tests.Utilities
{
    public static class DatabaseName
    {
#if NET48
        public static string DatabaseNamePrefix = "Tests.SQLLocalDBTest.NET48.";
#else
        public static string DatabaseNamePrefix = "Tests.SQLLocalDBTest.NET10.";
#endif
    }
}