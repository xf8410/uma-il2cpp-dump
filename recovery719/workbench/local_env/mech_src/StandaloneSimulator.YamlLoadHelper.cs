public abstract class YamlLoadHelper
{
	public static bool Int2Bool(int value)
	{
		bool flag = value == 0;
		return !flag;
	}

	public static int[] Hex2Int(string hexStr)
	{
		if (string.IsNullOrEmpty(hexStr))
		{
			return new int[0];
		}
		int num = hexStr._stringLength;
		int num2 = num + 7;
		bool flag = num < 0;
		int num3 = num ^ num;
		int num4 = num & num3;
		bool flag2 = num4 < 0;
		if (flag != flag2)
		{
			num = num2;
		}
		int num5 = num >> 3;
		int[] array = new int[num5];
		StringBuilder stringBuilder = new StringBuilder(8);
		stringBuilder.set_Length(8);
		int num6 = array.Length;
		if (num6 >= 1)
		{
			int num7 = 0;
			int num8 = 3;
			int num10;
			do
			{
				int index = num8 + 3;
				int index2 = num8 - 3;
				char value = hexStr.get_Chars(index);
				stringBuilder.set_Chars(0, value);
				int index3 = num8 + 4;
				char value2 = hexStr.get_Chars(index3);
				stringBuilder.set_Chars(1, value2);
				int index4 = num8 + 1;
				char value3 = hexStr.get_Chars(index4);
				stringBuilder.set_Chars(2, value3);
				int index5 = num8 + 2;
				char value4 = hexStr.get_Chars(index5);
				stringBuilder.set_Chars(3, value4);
				int index6 = num8 - 1;
				char value5 = hexStr.get_Chars(index6);
				stringBuilder.set_Chars(4, value5);
				char value6 = hexStr.get_Chars(num8);
				stringBuilder.set_Chars(5, value6);
				char value7 = hexStr.get_Chars(index2);
				stringBuilder.set_Chars(6, value7);
				int index7 = num8 - 2;
				char value8 = hexStr.get_Chars(index7);
				stringBuilder.set_Chars(7, value8);
				string value9 = stringBuilder.ToString();
				int num9 = Convert.ToInt32(value9, 16);
				num10 = array.Length;
				array[num7] = num9;
				num7++;
				num8 += 8;
			}
			while (num7 < num10);
		}
		return array;
	}
}

