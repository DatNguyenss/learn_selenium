namespace SeleniumCsharpBasics.Utils;

public static class RetryHelper
{
    public static bool Retry(Action action, int maxRetry = 3, int delayMs = 1000, Action<Exception, int>? onError = null)
    {
        for (var attempt = 1; attempt <= maxRetry; attempt++)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                onError?.Invoke(ex, attempt);
                if (attempt >= maxRetry)
                    return false;

                Thread.Sleep(delayMs);
            }
        }

        return false;
    }
}
