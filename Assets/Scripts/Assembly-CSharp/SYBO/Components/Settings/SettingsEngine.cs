using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SYBO.Components.Json;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Components.Settings
{
	public static class SettingsEngine
	{
		private static bool loaded = false;

		private static readonly string RootResourceName = "SyboSettings";

		private static readonly string ResourcesLoadPath = "Settings/{0}";

		private static Dictionary<Type, FieldInfo[]> _cachedSerializedFields = new Dictionary<Type, FieldInfo[]>();

		private static Dictionary<Type, FieldInfo[]> _cachedSerializedReleaseFields = new Dictionary<Type, FieldInfo[]>();

		public static void Reload()
		{
			loaded = false;
			Load();
		}

		public static void Load()
		{
			if (!loaded)
			{
				loaded = true;
				TextAsset textAsset = Resources.Load<TextAsset>(string.Format(ResourcesLoadPath, RootResourceName));
				if (textAsset != null)
				{
					JsonDict json = JsonDict.Deserialize(textAsset.text);
					Load(typeof(StaticSettings), json);
				}
				else
				{
					JsonDict json2 = new JsonDict();
					Load(typeof(StaticSettings), json2);
				}
			}
		}

		public static void Save()
		{
		}

		public static void Backup()
		{
		}

		public static void Restore()
		{
		}

		public static FieldInfo[] GetAllSerializedFields(Type settingsType)
		{
			Dictionary<Type, FieldInfo[]> dictionary = ((!StaticSettings.Runtime.IsFinalBuild) ? _cachedSerializedFields : _cachedSerializedReleaseFields);
			FieldInfo[] value;
			if (!dictionary.TryGetValue(settingsType, out value))
			{
				FieldInfo[] fields = ReflectionWrapper.GetFields(settingsType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				List<FieldInfo> list = new List<FieldInfo>(fields.Length);
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					if (ShouldSerializeField(fieldInfo))
					{
						list.Add(fieldInfo);
					}
				}
				value = list.ToArray();
				dictionary.Add(settingsType, value);
			}
			return value;
		}

		public static FieldInfo[] GetAllSerializedFieldsStatic(Type settingsType)
		{
			Dictionary<Type, FieldInfo[]> dictionary = ((!StaticSettings.Runtime.IsFinalBuild) ? _cachedSerializedFields : _cachedSerializedReleaseFields);
			FieldInfo[] value;
			if (!dictionary.TryGetValue(settingsType, out value))
			{
				FieldInfo[] fields = ReflectionWrapper.GetFields(settingsType, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				List<FieldInfo> list = new List<FieldInfo>(fields.Length);
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					if (ShouldSerializeField(fieldInfo))
					{
						list.Add(fieldInfo);
					}
				}
				value = list.ToArray();
				dictionary.Add(settingsType, value);
			}
			return value;
		}

		private static void Load(Type settingsType, JsonDict json)
		{
			if (json == null)
			{
				json = new JsonDict();
			}
			FieldInfo[] allSerializedFieldsStatic = GetAllSerializedFieldsStatic(settingsType);
			FieldInfo[] array = allSerializedFieldsStatic;
			foreach (FieldInfo field in array)
			{
				RecursiveReadField(null, field, json);
			}
		}

		private static void RecursiveReadField(object obj, FieldInfo field, JsonDict json)
		{
			Type fieldType = field.FieldType;
			if (json.ContainsKey(field.Name) || ((ICollection<object>)field.GetCustomAttributes(typeof(SerializeFileAttribute), false)).Count > 0)
			{
				if (fieldType == typeof(int))
				{
					field.SetValue(obj, json.GetInt(field.Name));
				}
				else if (fieldType == typeof(float))
				{
					field.SetValue(obj, json.GetFloat(field.Name));
				}
				else if (fieldType == typeof(double))
				{
					field.SetValue(obj, json.GetDouble(field.Name, 0.0));
				}
				else if (fieldType == typeof(bool))
				{
					field.SetValue(obj, json.GetBool(field.Name));
				}
				else if (fieldType == typeof(string))
				{
					field.SetValue(obj, json.GetString(field.Name, string.Empty));
				}
				else if (fieldType == typeof(Type))
				{
					Type objType = (Type)field.GetValue(obj);
					JsonDict typeJson = GetTypeJson(field, json);
					RecursiveReadObject(null, objType, typeJson);
				}
				else if (fieldType == typeof(JsonDict))
				{
					field.SetValue(obj, json.GetDict(field.Name));
				}
				else if (ReflectionWrapper.IsGenericType(fieldType) && fieldType.GetGenericTypeDefinition() == typeof(Dictionary<, >))
				{
					IDictionary dictionary = field.GetValue(obj) as IDictionary;
					if (dictionary == null)
					{
						ConstructorInfo constructor = ReflectionWrapper.GetConstructor(fieldType);
						dictionary = constructor.Invoke(null) as IDictionary;
						field.SetValue(obj, dictionary);
					}
					JsonDict dict = json.GetDict(field.Name);
					Type type = fieldType.GetGenericArguments()[1];
					ConstructorInfo constructor2 = ReflectionWrapper.GetConstructor(type);
					if (fieldType.GetGenericArguments()[0] == typeof(string))
					{
						foreach (string key in dict.Keys)
						{
							object obj2 = constructor2.Invoke(null);
							RecursiveReadObject(obj2, type, dict.GetDict(key));
							dictionary[key] = obj2;
						}
						return;
					}
					SDebug.LogError("Unsupported Dictionary in Settings: " + fieldType.FullName);
				}
				else if (fieldType.IsArray)
				{
					JsonList list = json.GetList(field.Name);
					Array array = Array.CreateInstance(fieldType.GetElementType(), list.Count);
					for (int i = 0; i < list.Count; i++)
					{
						object obj3 = list[i];
						if (fieldType.GetElementType().IsByRef && fieldType.GetElementType() != typeof(string))
						{
							array.SetValue(JsonApi.ReflectionDeserializeDomAsType(fieldType.GetElementType(), obj3 as JsonDict), i);
						}
						else
						{
							array.SetValue(obj3, i);
						}
					}
					field.SetValue(obj, array);
				}
				else if (!ReflectionWrapper.IsValueType(fieldType))
				{
					object obj4 = field.GetValue(obj);
					if (obj4 == null)
					{
						ConstructorInfo constructor3 = ReflectionWrapper.GetConstructor(fieldType);
						obj4 = constructor3.Invoke(null);
						field.SetValue(obj, obj4);
					}
					JsonDict typeJson2 = GetTypeJson(field, json);
					RecursiveReadObject(obj4, fieldType, typeJson2);
				}
				else
				{
					SDebug.LogError("Unsupported data type in Settings: " + fieldType.FullName);
				}
			}
			else
			{
				if (ReflectionWrapper.IsValueType(fieldType) || ReflectionWrapper.IsValueType(fieldType))
				{
					return;
				}
				object obj5 = field.GetValue(obj);
				if (obj5 == null)
				{
					if (fieldType == typeof(string))
					{
						obj5 = string.Empty;
					}
					else
					{
						ConstructorInfo constructor4 = ReflectionWrapper.GetConstructor(fieldType);
						if (constructor4 == null)
						{
							SDebug.LogErrorFormat("Missing default constructor for: {0}", fieldType);
						}
						obj5 = constructor4.Invoke(null);
					}
					field.SetValue(obj, obj5);
				}
				RecursiveReadObject(obj5, fieldType, new JsonDict());
			}
		}

		private static string GetFilePath(FieldInfo field)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(SerializeFileAttribute), true);
			int num = 0;
			if (num < customAttributes.Length)
			{
				object obj = customAttributes[num];
				SerializeFileAttribute serializeFileAttribute = obj as SerializeFileAttribute;
				return serializeFileAttribute.SettingFile;
			}
			return null;
		}

		private static JsonDict GetTypeJson(FieldInfo field, JsonDict json)
		{
			string filePath = GetFilePath(field);
			if (filePath != null)
			{
				TextAsset textAsset = Resources.Load<TextAsset>(string.Format(ResourcesLoadPath, filePath));
				if (textAsset != null)
				{
					return JsonDict.Deserialize(textAsset.text);
				}
			}
			return json.GetDict(field.Name);
		}

		private static void RecursiveReadObject(object obj, Type objType, JsonDict json)
		{
			FieldInfo[] allSerializedFields = GetAllSerializedFields(objType);
			foreach (FieldInfo field in allSerializedFields)
			{
				RecursiveReadField(obj, field, json);
			}
		}

		private static bool ShouldSerializeField(FieldInfo field)
		{
			bool result = field.IsPublic;
			object[] customAttributes = field.GetCustomAttributes(true);
			foreach (object obj in customAttributes)
			{
				if (obj is DebugSettingAttribute && StaticSettings.Runtime.IsFinalBuild)
				{
					return false;
				}
				if (obj is NonSerializedAttribute)
				{
					result = false;
				}
				if (obj is SerializeField)
				{
					result = true;
				}
			}
			return result;
		}
	}
}
