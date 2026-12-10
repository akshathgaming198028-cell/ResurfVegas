using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Kiloo.HTTP
{
	public class Headers : IEnumerable, IEnumerable<KeyValuePair<string, string>>
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ec__Iterator10B : IDisposable, IEnumerator, IEnumerator<KeyValuePair<string, string>>
		{
			internal Dictionary<string, List<string>>.Enumerator _003C_0024s_772_003E__0;

			internal KeyValuePair<string, List<string>> _003Cheader_003E__1;

			internal List<string>.Enumerator _003C_0024s_773_003E__2;

			internal string _003Cvalue_003E__3;

			internal int _0024PC;

			internal KeyValuePair<string, string> _0024current;

			internal Headers _003C_003Ef__this;

			KeyValuePair<string, string> IEnumerator<KeyValuePair<string, string>>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002Cstring_003E_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _0024current;
				}
			}

			[DebuggerHidden]
			private KeyValuePair<string, string> System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cstring_002Cstring_003E_003E_002Eget_Current()
			{
				return _0024current;
			}

			public bool MoveNext()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				bool flag = false;
				switch (num)
				{
				case 0u:
					_003C_0024s_772_003E__0 = _003C_003Ef__this._headers.GetEnumerator();
					num = 4294967293u;
					goto case 1u;
				case 1u:
					try
					{
						switch (num)
						{
						case 1u:
							try
							{
								switch (num)
								{
								default:
									if (_003C_0024s_773_003E__2.MoveNext())
									{
										_003Cvalue_003E__3 = _003C_0024s_773_003E__2.Current;
										_0024current = new KeyValuePair<string, string>(_003Cheader_003E__1.Key, _003Cvalue_003E__3);
										_0024PC = 1;
										flag = true;
										goto end_IL_003f;
									}
									break;
								}
							}
							finally
							{
								if (!flag)
								{
									((IDisposable)_003C_0024s_773_003E__2).Dispose();
								}
							}
							goto default;
						default:
							{
								if (_003C_0024s_772_003E__0.MoveNext())
								{
									_003Cheader_003E__1 = _003C_0024s_772_003E__0.Current;
									_003C_0024s_773_003E__2 = _003Cheader_003E__1.Value.GetEnumerator();
									num = 4294967293u;
									goto case 1u;
								}
								goto end_IL_003c;
							}
							end_IL_003f:
							break;
						}
						goto IL_0120;
						end_IL_003c:;
					}
					finally
					{
						if (!flag)
						{
							((IDisposable)_003C_0024s_772_003E__0).Dispose();
						}
					}
					_0024PC = -1;
					goto default;
				default:
					{
						return false;
					}
					IL_0120:
					return true;
				}
			}

			[DebuggerHidden]
			public void Dispose()
			{
				uint num = (uint)_0024PC;
				_0024PC = -1;
				switch (num)
				{
				case 1u:
					try
					{
						try
						{
							break;
						}
						finally
						{
							((IDisposable)_003C_0024s_773_003E__2).Dispose();
						}
					}
					finally
					{
						((IDisposable)_003C_0024s_772_003E__0).Dispose();
					}
				case 0u:
					break;
				}
			}

			[DebuggerHidden]
			public void Reset()
			{
				throw new NotSupportedException();
			}
		}

		private readonly Dictionary<string, List<string>> _headers = new Dictionary<string, List<string>>(Utils.stringComparerIgnoreCase);

		private string _contentType;

		private Dictionary<string, string> _parsedContentType;

		private static readonly string[] NICE_NAME_EXCEPTIONS = new string[5] { "ETag", "P3P", "Content-MD5", "WWW-Authenticate", "TE" };

		public string this[string name]
		{
			get
			{
				return Get(name, string.Empty);
			}
			set
			{
				name = NicifyName(name);
				_headers[name] = new List<string> { value };
			}
		}

		public int Count
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<string, List<string>> header in _headers)
				{
					num += header.Value.Count;
				}
				return num;
			}
		}

		public IDictionary<string, string> contentType
		{
			get
			{
				string text = this["Content-Type"];
				if (_contentType != text)
				{
					string[] array = text.Split(';');
					Dictionary<string, string> dictionary = new Dictionary<string, string>(array.Length, Utils.stringComparerIgnoreCase);
					dictionary["Content-Type"] = array[0].Trim();
					for (int i = 1; i < array.Length; i++)
					{
						int num = array[i].IndexOf('=');
						if (num >= 0)
						{
							dictionary[array[i].Substring(0, num).Trim()] = array[i].Substring(num + 1).Trim();
						}
						else
						{
							dictionary[array[i].Trim()] = string.Empty;
						}
					}
					_contentType = text;
					_parsedContentType = dictionary;
				}
				return _parsedContentType;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public bool Contains(string name)
		{
			return _headers.ContainsKey(name);
		}

		public void Clear()
		{
			_headers.Clear();
		}

		public void Remove(string name)
		{
			_headers.Remove(name);
		}

		public Headers Add(string name, object value)
		{
			List<string> value2;
			if (_headers.TryGetValue(name, out value2))
			{
				value2.Add(ConvertValue(value));
			}
			else
			{
				name = NicifyName(name);
				_headers[name] = new List<string> { ConvertValue(value) };
			}
			return this;
		}

		public Headers AddAll(IEnumerable<KeyValuePair<string, string>> headers)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				Add(header.Key, header.Value);
			}
			return this;
		}

		public string Get(string name)
		{
			return Get(name, string.Empty);
		}

		public string Get(string name, string defaultValue)
		{
			List<string> value;
			if (_headers.TryGetValue(name, out value))
			{
				return value[value.Count - 1];
			}
			return defaultValue;
		}

		public DateTime Get(string name, DateTime defaultValue, bool allowDeltaTimeSeconds = false)
		{
			string text = Get(name, null);
			if (text != null)
			{
				DateTime result;
				if (DateTime.TryParseExact(text, DateTimeFormatInfo.InvariantInfo.RFC1123Pattern, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AdjustToUniversal, out result))
				{
					return result;
				}
				long result2;
				if (allowDeltaTimeSeconds && long.TryParse(text, out result2) && result2 >= 0)
				{
					return DateTime.UtcNow.AddSeconds(result2);
				}
			}
			return defaultValue;
		}

		public long Get(string name, long defaultValue)
		{
			string text = Get(name, null);
			long result;
			if (text != null && long.TryParse(text, out result))
			{
				return result;
			}
			return defaultValue;
		}

		public IEnumerable<string> GetAll(string name)
		{
			List<string> value;
			if (_headers.TryGetValue(name, out value))
			{
				return _headers[name];
			}
			return new string[0];
		}

		public Headers Set(string name, object value)
		{
			name = NicifyName(name);
			this[name] = ConvertValue(value);
			return this;
		}

		public Headers SetAll(IEnumerable<KeyValuePair<string, string>> headers)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				Set(header.Key, header.Value);
			}
			return this;
		}

		public Headers SetAll(string name, IEnumerable<string> values)
		{
			name = NicifyName(name);
			List<string> list = new List<string>();
			foreach (string value in values)
			{
				list.Add(value);
			}
			_headers[name] = list;
			return this;
		}

		public void ReadFrom(BinaryReader reader)
		{
			_headers.Clear();
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string name = reader.ReadString();
				int num2 = reader.ReadInt32();
				for (int j = 0; j < num2; j++)
				{
					Add(name, reader.ReadString());
				}
			}
		}

		public void WriteTo(BinaryWriter writer)
		{
			writer.Write(_headers.Count);
			foreach (KeyValuePair<string, List<string>> header in _headers)
			{
				writer.Write(header.Key);
				List<string> value = header.Value;
				writer.Write(value.Count);
				foreach (string item in value)
				{
					writer.Write(item);
				}
			}
		}

		[DebuggerHidden]
		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			//yield-return decompiler failed: Could not find currentField
			_003CGetEnumerator_003Ec__Iterator10B obj = new _003CGetEnumerator_003Ec__Iterator10B();
			obj._003C_003Ef__this = this;
			return obj;
		}

		private static bool IsNameNice(string name)
		{
			int length = name.Length;
			for (int i = 0; i < length; i++)
			{
				if (i == 0 || name[i - 1] == '-')
				{
					if (char.ToUpperInvariant(name[i]) != name[i])
					{
						return false;
					}
				}
				else if (char.ToLowerInvariant(name[i]) != name[i])
				{
					return false;
				}
			}
			return true;
		}

		private static string NicifyName(string name)
		{
			for (int i = 0; i < NICE_NAME_EXCEPTIONS.Length; i++)
			{
				if (NICE_NAME_EXCEPTIONS[i].Equals(name, Utils.stringComparisonIgnoreCase))
				{
					return NICE_NAME_EXCEPTIONS[i];
				}
			}
			if (IsNameNice(name))
			{
				return name;
			}
			int length = name.Length;
			char[] array = new char[length];
			for (int j = 0; j < length; j++)
			{
				bool flag = j == 0 || name[j - 1] == '-';
				array[j] = ((!flag) ? char.ToLowerInvariant(name[j]) : char.ToUpperInvariant(name[j]));
			}
			return new string(array);
		}

		private string ConvertValue(object value)
		{
			if (value is DateTime)
			{
				return ((DateTime)value).ToUniversalTime().ToString(DateTimeFormatInfo.InvariantInfo.RFC1123Pattern);
			}
			return value.ToString();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (IEnumerator<KeyValuePair<string, string>> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> current = enumerator.Current;
					stringBuilder.Append(current.Key).Append(": ").Append(current.Value)
						.Append('\n');
				}
			}
			return stringBuilder.ToString();
		}
	}
}
