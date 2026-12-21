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
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_002d: Expected Obj, but got I
		while (true)
		{
			Random random = cRandom;
			nint num = (nint)random;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ X8_v5 (Il2CppClass<System.Random>)+198]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ X8_v5 (Il2CppClass<System.Random>)+1A0]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v50 @ X4_v1 (should have been resolved before IL gen)");
		}
	}

	public static string GenerateIvString()
	{
		int num = 32;
		int num2 = default;
		num2.m_value = num2.m_value;
		string text = "";
		object arg = default;
		string text3;
		bool flag;
		do
		{
			int num3 = Random();
			num2 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			string text2 = $"{arg}";
			text3 = text + text2;
			num--;
			flag = num != 1;
			num2.m_value = num2;
			text = text3;
		}
		while (flag);
		return text3;
	}

	public static string GenerateKeyString()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		int num = 32;
		int num2 = default;
		num2.m_value = num2.m_value;
		object arg = default;
		string text2;
		bool flag;
		do
		{
			Random random = cRandom;
			nint num3 = (nint)random;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ X8_v7 (Il2CppClass<System.Random>)+1A0]");
			object obj = 0;
			int num4 = random.Next(0, 65535);
			num2 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			string text = $"{arg:x}";
			text2 = "" + text;
			num--;
			flag = num != 1;
			num2.m_value = num2;
		}
		while (flag);
		Encoding aSCII = Encoding.get_ASCII();
		string s = text2.ToString();
		byte[] bytes = aSCII.GetBytes(s);
		string text3 = Convert.ToBase64String(bytes);
		string result = text3.Substring(0, 32);
		num2.m_value = num2;
		return result;
	}

	public unsafe static string Encode(string dat)
	{
		int num = default;
		((char*)(&num))->m_value = '\0';
		int stringLength = dat._stringLength;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string encodeBuf = $"{arg:x4}";
		_encodeBuf = encodeBuf;
		int stringLength2 = dat._stringLength;
		bool flag = stringLength2 < 1;
		int value = default;
		value.m_value = value.m_value;
		((char*)(&num))->m_value = ((char*)(&num))->m_value;
		int value2 = default;
		value2.m_value = value2.m_value;
		int value3 = default;
		value3.m_value = stringLength;
		if (!flag)
		{
			value.m_value = value.m_value;
			((char*)(&num))->m_value = ((char*)(&num))->m_value;
			value2.m_value = value2.m_value;
			value3.m_value = stringLength;
			int num2 = 0;
			object arg2 = default;
			object arg3 = default;
			object arg4 = default;
			bool flag2;
			do
			{
				char value4 = dat.get_Chars(num2);
				string encodeBuf2 = _encodeBuf;
				int num3 = Random();
				value3 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
				string text = $"{arg2,1:x}";
				string encodeBuf3 = encodeBuf2 + text;
				_encodeBuf = encodeBuf3;
				string encodeBuf4 = _encodeBuf;
				int num4 = Random();
				value2 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
				string text2 = $"{arg3,1:x}";
				string encodeBuf5 = encodeBuf4 + text2;
				_encodeBuf = encodeBuf5;
				string encodeBuf6 = _encodeBuf;
				int num5 = Convert.ToInt32(value4);
				char value5 = (char)(num5 + 10);
				((char*)(&num))->m_value = value5;
				string text3 = ((char*)(&num))->ToString();
				string encodeBuf7 = encodeBuf6 + text3;
				_encodeBuf = encodeBuf7;
				string encodeBuf8 = _encodeBuf;
				int num6 = Random();
				value = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
				string text4 = $"{arg4,1:x}";
				string encodeBuf9 = encodeBuf8 + text4;
				num2++;
				_encodeBuf = encodeBuf9;
				int stringLength3 = dat._stringLength;
				flag2 = num2 < stringLength3;
				value.m_value = value;
				((char*)(&num))->m_value = ((char*)(&num))->m_value;
				value2.m_value = value2;
				value3.m_value = value3;
				value.m_value = value;
				((char*)(&num))->m_value = ((char*)(&num))->m_value;
				value2.m_value = value2;
				value3.m_value = value3;
			}
			while (flag2);
		}
		string encodeBuf10 = _encodeBuf;
		string text5 = GenerateIvString();
		string encodeBuf11 = encodeBuf10 + text5;
		_encodeBuf = encodeBuf11;
		string encodeBuf12 = _encodeBuf;
		value.m_value = value.m_value;
		num.m_value = ((char*)(&num))->m_value;
		value2.m_value = value2.m_value;
		value3.m_value = value3.m_value;
		return encodeBuf12;
	}

	public static string Decode(string dat)
	{
		//IL_0121: Expected I, but got Obj
		char value = default;
		value.m_value = '\0';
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
				value.m_value = value.m_value;
				text2 = "";
				if (!flag)
				{
					value.m_value = value.m_value;
					int num2 = 0;
					text2 = "";
					while (true)
					{
						int num3 = num2 + 2;
						char value2 = text.get_Chars(num2);
						int num4 = num3 & 3;
						bool flag2 = num4 == 0;
						bool flag3 = !flag2;
						value.m_value = value.m_value;
						if (!flag3)
						{
							int num5 = Convert.ToInt32(value2);
							nint num6 = (nint)typeof(char);
							int num7 = num5 - 10;
							value = (char)num7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ X8_v14 (Il2CppClass<System.Char>)+E0]");
							stringLength2 = 0;
							string text3 = value.ToString();
							string text4 = text2 + text3;
							value.m_value = value;
							text2 = text4;
						}
						int stringLength4 = text2._stringLength;
						bool flag4 = stringLength4 >= num;
						value.m_value = value.m_value;
						if (flag4)
						{
							break;
						}
						int stringLength5 = text._stringLength;
						num2++;
						bool flag5 = num2 < stringLength5;
						value.m_value = value.m_value;
						if (!flag5)
						{
							value.m_value = value.m_value;
							break;
						}
					}
				}
			}
			else
			{
				value.m_value = value.m_value;
				text2 = dat;
			}
		}
		else
		{
			value.m_value = value.m_value;
			text2 = null;
		}
		value.m_value = value.m_value;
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
				object arg = default;
				string text2;
				int num3;
				do
				{
					byte b = array[num2];
					byte b2 = b;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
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
		int num5;
		string result;
		if (num2 >= 1)
		{
			string text = "";
			int num3 = 0;
			string text3;
			bool flag;
			do
			{
				int value = array[num3];
				num.m_value = value;
				string text2 = ((byte*)(&num))->ToString("x2");
				text3 = text + text2;
				int num4 = array.Length;
				num3++;
				flag = num3 < num4;
				text = text3;
			}
			while (flag);
			num5 = 0;
			result = text3;
		}
		else
		{
			num5 = 0;
			result = "";
		}
		((IDisposable)mD5CryptoServiceProvider)?.Dispose();
		if (num5 == 0)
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

using CodeStage.AntiCheat.ObscuredTypes;
using Gallop;

internal class SerialCodeReward
{
	public ObscuredString CampaignName;

	public DisplayRewardInfo[] DisplayRewardInfoArray;
}

using System;
