public sealed class HorseVisibleCalculator : IHorseVisibleCalculator
{
	public const float VISIBLE_LANEDISTANCE_MIN = 0.111111f;

	public const float VISIBLE_LANEDISTANCE_MAX = 0.75f;

	private AroundHorse[] <VisibleHorses>k__BackingField;

	private int <VisibleHorseCount>k__BackingField;

	[SpecialName]
	public AroundHorse[] get_VisibleHorses()
	{
		return <VisibleHorses>k__BackingField;
	}

	[SpecialName]
	private void set_VisibleHorses(AroundHorse[] value)
	{
		<VisibleHorses>k__BackingField = value;
	}

	[SpecialName]
	public int get_VisibleHorseCount()
	{
		return <VisibleHorseCount>k__BackingField;
	}

	[SpecialName]
	private void set_VisibleHorseCount(int value)
	{
		<VisibleHorseCount>k__BackingField = value;
	}

	public HorseVisibleCalculator(int horseNum)
	{
		AroundHorse[] array = new AroundHorse[horseNum];
		<VisibleHorses>k__BackingField = array;
		<VisibleHorseCount>k__BackingField = 0;
	}

	public void CheckVisible(float visibleDistanceMax, AroundHorse horse)
	{
		if (IsVisible(visibleDistanceMax, horse))
		{
			AroundHorse[] array = <VisibleHorses>k__BackingField;
			int num = <VisibleHorseCount>k__BackingField;
			if (horse != null)
			{
			}
			array[num] = horse;
			int num2 = <VisibleHorseCount>k__BackingField;
			int num3 = num2 + 1;
			<VisibleHorseCount>k__BackingField = num3;
		}
	}

	public void Clear()
	{
		Array array = <VisibleHorses>k__BackingField;
		<VisibleHorseCount>k__BackingField = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ X0_v1 (System.Array)+18]");
		int length = 0;
		Array.Clear(array, 0, length);
	}

	private bool IsVisible(float visibleDistanceMax, AroundHorse horse)
	{
		//IL_0040: Invalid comparison between F4 and I4
		//IL_0069: Invalid comparison between F4 and I4
		//IL_00ee: Invalid comparison between F4 and I4
		//IL_00fd: Invalid comparison between F4 and I4
		//IL_0110: Expected Obj, but got F4
		//IL_011d: Expected Obj, but got F4
		float distanceGap = horse.distanceGap;
		bool flag = distanceGap > visibleDistanceMax;
		bool result = false;
		if (!flag)
		{
			bool flag2 = !(visibleDistanceMax > 0f);
			result = false;
			if (!flag2)
			{
				bool flag3 = distanceGap < 0f;
				result = false;
				if (!flag3)
				{
					float num = distanceGap / visibleDistanceMax;
					float laneGapAbs = horse.laneGapAbs;
					float num2 = num * (23f / 36f);
					float num3 = num2 + 1f / 9f;
					float num4 = num3 * 0.5f;
					float num5 = laneGapAbs - num4;
					bool flag4 = num5 < 0f;
					bool flag5 = num5 == 0f;
					object obj = laneGapAbs ^ num4;
					object obj2 = laneGapAbs ^ num5;
					object obj3 = obj & obj2;
					bool flag6 = (nint)obj3 < 0;
					bool flag7 = flag4 == flag6;
					bool flag8 = !flag7;
					bool flag9 = flag8 | flag5;
					result = flag9;
				}
			}
		}
		return result;
	}

	private bool CalcVisibleLaneDistance(float visibleDistanceMax, float distanceGap, out float retLaneDistanceAbs)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_0023: Invalid comparison between F4 and I4
		//IL_0041: Expected Obj, but got I4
		//IL_004a: Invalid comparison between F4 and I4
		//IL_0073: Invalid comparison between F4 and I4
		//IL_0082: Invalid comparison between F4 and I4
		//IL_0095: Expected Obj, but got F4
		//IL_00a2: Expected Obj, but got F4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00f1: Expected Obj, but got I4
		//IL_00fe: Expected I4, but got Obj
		//IL_0119: Expected F4, but got I4
		bool flag = visibleDistanceMax < 0f;
		bool flag2 = !flag;
		bool flag3 = visibleDistanceMax == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		bool flag5 = distanceGap < 0f;
		bool flag6 = !flag5;
		float num = distanceGap - visibleDistanceMax;
		bool flag7 = num < 0f;
		bool flag8 = num == 0f;
		object obj2 = distanceGap ^ visibleDistanceMax;
		object obj3 = distanceGap ^ num;
		object obj4 = obj2 & obj3;
		bool flag9 = (nint)obj4 < 0;
		object obj5 = obj & flag6;
		bool flag10 = flag7 == flag9;
		bool flag11 = !flag10;
		object obj6 = flag11 | flag8;
		bool flag12 = (byte)(obj6 & obj5) != 0;
		bool flag13 = !flag12;
		float value = 0f;
		if (!flag13)
		{
			float num2 = distanceGap / visibleDistanceMax;
			float num3 = num2 * (23f / 36f);
			float num4 = num3 + 1f / 9f;
			value = num4 * 0.5f;
		}
		retLaneDistanceAbs.m_value = value;
		return flag12;
	}
}

