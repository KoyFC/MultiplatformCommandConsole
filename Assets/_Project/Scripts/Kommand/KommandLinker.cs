using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine.Assemblies;

public static class KommandLinker
{
    private const BindingFlags METHOD_FLAGS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    // Invalid or duplicated handlers are skipped and reported in errors
    public static Dictionary<string, Action<KommandContext>> LinkHandlers(out List<KommandLinkError> errors)
    {
        Dictionary<string, Action<KommandContext>> handlers = new Dictionary<string, Action<KommandContext>>();
        errors = new List<KommandLinkError>();

        foreach (MethodInfo method in GetKommandMethods())
        {
            string commandId = method.GetCustomAttribute<KommandAttribute>().CommandId.ToLowerInvariant();
            string methodName = GetMethodName(method);

            if (!HasValidSignature(method))
            {
                errors.Add(new KommandLinkError($"{methodName} must be 'static void (KommandContext)'.", method));
                continue;
            }

            if (handlers.TryGetValue(commandId, out Action<KommandContext> existingHandler))
            {
                errors.Add(new KommandLinkError($"[Kommand(\"{commandId}\")] is defined on {GetMethodName(existingHandler.Method)} and {methodName}.", method));
                continue;
            }

            handlers.Add(commandId, (Action<KommandContext>)Delegate.CreateDelegate(typeof(Action<KommandContext>), method));
        }

        return handlers;
    }

    // Only Kommand's own assembly and the ones that reference it can contain handlers
    private static IEnumerable<MethodInfo> GetKommandMethods()
    {
        Assembly kommandAssembly = typeof(KommandAttribute).Assembly;
        string kommandAssemblyName = kommandAssembly.GetName().Name;

        foreach (Assembly assembly in CurrentAssemblies.GetLoadedAssemblies())
        {
            if (assembly != kommandAssembly && !assembly.GetReferencedAssemblies().Any(reference => reference.Name == kommandAssemblyName))
                continue;

            foreach (Type type in GetLoadableTypes(assembly))
            {
                foreach (MethodInfo method in type.GetMethods(METHOD_FLAGS))
                {
                    if (method.IsDefined(typeof(KommandAttribute), false))
                        yield return method;
                }
            }
        }
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.Where(type => type != null);
        }
    }

    private static bool HasValidSignature(MethodInfo method)
    {
        ParameterInfo[] parameters = method.GetParameters();

        return method.IsStatic
            && method.ReturnType == typeof(void)
            && parameters.Length == 1
            && parameters[0].ParameterType == typeof(KommandContext);
    }

    private static string GetMethodName(MethodInfo method)
    {
        return $"{method.DeclaringType.Name}.{method.Name}";
    }
}
