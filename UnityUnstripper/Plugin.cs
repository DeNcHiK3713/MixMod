using BepInEx;
using BepInEx.Logging;
using Mono.Cecil;
using System.Collections.Generic;

namespace UnityUnstripper
{
    public static class UnityCursorPatcher
    {
        public static IEnumerable<string> TargetDLLs { get; } = ["UnityEngine.CoreModule.dll"];

        public static void Patch(AssemblyDefinition assembly)
        {
            var type = assembly.MainModule.GetType("UnityEngine.Cursor");
            if (type == null)
            {
                return;
            }

            MethodDefinition methodDefinition = null;
            for (int i = 0; i < type.Methods.Count; i++)
            {
                var method = type.Methods[i];
                if (method.Name == "get_visible" && method.Parameters.Count == 0)
                {
                    methodDefinition = method;
                    break;
                }
            }

            if (methodDefinition == null)
            {
                methodDefinition = new("get_visible",
                                       MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig | MethodAttributes.SpecialName,
                                       assembly.MainModule.TypeSystem.Boolean)
                {
                    ImplAttributes = MethodImplAttributes.InternalCall
                };
                type.Methods.Add(methodDefinition);
            }

            PropertyDefinition propertyDefinition = null;
            for (int j = 0; j < type.Properties.Count; j++)
            {
                if (type.Properties[j].Name == "visible")
                {
                    propertyDefinition = type.Properties[j];
                    break;
                }
            }
            if (propertyDefinition == null)
            {
                propertyDefinition = new("visible",
                                         PropertyAttributes.None,
                                         assembly.MainModule.TypeSystem.Boolean);
                type.Properties.Add(propertyDefinition);
            }

            propertyDefinition.GetMethod ??= methodDefinition;
        }
    }
}
