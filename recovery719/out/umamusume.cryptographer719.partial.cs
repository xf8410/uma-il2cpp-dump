public class Cryptographer
{
	public const int FBENCRYPT_BLOCK_SIZE = 32;

	public const int ENCRYPT_RANDOM_MAX = 65535;

	private const int CRYPT_LENGTH = 4;

	private const int RANDOM_MIN = 1;

	private const int RANDOM_MAX = 9;

	private static string _encodeBuf;

	private static Random cRandom;

	private static int Random()
	{
		Random random = cRandom;
		return random.Next(1, 9);
	}

	public static string GenerateIvString()
	{
		int num = 32;
		string text = "";
		string text3;
		bool flag;
		do
		{
			int num2 = Random();
			int num3 = num2;
			object arg = num3;
			string text2 = $"{arg}";
			text3 = text + text2;
			num--;
			flag = num != 1;
			text = text3;
		}
		while (flag);
		return text3;
	}

	public static string GenerateKeyString()
	{
		int num = 32;
		string text2;
		do
		{
			Random random = cRandom;
			int num2 = random.Next(0, 65535);
			int num3 = num2;
			object arg = num3;
			string text = $"{arg:x}";
			text2 = "" + text;
			num--;
		}
		while (num != 1);
		Encoding aSCII = Encoding.get_ASCII();
		string s = text2.ToString();
		byte[] bytes = aSCII.GetBytes(s);
		string text3 = Convert.ToBase64String(bytes);
		return text3.Substring(0, 32);
	}

	public static string Encode(string dat)
	{
		char c = '\0';
		int stringLength = dat._stringLength;
		int num = default;
		object arg = num;
		string encodeBuf = $"{arg:x4}";
		_encodeBuf = encodeBuf;
		int stringLength2 = dat._stringLength;
		bool flag = stringLength2 < 1;
		num = stringLength;
		if (!flag)
		{
			num = stringLength;
			int num2 = 0;
			int stringLength3;
			do
			{
				char value = dat.get_Chars(num2);
				string encodeBuf2 = _encodeBuf;
				int num3 = Random();
				num = num3;
				object arg2 = num;
				string text = $"{arg2,1:x}";
				string encodeBuf3 = encodeBuf2 + text;
				_encodeBuf = encodeBuf3;
				string encodeBuf4 = _encodeBuf;
				int num4 = Random();
				int num5 = num4;
				object arg3 = num5;
				string text2 = $"{arg3,1:x}";
				string encodeBuf5 = encodeBuf4 + text2;
				_encodeBuf = encodeBuf5;
				string encodeBuf6 = _encodeBuf;
				int num6 = Convert.ToInt32(value);
				char c2 = (char)(num6 + 10);
				c = c2;
				string text3 = c.ToString();
				string encodeBuf7 = encodeBuf6 + text3;
				_encodeBuf = encodeBuf7;
				string encodeBuf8 = _encodeBuf;
				int num7 = Random();
				int num8 = num7;
				object arg4 = num8;
				string text4 = $"{arg4,1:x}";
				string encodeBuf9 = encodeBuf8 + text4;
				num2++;
				_encodeBuf = encodeBuf9;
				stringLength3 = dat._stringLength;
			}
			while (num2 < stringLength3);
		}
		string encodeBuf10 = _encodeBuf;
		string text5 = GenerateIvString();
		string encodeBuf11 = encodeBuf10 + text5;
		_encodeBuf = encodeBuf11;
		return _encodeBuf;
	}

	public static string Decode(string dat)
	{
		//IL_00fd: Expected I, but got Obj
		char c = '\0';
		string text2;
		if (dat != null)
		{
			int stringLength = dat._stringLength;
			if (stringLength >= 4)
			{
				string s = dat.Substring(0, 4);
				int num = int.Parse(s, NumberStyles.AllowHexSpecifier);
				int stringLength2 = dat._stringLength;
				int length = stringLength2 - 4;
				string text = dat.Substring(4, length);
				int stringLength3 = text._stringLength;
				bool flag = stringLength3 < 1;
				text2 = "";
				if (!flag)
				{
					int num2 = 0;
					text2 = "";
					int stringLength5;
					do
					{
						int num3 = num2 + 2;
						char value = text.get_Chars(num2);
						if ((num3 & 3) == 0)
						{
							int num4 = Convert.ToInt32(value);
							nint num5 = (nint)typeof(char);
							char c2 = (char)(num4 - 10);
							c = c2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ X8_v14 (Il2CppClass<System.Char>)+E0]");
							stringLength2 = 0;
							string text3 = c.ToString();
							string text4 = text2 + text3;
							text2 = text4;
						}
						int stringLength4 = text2._stringLength;
						if (stringLength4 >= num)
						{
							break;
						}
						stringLength5 = text._stringLength;
						num2++;
					}
					while (num2 < stringLength5);
				}
			}
			else
			{
				text2 = dat;
			}
		}
		else
		{
			text2 = null;
		}
		return text2;
	}

	public static string ComputeHash(string data)
	{
		bool flag = string.IsNullOrEmpty(data);
		bool flag2 = !flag;
		bool flag3 = !flag2;
		string result = null;
		if (!flag3)
		{
			SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
			Encoding uTF = Encoding.get_UTF8();
			byte[] bytes = uTF.GetBytes(data);
			byte[] array = sHA1CryptoServiceProvider.ComputeHash(bytes);
			int num = array.Length;
			int num4;
			if (num >= 1)
			{
				int num2 = 0;
				string text2;
				int num3;
				do
				{
					byte b = array[num2];
					byte b2 = b;
					object arg = b2;
					string text = $"{arg:x2}";
					text2 = "" + text;
					num3 = array.Length;
					num2++;
				}
				while (num2 < num3);
				result = text2;
				num4 = 0;
			}
			else
			{
				result = "";
				num4 = 0;
			}
			((IDisposable)sHA1CryptoServiceProvider)?.Dispose();
			if (num4 != 0)
			{
				throw new OutOfMemoryException();
			}
		}
		return result;
	}

	public unsafe static string MakeMd5(string input)
	{
		int num = default;
		((byte*)(&num))->m_value = 0;
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		Encoding uTF = Encoding.get_UTF8();
		string s = input + "r!I@mt8e5i=";
		byte[] bytes = uTF.GetBytes(s);
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		int num2 = array.Length;
		int num6;
		string result;
		if (num2 >= 1)
		{
			string text = "";
			int num3 = 0;
			string text3;
			bool flag;
			do
			{
				int num4 = array[num3];
				num = num4;
				string text2 = ((byte*)(&num))->ToString("x2");
				text3 = text + text2;
				int num5 = array.Length;
				num3++;
				flag = num3 < num5;
				text = text3;
			}
			while (flag);
			num6 = 0;
			result = text3;
		}
		else
		{
			num6 = 0;
			result = "";
		}
		((IDisposable)mD5CryptoServiceProvider)?.Dispose();
		if (num6 == 0)
		{
			return result;
		}
		throw new OutOfMemoryException();
	}

	static Cryptographer()
	{
		Random random = new Random();
		cRandom = random;
	}
}
