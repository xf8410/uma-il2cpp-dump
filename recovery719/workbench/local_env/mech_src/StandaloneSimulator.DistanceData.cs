public class DistanceData
{
	private readonly float <startDistance>k__BackingField;

	private float <finishDistance>k__BackingField;

	[SpecialName]
	public float get_startDistance()
	{
		return <startDistance>k__BackingField;
	}

	[SpecialName]
	public float get_finishDistance()
	{
		return <finishDistance>k__BackingField;
	}

	[SpecialName]
	private void set_finishDistance(float value)
	{
		<finishDistance>k__BackingField = value;
	}

	public DistanceData(float startDistance, float finishDistance)
	{
		<startDistance>k__BackingField = startDistance;
		<finishDistance>k__BackingField = finishDistance;
	}

	public void UpdateFinishDistance(float curDistance)
	{
		<finishDistance>k__BackingField = curDistance;
	}
}

