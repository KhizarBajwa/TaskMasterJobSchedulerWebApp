namespace Presentation.Jobs;
public static class DemoMode
{
#if DEMO
    public static bool Enabled => true;
#else
    public static bool Enabled => false;
#endif
}
