internal sealed class <>c__DisplayClass48_0
{
	public int horseIdx;

	public int skillId;

	public bool hasSkillDetailIndexInParams;

	public int skillDetailIndex;

	internal bool <FindLatestSkillEvent>b__0(RaceSimulateEventData x)
	{
		SimulateEventType type = x.type;
		if (type == (SimulateEventType)3)
		{
			int[] param = x.param;
			int num = param.Length;
			int num2 = param[0];
			int num3 = horseIdx;
			if (num2 == num3)
			{
				int num4 = param[1];
				int num5 = skillId;
				if (num4 == num5)
				{
					if (!hasSkillDetailIndexInParams)
					{
						return true;
					}
					if (num >= 4)
					{
						int num6 = param[3];
						int num7 = skillDetailIndex;
						int num8 = num6 - num7;
						return num8 == 0;
					}
				}
			}
		}
		return false;
	}
}

