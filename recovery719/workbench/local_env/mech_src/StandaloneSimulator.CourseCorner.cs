public class CourseCorner : ICourseAttribute
{
	private float <StartDistance>k__BackingField;

	private float <EndDistance>k__BackingField;

	public readonly int cornerNumber;

	private bool <IsFinalCorner>k__BackingField;

	[SpecialName]
	public float get_StartDistance()
	{
		return <StartDistance>k__BackingField;
	}

	[SpecialName]
	public void set_StartDistance(float value)
	{
		<StartDistance>k__BackingField = value;
	}

	[SpecialName]
	public float get_EndDistance()
	{
		return <EndDistance>k__BackingField;
	}

	[SpecialName]
	private void set_EndDistance(float value)
	{
		<EndDistance>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsFinalCorner()
	{
		return <IsFinalCorner>k__BackingField;
	}

	[SpecialName]
	private void set_IsFinalCorner(bool value)
	{
		<IsFinalCorner>k__BackingField = value;
	}

	public CourseCorner(int number, float start, float end, bool isFinalCorner)
	{
		cornerNumber = number;
		<StartDistance>k__BackingField = start;
		<EndDistance>k__BackingField = end;
		<IsFinalCorner>k__BackingField = isFinalCorner;
	}
}

