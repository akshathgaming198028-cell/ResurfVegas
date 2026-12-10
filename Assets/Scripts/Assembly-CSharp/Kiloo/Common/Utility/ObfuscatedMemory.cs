using System;
using System.Collections.Generic;
using System.Text;

namespace Kiloo.Common.Utility
{
	public class ObfuscatedMemory
	{
		private static readonly byte[] Key;

		private readonly IDictionary<string, byte[]> _dictionary = new Dictionary<string, byte[]>();

		static ObfuscatedMemory()
		{
			Key = Convert.FromBase64String("SkYxaKhp/oTeXLy00IHiqg==");
			for (int i = 0; i < Key.Length; i++)
			{
				Key[i] ^= 164;
			}
		}

		public bool GetBoolean(string key)
		{
			return GetBuffer(key)[0] != 0;
		}

		public bool TryGetBoolean(string key, out bool result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = false;
				return false;
			}
			result = buffer[0] != 0;
			return true;
		}

		public void SetBoolean(string key, bool value)
		{
			SetBuffer(key, new byte[1] { (byte)(value ? 1u : 0u) });
		}

		public byte GetByte(string key)
		{
			return GetBuffer(key)[0];
		}

		public bool TryGetByte(string key, out byte result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0;
				return false;
			}
			result = buffer[0];
			return true;
		}

		public void SetByte(string key, byte value)
		{
			SetBuffer(key, new byte[1] { value });
		}

		public char GetChar(string key)
		{
			return BitConverter.ToChar(GetBuffer(key), 0);
		}

		public bool TryGetChar(string key, out char result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = '\0';
				return false;
			}
			result = BitConverter.ToChar(buffer, 0);
			return true;
		}

		public void SetChar(string key, char value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public DateTime GetDateTime(string key)
		{
			return DateTime.FromBinary(GetInt64(key));
		}

		public bool TryGetDateTime(string key, out DateTime result)
		{
			long result2 = 0L;
			if (!TryGetInt64(key, out result2))
			{
				result = DateTime.MinValue;
				return false;
			}
			result = DateTime.FromBinary(result2);
			return true;
		}

		public void SetDateTime(string key, DateTime value)
		{
			SetBuffer(key, BitConverter.GetBytes(value.ToBinary()));
		}

		public double GetDouble(string key)
		{
			return BitConverter.ToDouble(GetBuffer(key), 0);
		}

		public bool TryGetDouble(string key, out double result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0.0;
				return false;
			}
			result = BitConverter.ToDouble(buffer, 0);
			return true;
		}

		public void SetDouble(string key, double value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public int GetInt32(string key)
		{
			return BitConverter.ToInt32(GetBuffer(key), 0);
		}

		public bool TryGetInt32(string key, out int result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0;
				return false;
			}
			result = BitConverter.ToInt32(buffer, 0);
			return true;
		}

		public void SetInt32(string key, int value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public long GetInt64(string key)
		{
			return BitConverter.ToInt64(GetBuffer(key), 0);
		}

		public bool TryGetInt64(string key, out long result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0L;
				return false;
			}
			result = BitConverter.ToInt64(buffer, 0);
			return true;
		}

		public void SetInt64(string key, long value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public short GetInt16(string key)
		{
			return BitConverter.ToInt16(GetBuffer(key), 0);
		}

		public bool TryGetInt16(string key, out short result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0;
				return false;
			}
			result = BitConverter.ToInt16(buffer, 0);
			return true;
		}

		public void SetInt16(string key, short value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public float GetSingle(string key)
		{
			return BitConverter.ToSingle(GetBuffer(key), 0);
		}

		public bool TryGetSingle(string key, out float result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0f;
				return false;
			}
			result = BitConverter.ToSingle(buffer, 0);
			return true;
		}

		public void SetSingle(string key, float value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public string GetString(string key)
		{
			return Encoding.UTF8.GetString(GetBuffer(key));
		}

		public bool TryGetString(string key, out string result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = null;
				return false;
			}
			result = Encoding.UTF8.GetString(buffer);
			return true;
		}

		public void SetString(string key, string value)
		{
			SetBuffer(key, Encoding.UTF8.GetBytes(value));
		}

		public uint GetUInt32(string key)
		{
			return BitConverter.ToUInt32(GetBuffer(key), 0);
		}

		public bool TryGetUInt32(string key, out uint result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0u;
				return false;
			}
			result = BitConverter.ToUInt32(buffer, 0);
			return true;
		}

		public void SetUInt32(string key, uint value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public ulong GetUInt64(string key)
		{
			return BitConverter.ToUInt64(GetBuffer(key), 0);
		}

		public bool TryGetUInt64(string key, out ulong result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0uL;
				return false;
			}
			result = BitConverter.ToUInt64(buffer, 0);
			return true;
		}

		public void SetUInt64(string key, ulong value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public ushort GetUInt16(string key)
		{
			return BitConverter.ToUInt16(GetBuffer(key), 0);
		}

		public bool TryGetUInt16(string key, out ushort result)
		{
			byte[] buffer = GetBuffer(key);
			if (buffer == null)
			{
				result = 0;
				return false;
			}
			result = BitConverter.ToUInt16(buffer, 0);
			return true;
		}

		public void SetUInt16(string key, ushort value)
		{
			SetBuffer(key, BitConverter.GetBytes(value));
		}

		public byte[] GetBuffer(string key)
		{
			if (!_dictionary.ContainsKey(key))
			{
				return null;
			}
			byte[] array = _dictionary[key];
			byte[] array2 = new byte[array.Length];
			Buffer.BlockCopy(array, 0, array2, 0, array.Length);
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] ^= Key[i % Key.Length];
			}
			return array2;
		}

		public void SetBuffer(string key, byte[] value)
		{
			byte[] array = new byte[value.Length];
			Buffer.BlockCopy(value, 0, array, 0, value.Length);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] ^= Key[i % Key.Length];
			}
			_dictionary[key] = array;
		}
	}
}
