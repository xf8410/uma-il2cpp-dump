public abstract class RaceUtilMath
{
	public static readonly System.Numerics.Vector2 VECTOR2_ZERO;

	public static readonly System.Numerics.Vector3 VECTOR3_ZERO;

	public static readonly System.Numerics.Vector4 VECTOR4_ZERO;

	public static readonly System.Numerics.Vector2 VECTOR2_ONE;

	public static readonly System.Numerics.Vector2 VECTOR2_HALF;

	public static readonly System.Numerics.Vector3 VECTOR3_ONE;

	public static readonly System.Numerics.Vector4 VECTOR4_ONE;

	public static readonly System.Numerics.Vector2 VECTOR2_UP;

	public static readonly System.Numerics.Vector3 VECTOR3_UP;

	public static readonly System.Numerics.Vector3 VECTOR3_DOWN;

	public static readonly System.Numerics.Vector3 VECTOR3_FORWARD;

	public static readonly System.Numerics.Vector3 VECTOR3_RIGHT;

	public static readonly System.Numerics.Vector3 VECTOR3_BACK;

	public static readonly System.Numerics.Quaternion QUATERNION_IDENTITY;

	public const float EPSILON = 1E-06f;

	private const float MasterFloatAccuracy = 10000f;

	private const float MasterInt2FloatAccuracy = 0.0001f;

	public static T Clamp<T>(T value, T min, T max)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0126: Expected I4, but got I8
		//IL_00fd: Expected VT, but got I4
		//IL_0052: Expected Obj, but got I
		//IL_0156: Expected VT, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ X0 (T)+38]");
		object obj = 0;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C996C");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ X0 (T)+38]");
			obj = 0;
		}
		float num2 = default;
		float value2 = default;
		int num = num2.CompareTo(value2);
		if ((int)(num & 0x80000000L) == 0)
		{
			float value3 = default;
			int num3 = num2.CompareTo(value3);
			int num4 = num3 - 1;
			bool flag = num4 < 0;
			int num5 = num3 ^ 1;
			int num6 = num3 ^ num4;
			int num7 = num5 & num6;
			bool flag2 = num7 < 0;
			if (flag != flag2)
			{
			}
			return (T)num3;
		}
		return (T)num;
	}

	public static T Max<T>(T value, T min)
	{
		//IL_0010: Expected Obj, but got I
		//IL_006e: Expected VT, but got I4
		//IL_0077: Invalid comparison between VT and I4
		//IL_0052: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ X0 (T)+38]");
		object obj = 0;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C996C");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [value @ X0 (T)+38]");
			obj = 0;
		}
		float num = default;
		float value2 = default;
		T val = (T)num.CompareTo(value2);
		if (val >= (object)0)
		{
		}
		return val;
	}

	public static bool Approximately(float a, float b)
	{
		//IL_002b: Invalid comparison between F4 and I4
		float num = Math.Abs(a);
		float num2 = num - 1E-06f;
		return num2 < 0f;
	}

	public static int FloorToInt(float val)
	{
		//IL_0018: Invalid comparison between F4 and I4
		//IL_0049: Expected I4, but got F4
		//IL_003c: Expected I4, but got I8
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FRINTM not yet implemented.\"");
		if (val == 2.139095E+09f)
		{
			return int.MinValue;
		}
		return (int)val;
	}

	public static int MasterFloat2Int(float value)
	{
		//IL_0019: Invalid comparison between F4 and I4
		//IL_004a: Expected I4, but got F4
		//IL_003d: Expected I4, but got I8
		float num = value * 10000f;
		if (num == 2.139095E+09f)
		{
			return int.MinValue;
		}
		return (int)num;
	}

	public static float MasterInt2Float(int value)
	{
		return (float)value * 0.0001f;
	}

	static RaceUtilMath()
	{
		//IL_0406: Expected VT, but got F4
		//IL_0450: Expected I4, but got F4
		//IL_045d: Expected VT, but got F4
		//IL_0012: Expected VT, but got F4
		//IL_0051: Expected VT, but got F4
		//IL_0095: Expected VT, but got F4
		//IL_00eb: Expected I4, but got F4
		//IL_00f8: Expected VT, but got F4
		//IL_0157: Expected VT, but got F4
		//IL_0192: Expected VT, but got F4
		//IL_01e5: Expected I4, but got F4
		//IL_01f2: Expected VT, but got F4
		//IL_0249: Expected I4, but got F4
		//IL_0256: Expected VT, but got F4
		//IL_02b2: Expected I4, but got F4
		//IL_02bf: Expected VT, but got F4
		//IL_0316: Expected I4, but got F4
		//IL_0323: Expected VT, but got F4
		//IL_037f: Expected I4, but got F4
		//IL_038c: Expected VT, but got F4
		//IL_03b1: Expected VT, but got I4
		System.Numerics.Vector2 vector = default;
		vector.X = 0f;
		System.Numerics.Vector2 vECTOR2_ZERO = (System.Numerics.Vector2)new System.Numerics.Vector2(0f, 0f).X;
		VECTOR2_ZERO = vECTOR2_ZERO;
		System.Numerics.Vector3 vector2 = default;
		vector2.Z = 0f;
		vector2.X = 0f;
		vector2 = new System.Numerics.Vector3(0f, 0f, 0f);
		int static_ = (int)vector2.Z;
		System.Numerics.Vector3 vECTOR3_ZERO = (System.Numerics.Vector3)vector2.X;
		RaceUtilMath.static_10 = static_;
		VECTOR3_ZERO = vECTOR3_ZERO;
		System.Numerics.Vector4 vector3 = default;
		vector3.X = 0f;
		System.Numerics.Vector4 vECTOR4_ZERO = (System.Numerics.Vector4)new System.Numerics.Vector4(0f, 0f, 0f, 0f).X;
		VECTOR4_ZERO = vECTOR4_ZERO;
		System.Numerics.Vector2 vector4 = default;
		vector4.X = 0f;
		System.Numerics.Vector2 vECTOR2_ONE = (System.Numerics.Vector2)new System.Numerics.Vector2(1f, 1f).X;
		VECTOR2_ONE = vECTOR2_ONE;
		System.Numerics.Vector2 vector5 = default;
		vector5.X = 0f;
		System.Numerics.Vector2 vECTOR2_HALF = (System.Numerics.Vector2)new System.Numerics.Vector2(0.5f, 0.5f).X;
		VECTOR2_HALF = vECTOR2_HALF;
		System.Numerics.Vector3 vector6 = default;
		vector6.Z = 0f;
		vector6.X = 0f;
		vector6 = new System.Numerics.Vector3(1f, 1f, 1f);
		int static_3c = (int)vector6.Z;
		System.Numerics.Vector3 vECTOR3_ONE = (System.Numerics.Vector3)vector6.X;
		RaceUtilMath.static_3c = static_3c;
		VECTOR3_ONE = vECTOR3_ONE;
		System.Numerics.Vector4 vector7 = default;
		vector7.X = 0f;
		System.Numerics.Vector4 vECTOR4_ONE = (System.Numerics.Vector4)new System.Numerics.Vector4(1f, 1f, 1f, 1f).X;
		VECTOR4_ONE = vECTOR4_ONE;
		System.Numerics.Vector2 vector8 = default;
		vector8.X = 0f;
		System.Numerics.Vector2 vECTOR2_UP = (System.Numerics.Vector2)new System.Numerics.Vector2(0f, 1f).X;
		VECTOR2_UP = vECTOR2_UP;
		System.Numerics.Vector3 vector9 = default;
		vector9.Z = 0f;
		vector9.X = 0f;
		vector9 = new System.Numerics.Vector3(0f, 1f, 0f);
		int static_2 = (int)vector9.Z;
		System.Numerics.Vector3 vECTOR3_UP = (System.Numerics.Vector3)vector9.X;
		RaceUtilMath.static_60 = static_2;
		VECTOR3_UP = vECTOR3_UP;
		System.Numerics.Vector3 vector10 = default;
		vector10.Z = 0f;
		vector10.X = 0f;
		vector10 = new System.Numerics.Vector3(0f, -1f, 0f);
		int static_6c = (int)vector10.Z;
		System.Numerics.Vector3 vECTOR3_DOWN = (System.Numerics.Vector3)vector10.X;
		RaceUtilMath.static_6c = static_6c;
		VECTOR3_DOWN = vECTOR3_DOWN;
		System.Numerics.Vector3 vector11 = default;
		vector11.Z = 0f;
		vector11.X = 0f;
		vector11 = new System.Numerics.Vector3(0f, 0f, 1f);
		int static_3 = (int)vector11.Z;
		System.Numerics.Vector3 vECTOR3_FORWARD = (System.Numerics.Vector3)vector11.X;
		RaceUtilMath.static_78 = static_3;
		VECTOR3_FORWARD = vECTOR3_FORWARD;
		System.Numerics.Vector3 vector12 = default;
		vector12.Z = 0f;
		vector12.X = 0f;
		vector12 = new System.Numerics.Vector3(1f, 0f, 0f);
		int static_4 = (int)vector12.Z;
		System.Numerics.Vector3 vECTOR3_RIGHT = (System.Numerics.Vector3)vector12.X;
		RaceUtilMath.static_84 = static_4;
		VECTOR3_RIGHT = vECTOR3_RIGHT;
		System.Numerics.Vector3 vector13 = default;
		vector13.Z = 0f;
		vector13.X = 0f;
		vector13 = new System.Numerics.Vector3(0f, 0f, -1f);
		int static_5 = (int)vector13.Z;
		System.Numerics.Vector3 vECTOR3_BACK = (System.Numerics.Vector3)vector13.X;
		RaceUtilMath.static_90 = static_5;
		VECTOR3_BACK = vECTOR3_BACK;
		UnityEngine.Quaternion identity = System.Numerics.Quaternion.get_Identity();
		QUATERNION_IDENTITY = (System.Numerics.Quaternion)0;
		RaceUtilMath.static_98 = 0f;
		RaceUtilMath.static_9c = -1.0;
		RaceUtilMath.static_a0 = 1.0;
	}
}

