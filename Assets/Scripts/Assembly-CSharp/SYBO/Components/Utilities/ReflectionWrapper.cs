using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;

namespace SYBO.Components.Utilities
{
	public static class ReflectionWrapper
	{
		public static IEnumerable<object> GetCustomAttributes(Type type, bool inherit)
		{
			return type.GetCustomAttributes(inherit);
		}

		public static Attribute GetCustomAttribute(Type type, Type attributeType)
		{
			return Attribute.GetCustomAttribute(type, attributeType);
		}

		public static MethodInfo GetMethod(Type type, string methodName, BindingFlags bindingFlags)
		{
			return type.GetMethod(methodName, bindingFlags);
		}

		public static ConstructorInfo GetConstructor(Type type)
		{
			return type.GetConstructor(Type.EmptyTypes);
		}

		public static ConstructorInfo GetConstructor(Type type, Type[] types)
		{
			return type.GetConstructor(types);
		}

		public static object GetUninitializedObject(Type type)
		{
			return FormatterServices.GetUninitializedObject(type);
		}

		public static FieldInfo[] GetFields(Type type, BindingFlags bindingFlags)
		{
			return type.GetFields(bindingFlags);
		}

		public static Type GetInterface(Type type, Type interfaceType)
		{
			return type.GetInterface(interfaceType.FullName);
		}

		public static Type[] GetGenericArguments(Type type)
		{
			return type.GetGenericArguments();
		}

		public static bool IsPrimitive(Type type)
		{
			return type.IsPrimitive;
		}

		public static bool IsGenericType(Type type)
		{
			return type.IsGenericType;
		}

		public static bool IsValueType(Type type)
		{
			return type.IsValueType;
		}

		public static bool IsEnum(Type type)
		{
			return type.IsEnum;
		}

		public static Assembly GetAssembly(Type type)
		{
			return type.Assembly;
		}

		public static Type[] GetTypes(Assembly assembly)
		{
			return assembly.GetTypes();
		}

		internal static Type GetBaseType(Type type)
		{
			return type.BaseType;
		}
	}
}
