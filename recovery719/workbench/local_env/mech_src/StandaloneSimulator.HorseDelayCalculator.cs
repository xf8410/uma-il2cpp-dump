public abstract class HorseDelayCalculator
{
	private const float GOOD_START_DELAY_RATE = 0.2f;

	private const float BAD_START_DELAY_RATE = 0.8f;

	public static bool IsGoodStart(float delayTime, float delayTimeMax)
	{
		//IL_0028: Invalid comparison between F4 and I4
		//IL_0037: Invalid comparison between F4 and I4
		//IL_004a: Expected Obj, but got F4
		//IL_0057: Expected Obj, but got F4
		float num = delayTimeMax * 0.2f;
		float num2 = num - delayTime;
		bool flag = num2 < 0f;
		bool flag2 = num2 == 0f;
		object obj = num ^ delayTime;
		object obj2 = num ^ num2;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	public static bool IsBadStart(float delayTime, float delayTimeMax)
	{
		//IL_0028: Invalid comparison between F4 and I4
		float num = delayTimeMax * 0.8f;
		float num2 = num - delayTime;
		return num2 < 0f;
	}

	private static float _GetGoodStartDelayTime(float startDelayMax)
	{
		return startDelayMax * 0.2f;
	}

	private static float _GetBadStartDelayTime(float startDelayMax)
	{
		return startDelayMax * 0.8f;
	}
}

