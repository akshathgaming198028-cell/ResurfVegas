using System;

namespace Kiloo.Common.Backend
{
	[Serializable]
	public class Error
	{
		public string category;

		public int code;

		public string message;

		public override string ToString()
		{
			return string.Format("{0} error {1}: {2}", category, code, message);
		}

		public ErrorCategory GetErrorCategory()
		{
			return GetErrorCategory(category);
		}

		public static ErrorCategory GetErrorCategory(string category)
		{
			try
			{
				return (ErrorCategory)(int)Enum.Parse(typeof(ErrorCategory), category, true);
			}
			catch (Exception)
			{
				return ErrorCategory.Unknown;
			}
		}
	}
}
