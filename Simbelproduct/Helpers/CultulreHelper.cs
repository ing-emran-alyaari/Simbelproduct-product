namespace Simbelproduct.Helpers
{
    public static class CultulreHelper
    {

        public static bool IsRightToLeft()
        {

            return Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft;
        }
    }
}
