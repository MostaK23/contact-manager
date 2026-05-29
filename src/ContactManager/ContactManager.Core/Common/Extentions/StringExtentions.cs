namespace ContactManager.Core.Common.Extentions;

public static class StringExtentions
{
	public static string FirstCharToLower(this string input)
	{ 
		if (string.IsNullOrEmpty(input))
			return input;

		return char.ToLower(input[0]) + input.Substring(1);
	}
}
