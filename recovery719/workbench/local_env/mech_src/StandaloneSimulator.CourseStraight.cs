public class CourseStraight : ICourseAttribute
{
	public const int FRONT_TYPE_NUMBER_NULL = -1;

	private float <StartDistance>k__BackingField;

	private float <EndDistance>k__BackingField;

	private float <Range>k__BackingField;

	public readonly StraightFrontType frontType;

	public readonly int FrontTypeNumber = -1;

	private readonly bool _isLast;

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
	public float get_Range()
	{
		return <Range>k__BackingField;
	}

	[SpecialName]
	public void set_Range(float value)
	{
		<Range>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsLast()
	{
		return _isLast;
	}

	public CourseStraight(float start, float end, StraightFrontType type, int typeNumber, bool isLast)
	{
		//IL_000f: Expected I4, but got I8
		<StartDistance>k__BackingField = start;
		<EndDistance>k__BackingField = end;
		frontType = type;
		FrontTypeNumber = typeNumber;
		_isLast = isLast;
	}
}

