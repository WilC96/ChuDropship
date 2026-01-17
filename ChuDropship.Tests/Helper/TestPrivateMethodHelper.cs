using System.Reflection;

namespace ChuDropship.Tests.Helper;

public static class TestPrivateMethodHelper
{
    public static TReturn? CallPrivateMethod<TInstance, TReturn>(
    TInstance instance,
    string methodName,
    object[] parameters)
    {
        try
        {
            var type = instance?.GetType();
            var bindingAttr = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

            var method = (type?.GetMethod(methodName, bindingAttr)) ?? throw new ArgumentException($"Method '{methodName}' not found.", nameof(methodName));

            return (TReturn?)method?.Invoke(instance, parameters);
        }
        catch (ArgumentException)
        {
            // can log
            return default;
        }
        catch (Exception)
        {
            return default;
        }
    }
}
