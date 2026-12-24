public abstract class HorseInitialLaneCalculator
{
	private const int LANE_EXTRA_SPACE_AFTER_8_INDEX = 7;

	public const float LANE_EXTRA_SPACE_AFTER_8 = 0.0333333f;

	private const int LANE_EXTRA_SPACE_AFTER_9_INDEX = 8;

	public const float LANE_EXTRA_SPACE_AFTER_9 = 0.0333333f;

	private const int LANE_EXTRA_SPACE_AFTER_14_INDEX = 13;

	public const float LANE_EXTRA_SPACE_AFTER_14 = 0.103333f;

	public static float CalcInitialLane(int horseIndex, InitialLaneType type, bool isHalfGate, float maxLaneDistance, int horseNum, bool isOuterPlaceRace)
	{
		//IL_0388: Expected Obj, but got I4
		//IL_017f: Expected Obj, but got I4
		int num = horseNum - horseIndex;
		float num2 = (float)horseIndex * (1f / 18f);
		float num3 = (float)num * (1f / 18f);
		bool flag = !isOuterPlaceRace;
		float num4 = maxLaneDistance - num3;
		if (flag)
		{
			num4 = num2;
		}
		bool flag7;
		bool flag8;
		bool flag9;
		float num14;
		if (type != InitialLaneType.ExtraSpaceAfter9)
		{
			if (type != InitialLaneType.ExtraSpaceAfter14)
			{
				if (type == InitialLaneType.ExtraSpaceAfter8 && !isHalfGate)
				{
					int num5 = horseIndex - 7;
					bool flag2 = num5 < 0;
					bool flag3 = num5 == 0;
					int num6 = horseIndex ^ 7;
					int num7 = horseIndex ^ num5;
					int num8 = num6 & num7;
					bool flag4 = num8 < 0;
					float num9 = num4 + 1f / 30f;
					bool flag5 = flag2 == flag4;
					bool flag6 = !flag3;
					object obj = flag5 & flag6;
					object obj2 = ~obj;
					if (obj2 == null)
					{
						num4 = num9;
					}
					return num4;
				}
				goto IL_0349;
			}
			int num10 = horseIndex - 13;
			flag7 = num10 < 0;
			flag8 = num10 == 0;
			int num11 = horseIndex ^ 0xD;
			int num12 = horseIndex ^ num10;
			int num13 = num11 & num12;
			flag9 = num13 < 0;
			num14 = 0.10333333f;
		}
		else if (isOuterPlaceRace)
		{
			int num15 = horseNum - 9;
			int num16 = num15 - horseIndex;
			flag7 = num16 < 0;
			flag8 = num16 == 0;
			int num17 = num15 ^ horseIndex;
			int num18 = num15 ^ num16;
			int num19 = num17 & num18;
			flag9 = num19 < 0;
			num14 = -1f / 30f;
		}
		else
		{
			int num20 = horseIndex - 8;
			flag7 = num20 < 0;
			flag8 = num20 == 0;
			int num21 = horseIndex ^ 8;
			int num22 = horseIndex ^ num20;
			int num23 = num21 & num22;
			flag9 = num23 < 0;
			num14 = 1f / 30f;
		}
		float num24 = num4 + num14;
		bool flag10 = flag7 == flag9;
		bool flag11 = !flag8;
		object obj3 = flag10 & flag11;
		object obj4 = ~obj3;
		if (obj4 == null)
		{
			num4 = num24;
		}
		goto IL_0349;
		IL_0349:
		return num4;
	}
}

