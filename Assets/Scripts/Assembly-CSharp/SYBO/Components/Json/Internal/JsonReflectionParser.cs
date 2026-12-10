using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Components.Json.Internal
{
	public static class JsonReflectionParser
	{
		public static string DateTimeFormatString = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFF'Z'";

		public static string DateTimeFormatString2 = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'";

		public static T Deserialize<T>(object json, JsonContext context = null)
		{
			if (context == null)
			{
				context = new JsonContext();
			}
			context.BeginDeserialize();
			object obj = RecursiveReadValue(typeof(T), json, context);
			context.EndDeserialize();
			return (T)obj;
		}

		public static object Serialize<T>(T obj, JsonContext context = null)
		{
			if (context == null)
			{
				context = new JsonContext();
			}
			context.BeginSerialize();
			object result = RecursiveWriteValue(obj, typeof(T), null, context);
			context.EndSerialize();
			return result;
		}

		public static object ReadReference(Type type, object value, JsonContext context)
		{
			if (value == null)
			{
				return null;
			}
			Type @interface;
			if ((@interface = ReflectionWrapper.GetInterface(type, typeof(IList<>))) != null)
			{
				JsonList jsonList = value as JsonList;
				if (jsonList == null)
				{
					jsonList = new JsonList();
					string[] array = value.ToString().Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						jsonList.Add(array[i].Trim());
					}
				}
				Type type2 = ReflectionWrapper.GetGenericArguments(@interface)[0];
				ConstructorInfo constructor = ReflectionWrapper.GetConstructor(type, new Type[1] { typeof(int) });
				IList list = ((constructor == null) ? (ReflectionWrapper.GetConstructor(type).Invoke(null) as IList) : (constructor.Invoke(new object[1] { jsonList.Count }) as IList));
				for (int j = 0; j < jsonList.Count; j++)
				{
					object value2 = ReadReference(type2, jsonList[j], context);
					if (list.Count > j)
					{
						list[j] = value2;
					}
					else
					{
						list.Add(value2);
					}
				}
				return list;
			}
			if (ReflectionWrapper.IsGenericType(type) && type.GetGenericTypeDefinition() == typeof(Dictionary<, >))
			{
				JsonDict jsonDict = value as JsonDict;
				if (jsonDict == null)
				{
					throw new FormatException(string.Format("Cannot translate value {0} to a Dictionary", value));
				}
				ConstructorInfo constructor2 = ReflectionWrapper.GetConstructor(type);
				IDictionary dictionary = constructor2.Invoke(null) as IDictionary;
				Type type3 = ReflectionWrapper.GetGenericArguments(type)[0];
				Type type4 = ReflectionWrapper.GetGenericArguments(type)[1];
				{
					foreach (KeyValuePair<string, object> item in jsonDict)
					{
						dictionary[DictionaryResolveKey(item.Key, type3, context)] = ReadReference(type4, item.Value, context);
					}
					return dictionary;
				}
			}
			if (!ReflectionWrapper.IsValueType(type))
			{
				return context.ObjectStore.Get(type, value);
			}
			SDebug.LogErrorFormat("Unsupported data type in Settings: {0}", type.FullName);
			return null;
		}

		public static object ReflectionDeserialize(Type objType, JsonDict json, JsonContext context)
		{
			JsonClassInfo jsonTypeReflection = JsonClassInfo.GetJsonTypeReflection(objType);
			object obj = jsonTypeReflection.Construct(context);
			JsonFieldInfo[] cachedSerializedFields = jsonTypeReflection.CachedSerializedFields;
			foreach (JsonFieldInfo jsonFieldInfo in cachedSerializedFields)
			{
				object obj2 = jsonFieldInfo.ReadValue(json);
				if (obj2 != null)
				{
					if (jsonFieldInfo.SerializeByKey)
					{
						context.RegisterSerializeByKeyReference(obj, jsonFieldInfo, obj2);
					}
					else
					{
						RecursiveReadField(obj, jsonFieldInfo.Field, obj2, context);
					}
				}
			}
			if (jsonTypeReflection.TypeHasKey)
			{
				context.ObjectStore.Set(objType, jsonTypeReflection.GetKey(obj), obj);
			}
			return obj;
		}

		public static JsonDict ReflectionSerialize(Type type, object obj, JsonContext context)
		{
			JsonDict jsonDict = new JsonDict();
			JsonClassInfo jsonTypeReflection = JsonClassInfo.GetJsonTypeReflection(type);
			if (jsonTypeReflection.TypeHasKey)
			{
				context.ObjectStore.Set(type, jsonTypeReflection.GetKey(obj), obj);
			}
			JsonFieldInfo[] cachedSerializedFields = jsonTypeReflection.CachedSerializedFields;
			foreach (JsonFieldInfo jsonFieldInfo in cachedSerializedFields)
			{
				jsonFieldInfo.WriteValue(RecursiveWriteValue(jsonFieldInfo.GetValue(obj), jsonFieldInfo.Field.FieldType, jsonFieldInfo, context), jsonDict);
			}
			return jsonDict;
		}

		private static object RecursiveWriteValue(object value, Type ft, JsonFieldInfo field, JsonContext context)
		{
			if (value == null)
			{
				return null;
			}
			if (ft == typeof(string))
			{
				return field.ToLimitedString(value);
			}
			if (ft == typeof(int) || ft == typeof(long) || ft == typeof(float) || ft == typeof(double) || ft == typeof(bool) || ft == typeof(JsonDict) || ft == typeof(JsonDict))
			{
				return value;
			}
			if (ft == typeof(DateTime))
			{
				return field.ToLimitedString(((DateTime)value).ToUniversalTime().ToString(DateTimeFormatString));
			}
			if (ft == typeof(Guid))
			{
				return field.ToLimitedString((Guid)value);
			}
			Type @interface;
			if ((@interface = ReflectionWrapper.GetInterface(ft, typeof(IList<>))) != null)
			{
				Type ft2 = ReflectionWrapper.GetGenericArguments(@interface)[0];
				IList list = value as IList;
				JsonList jsonList = new JsonList(list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					jsonList.Add(RecursiveWriteValue(list[i], ft2, field, context));
				}
				return jsonList;
			}
			if ((@interface = ReflectionWrapper.GetInterface(ft, typeof(IDictionary<, >))) != null)
			{
				Type type = ReflectionWrapper.GetGenericArguments(@interface)[0];
				Type ft3 = ReflectionWrapper.GetGenericArguments(@interface)[1];
				IDictionary dictionary = value as IDictionary;
				JsonDict jsonDict = new JsonDict();
				{
					foreach (DictionaryEntry item in dictionary)
					{
						jsonDict[GetKey(item.Key, type)] = RecursiveWriteValue(item.Value, ft3, field, context);
					}
					return jsonDict;
				}
			}
			if (ReflectionWrapper.IsEnum(ft))
			{
				if (field != null && field.EnumAsString)
				{
					return field.ToLimitedString(value);
				}
				return (int)value;
			}
			if (field != null && field.SerializeByKey)
			{
				object key = field.GetKey(value);
				context.RegisterSerializeByKeyReference(value, field, key);
				return key;
			}
			return RecursiveWriteObject(value, context);
		}

		private static string GetKey(object obj, Type type)
		{
			JsonClassInfo jsonTypeReflection = JsonClassInfo.GetJsonTypeReflection(type);
			if (jsonTypeReflection.TypeHasKey)
			{
				return jsonTypeReflection.GetKey(obj);
			}
			return obj.ToString();
		}

		private static JsonDict RecursiveWriteObject(object obj, JsonContext context)
		{
			Type type = obj.GetType();
			if (context.CustomSerializers.HasSerializer(type))
			{
				return context.CustomSerializers.Serialize(type, obj, context);
			}
			return ReflectionSerialize(type, obj, context);
		}

		private static object RecursiveReadValue(Type type, object value, JsonContext context)
		{
			if (value == null)
			{
				return null;
			}
			if (type == typeof(int))
			{
				if (value is int)
				{
					return value;
				}
				return Convert.ToInt32(value);
			}
			if (type == typeof(long))
			{
				if (value is long)
				{
					return value;
				}
				return Convert.ToInt64(value);
			}
			if (type == typeof(float))
			{
				if (value is float)
				{
					return value;
				}
				return Convert.ToSingle(value);
			}
			if (type == typeof(double))
			{
				if (value is double)
				{
					return value;
				}
				return Convert.ToDouble(value);
			}
			if (type == typeof(bool))
			{
				if (value is bool)
				{
					return value;
				}
				throw new FormatException(string.Format("Cannot translate value {0} to a bool", value));
			}
			if (type == typeof(string))
			{
				if (value is string)
				{
					return value;
				}
				return value.ToString();
			}
			if (type == typeof(JsonList))
			{
				if (value is JsonList)
				{
					return value;
				}
				throw new FormatException(string.Format("Cannot translate value {0} to a JsonList", value));
			}
			if (type == typeof(JsonDict))
			{
				if (value is JsonDict)
				{
					return value;
				}
				throw new FormatException(string.Format("Cannot translate value {0} to a JsonDict", value));
			}
			Type @interface;
			if ((@interface = ReflectionWrapper.GetInterface(type, typeof(IList<>))) != null)
			{
				JsonList jsonList = value as JsonList;
				if (jsonList == null)
				{
					jsonList = new JsonList();
					string[] array = value.ToString().Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						jsonList.Add(array[i].Trim());
					}
				}
				Type type2 = ReflectionWrapper.GetGenericArguments(@interface)[0];
				ConstructorInfo constructor = ReflectionWrapper.GetConstructor(type, new Type[1] { typeof(int) });
				IList list = ((constructor == null) ? (ReflectionWrapper.GetConstructor(type).Invoke(null) as IList) : (constructor.Invoke(new object[1] { jsonList.Count }) as IList));
				for (int j = 0; j < jsonList.Count; j++)
				{
					object value2 = RecursiveReadValue(type2, jsonList[j], context);
					if (list.Count > j)
					{
						list[j] = value2;
					}
					else
					{
						list.Add(value2);
					}
				}
				return list;
			}
			if (ReflectionWrapper.IsGenericType(type) && type.GetGenericTypeDefinition() == typeof(Dictionary<, >))
			{
				JsonDict jsonDict = value as JsonDict;
				if (jsonDict == null)
				{
					throw new FormatException(string.Format("Cannot translate value {0} to a Dictionary", value));
				}
				ConstructorInfo constructor2 = ReflectionWrapper.GetConstructor(type);
				IDictionary dictionary = constructor2.Invoke(null) as IDictionary;
				Type type3 = ReflectionWrapper.GetGenericArguments(type)[0];
				Type type4 = ReflectionWrapper.GetGenericArguments(type)[1];
				{
					foreach (KeyValuePair<string, object> item in jsonDict)
					{
						dictionary[DictionaryResolveKey(item.Key, type3, context)] = RecursiveReadValue(type4, item.Value, context);
					}
					return dictionary;
				}
			}
			if (type == typeof(DateTime))
			{
				string text = value as string;
				if (text == null)
				{
					throw new FormatException(string.Format("Cannot translate value {0} to a DateTime", value));
				}
				DateTime result;
				if (!DateTime.TryParseExact(text, DateTimeFormatString, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result) && !DateTime.TryParseExact(text, DateTimeFormatString2, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out result))
				{
					Debug.Log(text);
					Debug.Log(DateTimeFormatString);
					Debug.Log(DateTimeFormatString2);
				}
				return result;
			}
			if (type == typeof(Guid))
			{
				string text2 = value as string;
				if (text2 == null)
				{
					throw new FormatException(string.Format("Cannot translate value {0} to a DateTime", value));
				}
				return new Guid(text2);
			}
			if (ReflectionWrapper.IsEnum(type))
			{
				if (value is string)
				{
					return Enum.Parse(type, (string)value, true);
				}
				if (value is int)
				{
					return value;
				}
				return Convert.ToInt32(value);
			}
			JsonDict jsonDict2 = value as JsonDict;
			if (jsonDict2 == null)
			{
				throw new FormatException(string.Format("Cannot translate value {0} to a {1}", value, type));
			}
			return RecursiveReadObject(type, jsonDict2, context);
		}

		private static object DictionaryResolveKey(string key, Type type, JsonContext context)
		{
			JsonClassInfo jsonTypeReflection = JsonClassInfo.GetJsonTypeReflection(type);
			if (jsonTypeReflection.TypeHasKey)
			{
				return context.ObjectStore.Get(type, key);
			}
			if (ReflectionWrapper.IsEnum(type))
			{
				try
				{
					return Enum.Parse(type, key);
				}
				catch (ArgumentException)
				{
					return Enum.ToObject(type, int.Parse(key));
				}
			}
			return Convert.ChangeType(key, type);
		}

		private static void RecursiveReadField(object obj, FieldInfo field, object jsonValue, JsonContext context)
		{
			field.SetValue(obj, RecursiveReadValue(field.FieldType, jsonValue, context));
		}

		private static object RecursiveReadObject(Type objType, JsonDict json, JsonContext context)
		{
			object obj = ((!context.CustomSerializers.HasSerializer(objType)) ? ReflectionDeserialize(objType, json, context) : context.CustomSerializers.Deserialize(objType, json, context));
			ISerializationCallbackReceiver serializationCallbackReceiver = obj as ISerializationCallbackReceiver;
			if (serializationCallbackReceiver != null)
			{
				context.RegisterSerializationCallBack(serializationCallbackReceiver);
			}
			return obj;
		}
	}
}
