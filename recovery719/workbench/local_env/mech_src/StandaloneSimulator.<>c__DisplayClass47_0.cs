internal sealed class <>c__DisplayClass47_0
{
	public SimulateEventType type;

	public int horseIdx;

	internal bool <UpdateLatestEvent>b__0(RaceSimulateEventData x)
	{
		SimulateEventType simulateEventType = x.type;
		SimulateEventType simulateEventType2 = type;
		if (simulateEventType == simulateEventType2)
		{
			int[] param = x.param;
			int num = param[0];
			int num2 = horseIdx;
			int num3 = num - num2;
			return num3 == 0;
		}
		return false;
	}
}

