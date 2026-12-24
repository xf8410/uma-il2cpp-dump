public class RaceSimulateEventData
{
	public const int COMMON_PARAM_INDEX_HORSE_INDEX = 0;

	public const int SKILL_PARAM_INDEX_SKILL_ID = 1;

	public const int SKILL_PARAM_INDEX_SKILL_DETAIL_INDEX = 3;

	public const int MIN_ACTIVATE_COUNT = 1;

	public const int DEFAULT_CONTINUOUS_FINISH_TIME = 0;

	public float frameTime;

	public DistanceData distanceData;

	public SimulateEventType type;

	public int[] param;

	public int activate_count;

	public int RaceAnalyzeSkillId;

	public List<SkillEffectCategory> RaceAnalyzeSkillCategoryList = new List<SkillEffectCategory>();

	public SkillRarity RaceAnalyzeSkillRarity = SkillRarity.Rarity1;

	public byte[] IntArray2Bytes(int[] array)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		int num = array.Length;
		int num2 = num << 2;
		byte[] array2 = new byte[num2];
		int num3 = array.Length;
		if (num3 >= 1)
		{
			object obj = array + 32;
			int num4 = 0;
			int num5 = 0;
			int num6;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ X23_v4+v60 @ X21_v5 (System.Int32)]");
				int value = 0;
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Copy(bytes, 0, array2, num5, 4);
				num6 = array.Length;
				num4++;
				num5 += 4;
			}
			while (num4 < num6);
		}
		return array2;
	}

	public unsafe void ToStr(StringBuilder buf)
	{
		//IL_00eb: Expected Ref, but got F4
		//IL_00f8: Expected Obj, but got Ref
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		float num = (float)this + 16f;
		string text = ((float*)num)->ToString();
		object obj = default;
		string text2 = ((Enum)(&obj)).ToString();
		string value = text + "," + text2 + ",";
		StringBuilder stringBuilder = buf.Append(value);
		int[] array = param;
		int num2 = 32;
		int num3 = 0;
		string text3;
		while (true)
		{
			int num4 = array.Length;
			bool flag = num3 >= num4;
			text3 = "\n";
			if (flag)
			{
				break;
			}
			int num5 = array + num2;
			num3++;
			int num6 = num2 + 4;
			string text4 = ((int*)num5)->ToString();
			string value2 = text4 + ",";
			StringBuilder stringBuilder2 = buf.Append(value2);
			array = param;
			num2 = num6;
		}
		string value3 = text3;
		StringBuilder stringBuilder3 = buf.Append(value3);
	}

	public bool IsSameType(RaceSimulateEventData other)
	{
		//IL_00c0: Expected Obj, but got I
		//IL_00d0: Expected Obj, but got I
		//IL_00e0: Expected Obj, but got I
		<>c__DisplayClass16_0 obj = new <>c__DisplayClass16_0();
		obj.other = other;
		SimulateEventType simulateEventType = type;
		SimulateEventType simulateEventType2 = other.type;
		if (simulateEventType == simulateEventType2)
		{
			obj.paramIndexHorseIndex = 0;
			obj.skillParamIndexSkillId = 1;
			IntPtr method = default;
			Predicate<RaceSimulateEventData> predicate = new Predicate<RaceSimulateEventData>(obj, method);
			IntPtr intPtr = (IntPtr)((simulateEventType != (SimulateEventType)3) ? 0 : 0);
			method = intPtr;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X0_v8 (System.Predicate`1<StandaloneSimulator.RaceSimulateEventData>)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X0_v8 (System.Predicate`1<StandaloneSimulator.RaceSimulateEventData>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X0_v8 (System.Predicate`1<StandaloneSimulator.RaceSimulateEventData>)+28]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v132 @ X3_v3 (should have been resolved before IL gen)");
		}
		return false;
	}

	public void Deserialize(byte[] bytes, int version)
	{
		if (version < 100000005)
		{
			if (version == 100000004)
			{
				int num = _Deserialize_Ver20200406_OrNewer(bytes);
				int retOffset = num;
				byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
				int num2 = b & 0xFF;
				activate_count = num2;
			}
			else
			{
				int num3 = _Deserialize_Ver20200406_OrNewer(bytes);
			}
		}
		else
		{
			int num4 = _Deserialize_Ver100000005_OrNewer(bytes);
		}
	}

	private int _Deserialize_Ver100000005_OrNewer(byte[] bytes)
	{
		int num = _Deserialize_Ver20200406_OrNewer(bytes);
		int retOffset = default;
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		int num2 = b & 0xFF;
		activate_count = num2;
		float num3 = BitConverter.ToSingle(bytes, retOffset);
		int startIndex = retOffset + 4;
		float num4 = BitConverter.ToSingle(bytes, startIndex);
		int result = retOffset + 8;
		DistanceData distanceData = new DistanceData();
		distanceData.<startDistance>k__BackingField = num3;
		distanceData.<finishDistance>k__BackingField = num4;
		this.distanceData = distanceData;
		return result;
	}

	private int _Deserialize_Ver100000004_OrNewer(byte[] bytes)
	{
		int num = _Deserialize_Ver20200406_OrNewer(bytes);
		int retOffset = default;
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		int num2 = b & 0xFF;
		activate_count = num2;
		return retOffset;
	}

	private int _Deserialize_Ver20200406_OrNewer(byte[] bytes)
	{
		float num = BitConverter.ToSingle(bytes, 0);
		frameTime = num;
		int retOffset = default;
		SimulateEventType simulateEventType = (SimulateEventType)RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		type = simulateEventType;
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		int num2 = b & 0xFF;
		int[] array = (param = new int[num2]);
		int num3 = retOffset;
		int num4 = 0;
		bool flag2;
		do
		{
			int num5 = array.Length;
			if (num4 < num5)
			{
				int num6 = BitConverter.ToInt32(bytes, num3);
				array[num4] = num6;
				int[] array2 = param;
				num3 += 4;
				num4++;
				bool flag = array2 == null;
				flag2 = !flag;
				array = array2;
				continue;
			}
			return num3;
		}
		while (flag2);
		throw new NullReferenceException();
	}
}

