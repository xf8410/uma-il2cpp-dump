public class CourseSlope : ICourseAttribute
{
	private readonly float <StartDistance>k__BackingField;

	private readonly float <EndDistance>k__BackingField;

	private readonly SlopeType <SlopeType>k__BackingField;

	private readonly float <SlopePer>k__BackingField;

	private bool <IsContinuousSameTypeSlope>k__BackingField;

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
	public void set_EndDistance(float value)
	{
		<EndDistance>k__BackingField = value;
	}

	[SpecialName]
	public SlopeType get_SlopeType()
	{
		return <SlopeType>k__BackingField;
	}

	[SpecialName]
	public void set_SlopeType(SlopeType value)
	{
		<SlopeType>k__BackingField = value;
	}

	[SpecialName]
	public float get_SlopePer()
	{
		return <SlopePer>k__BackingField;
	}

	[SpecialName]
	public void set_SlopePer(float value)
	{
		<SlopePer>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsContinuousSameTypeSlope()
	{
		return <IsContinuousSameTypeSlope>k__BackingField;
	}

	[SpecialName]
	private void set_IsContinuousSameTypeSlope(bool value)
	{
		<IsContinuousSameTypeSlope>k__BackingField = value;
	}

	public CourseSlope(SlopeType type, float start, float end, float slopePer)
	{
		<SlopeType>k__BackingField = type;
		<StartDistance>k__BackingField = start;
		<EndDistance>k__BackingField = end;
		<SlopePer>k__BackingField = slopePer;
	}

	public void SetContinuousSameTypeSlopeFlag()
	{
		<IsContinuousSameTypeSlope>k__BackingField = true;
	}
}

