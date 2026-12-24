public abstract class HorseSlopeCalculator
{
	public static float ClampEulerX2SlopeAngle(float eulerX)
	{
		//IL_000d: Invalid comparison between F4 and I8
		//IL_0125: Expected F4, but got I4
		//IL_0033: Invalid comparison between F4 and I4
		//IL_007d: Invalid comparison between F4 and I4
		//IL_008c: Invalid comparison between F4 and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		//IL_00ad: Expected Obj, but got F4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected I4, but got Unknown
		//IL_00ef: Expected Obj, but got I4
		//IL_0142: Invalid comparison between F4 and I8
		//IL_0162: Expected I4, but got F4
		float num = default;
		bool flag = num < 3.2833536E+09f;
		int num2 = 0;
		if (!flag)
		{
			bool flag2 = num > 1.13587E+09f;
			num2 = 0;
			if (!flag2)
			{
				float num3 = num + 3.2833536E+09f;
				float num4 = num - 1.1274813E+09f;
				bool flag3 = num4 < 0f;
				bool flag4 = num4 == 0f;
				int num5 = num ^ 0x43340000;
				object obj = num ^ num4;
				int num6 = num5 & obj;
				bool flag5 = num6 < 0;
				bool flag6 = flag3 == flag5;
				bool flag7 = !flag4;
				object obj2 = flag6 & flag7;
				object obj3 = ~obj2;
				if (obj3 == null)
				{
					num = num3;
				}
				float num7 = num + 1.13587E+09f;
				if (num < 3.274965E+09f)
				{
					num = num7;
				}
				num2 = (int)(0f - num);
			}
		}
		return num2;
	}

	public static SlopeType SlopePer2SlopeType(float slopePer)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_002f: Invalid comparison between F4 and I4
		if (slopePer > 0f)
		{
			return SlopeType.Up;
		}
		if (slopePer < 0f)
		{
			return SlopeType.Down;
		}
		return SlopeType.Null;
	}

	public static float CalcUpSlopeAddSpeed(SlopeParam paramDefine, float pow, float slopePer)
	{
		//IL_00a4: Invalid comparison between F4 and I4
		//IL_0096: Expected F4, but got I4
		//IL_0068: Invalid comparison between F4 and I4
		//IL_0088: Expected F4, but got I4
		float result;
		if (slopePer > 0f)
		{
			float upSlopeAddSpeedVal = paramDefine.UpSlopeAddSpeedVal1;
			float num = Math.Abs(slopePer);
			float num2 = upSlopeAddSpeedVal / pow;
			float num3 = num * num2;
			float num4 = num * num2;
			result = 0f - num4;
			if (num3 < 0f)
			{
				result = 0f;
			}
		}
		else
		{
			result = 0f;
		}
		return result;
	}

	public static float CalcDownSlopeAddSpeed(SlopeParam paramDefine, float slopePer)
	{
		//IL_0087: Invalid comparison between F4 and I4
		//IL_0079: Expected F4, but got I4
		if (slopePer < 0f)
		{
			float downSlopeAddSpeedVal = paramDefine.DownSlopeAddSpeedVal1;
			float downSlopeAddSpeedVal2 = paramDefine.DownSlopeAddSpeedVal2;
			float num = Math.Abs(slopePer);
			float num2 = num / downSlopeAddSpeedVal2;
			float val = downSlopeAddSpeedVal + num2;
			return Math.Max(val, 0f);
		}
		return 0f;
	}

	public static float CalcDownSlopeAccelStartPer(SlopeParam paramDefine, float wiz)
	{
		float downSlopeAddSpeedStartWizRate = paramDefine.DownSlopeAddSpeedStartWizRate;
		float val = downSlopeAddSpeedStartWizRate * wiz;
		return Math.Min(val, 100f);
	}

	public static float CalcDownSlopeAccelEndPer(SlopeParam paramDefine)
	{
		return paramDefine.DownSlopeAddSpeedEndPer;
	}
}

