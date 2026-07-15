using System;
using System.Linq;
using System.Reflection;

public static class Program
{
    public static int Main()
    {
        int passed = 0;
        int failed = 0;

        MethodInfo[] tests = Assembly.GetExecutingAssembly()
            .GetTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Where(method => method.GetParameters().Length == 0)
            .Where(method => method.GetCustomAttribute<CoreTestAttribute>() != null)
            .OrderBy(method => method.DeclaringType.FullName)
            .ThenBy(method => method.Name)
            .ToArray();

        foreach (MethodInfo test in tests)
        {
            CoreTestAttribute attribute = test.GetCustomAttribute<CoreTestAttribute>();

            try
            {
                test.Invoke(null, null);
                Console.WriteLine("PASS " + attribute.DisplayName);
                passed++;
            }
            catch (TargetInvocationException exception) when (exception.InnerException != null)
            {
                Console.WriteLine("FAIL " + attribute.DisplayName + ": " + exception.InnerException.Message);
                failed++;
            }
            catch (Exception exception)
            {
                Console.WriteLine("FAIL " + attribute.DisplayName + ": " + exception.Message);
                failed++;
            }
        }

        Console.WriteLine(passed + " passed, " + failed + " failed");
        return failed == 0 ? 0 : 1;
    }
}
