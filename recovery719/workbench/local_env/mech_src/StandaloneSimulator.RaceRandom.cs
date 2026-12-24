public class RaceRandom : IRaceRandomGenerator
{
	private Random _random;

	public RaceRandom()
	{
		Random random = new Random();
		_random = random;
	}

	public RaceRandom(int seed)
	{
		Random random = new Random(seed);
		_random = random;
	}

	public int GetRandom(int min, int max)
	{
		//IL_000a: Expected I4, but got Obj
		//IL_0044: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I
		int num = (int)_random;
		if (num != 0)
		{
			int value = num.m_value;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3 @ X8_v1 (System.Int32)+198]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3 @ X8_v1 (System.Int32)+1A0]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v4 @ X4_v1 (should have been resolved before IL gen)");
		}
		return num;
	}

	public int GetRandom(int max)
	{
		//IL_000a: Expected I4, but got Obj
		//IL_0044: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I
		int num = (int)_random;
		if (num != 0)
		{
			int value = num.m_value;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3 @ X8_v1 (System.Int32)+198]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3 @ X8_v1 (System.Int32)+1A0]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v7 @ X4_v1 (should have been resolved before IL gen)");
		}
		return num;
	}

	public float GetRandom(float min, float max)
	{
		//IL_007e: Expected F4, but got I4
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected F4, but got I
		//IL_006f: Expected F4, but got I
		Random random = _random;
		if (random != null)
		{
			nint num = (nint)random;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ X8_v3 (Il2CppClass<System.Random>)+1C0]");
			float min2 = 0f;
			double num2 = random.NextDouble();
			float num3 = Math.Abs(max);
			float num4 = num3 * min;
			float result = num4 + min;
			float max2 = default;
			float num5 = RaceUtilMath.Clamp(0f, min2, max2);
			return result;
		}
		return 0f;
	}

	public float GetRandom(float max)
	{
		return GetRandom(0f, max);
	}
}

