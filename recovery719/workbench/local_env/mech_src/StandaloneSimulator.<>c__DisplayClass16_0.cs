internal sealed class <>c__DisplayClass16_0
{
	public int paramIndexHorseIndex;

	public RaceSimulateEventData other;

	public int skillParamIndexSkillId;

	internal bool <IsSameType>b__0(RaceSimulateEventData x)
	{
		int[] param = x.param;
		int num = paramIndexHorseIndex;
		RaceSimulateEventData raceSimulateEventData = other;
		int[] param2 = raceSimulateEventData.param;
		int num2 = param[num];
		int num3 = param2[num];
		if (num2 == num3)
		{
			int num4 = skillParamIndexSkillId;
			int num5 = param[num4];
			int num6 = param2[num4];
			int num7 = num5 - num6;
			return num7 == 0;
		}
		return false;
	}

	internal bool <IsSameType>b__1(RaceSimulateEventData x)
	{
		int[] param = x.param;
		int num = paramIndexHorseIndex;
		RaceSimulateEventData raceSimulateEventData = other;
		int[] param2 = raceSimulateEventData.param;
		int num2 = param[num];
		int num3 = param2[num];
		int num4 = num2 - num3;
		return num4 == 0;
	}
}

