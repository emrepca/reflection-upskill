using System.Reflection;

[assembly: CLSCompliant(true)]

namespace Reflection
{
    public static class ReflectionOperations
    {
        public static string GetTypeName(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType().Name;
            }
        }

        public static string GetFullTypeName<T>()
        {
            return typeof(T).FullName!;
        }

        public static string GetAssemblyQualifiedName<T>()
        {
            return typeof(T).AssemblyQualifiedName!;
        }

        public static string[] GetPrivateInstanceFields(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType()
                                .GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                                .Select(f => f.Name)
                                .ToArray();
            }
        }

        public static string[] GetPublicStaticFields(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType()
                                .GetFields(BindingFlags.Public | BindingFlags.Static)
                                .Select(f => f.Name)
                                .ToArray();
            }
        }

        public static string?[] GetInterfaceDataDetails(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType()
                .GetInterfaces()
                .Select(i => i.FullName)
                .ToArray();
            }
        }

        public static string?[] GetConstructorsDataDetails(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType()
                .GetConstructors()
                .Select(c => c.ToString())
                .ToArray();
            }
        }

        public static string?[] GetTypeMembersDataDetails(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType()
                                .GetMembers()
                                .Select(m => m.ToString())
                                .ToArray();
            }
        }

        public static string?[] GetMethodDataDetails(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType()
                                .GetMethods()
                                .Select(m => m.ToString())
                                .ToArray();
            }
        }

        public static string?[] GetPropertiesDataDetails(object obj)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }
            else
            {
                return obj.GetType()
                            .GetProperties()
                            .Select(p => p.ToString())
                            .ToArray();
            }
        }
    }
}
