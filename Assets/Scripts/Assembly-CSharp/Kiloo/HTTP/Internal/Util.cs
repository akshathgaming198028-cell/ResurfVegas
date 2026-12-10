using System;
using System.IO;
using System.Text;
using Ionic.Zlib;

namespace Kiloo.HTTP.Internal
{
	internal class Util
	{
		public const string EOL = "\r\n";

		public static int ConvertTimeoutToMilliseconds(float seconds)
		{
			int num = 0;
			if (seconds > 0f)
			{
				num = (int)(seconds * 1000f);
				if (num == 0)
				{
					num = 1;
				}
			}
			return num;
		}

		public static string ContentAsString(byte[] bytes, Headers headers, int maxChars = 0)
		{
			int totalCharCount;
			return ContentAsString(bytes, headers, maxChars, out totalCharCount);
		}

		public static string ContentAsString(byte[] bytes, Headers headers, int maxChars, out int totalCharCount)
		{
			if (bytes == null)
			{
				totalCharCount = 0;
				return null;
			}
			Encoding encoding = null;
			string value;
			if (headers.contentType.TryGetValue("charset", out value) && !string.IsNullOrEmpty(value))
			{
				try
				{
					encoding = Encoding.GetEncoding(value);
				}
				catch (ArgumentException)
				{
				}
			}
			if (encoding == null)
			{
				encoding = Encoding.UTF8;
			}
			if (maxChars > 0)
			{
				Decoder decoder = encoding.GetDecoder();
				totalCharCount = decoder.GetCharCount(bytes, 0, bytes.Length);
				if (totalCharCount > maxChars)
				{
					int num = encoding.GetMaxByteCount(maxChars);
					if (num > bytes.Length)
					{
						num = bytes.Length;
					}
					int charCount = decoder.GetCharCount(bytes, 0, num);
					char[] array = new char[charCount];
					decoder.GetChars(bytes, 0, num, array, 0);
					return new string(array, 0, maxChars);
				}
			}
			string @string = encoding.GetString(bytes, 0, bytes.Length);
			totalCharCount = @string.Length;
			return @string;
		}

		public static byte[] UnZip(byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream();
			using (GZipStream gZipStream = new GZipStream(new MemoryStream(data, false), CompressionMode.Decompress))
			{
				byte[] array = new byte[1024];
				int count;
				while ((count = gZipStream.Read(array, 0, array.Length)) > 0)
				{
					memoryStream.Write(array, 0, count);
				}
			}
			return memoryStream.ToArray();
		}

		public static ResponseCategory GetResponseCategory(int status)
		{
			switch (status / 100)
			{
			case 1:
				return ResponseCategory.Informational;
			case 2:
				return ResponseCategory.Successful;
			case 3:
				return ResponseCategory.Redirection;
			case 4:
				return ResponseCategory.ClientError;
			case 5:
				return ResponseCategory.ServerError;
			default:
				return ResponseCategory.Unknown;
			}
		}
	}
}
