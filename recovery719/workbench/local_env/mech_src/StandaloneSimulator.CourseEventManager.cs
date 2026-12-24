public class CourseEventManager
{
	private CourseEventParam _eventParam;

	private float _firstCornerDistance;

	public void Init(CourseParamTable courseParamTable)
	{
		(_eventParam = new CourseEventParam()).InitCourseEvent(courseParamTable);
		CourseEventParam eventParam = _eventParam;
		float firstCornerDistance = eventParam.CalcFirstCornerDistance();
		_firstCornerDistance = firstCornerDistance;
	}

	public List<CourseParam> GetCourseEventList()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<CourseEventList>k__BackingField;
	}

	public CourseParam[] GetCourseEventCorner()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<CourseEventCorner>k__BackingField;
	}

	public CourseParam[] GetCourseEventStraight()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<CourseEventStraight>k__BackingField;
	}

	public CourseParam[] GetCourseEventSlope()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<CourseEventSlope>k__BackingField;
	}

	public float GetFirstCornerDistance()
	{
		return _firstCornerDistance;
	}

	[SpecialName]
	public float get_FirstMoveLanePointDistance()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<FirstMoveLanePointDistance>k__BackingField;
	}

	[SpecialName]
	public bool get_IsEnableFirstMoveLane()
	{
		//IL_0025: Invalid comparison between F4 and I4
		//IL_0034: Invalid comparison between F4 and I4
		//IL_0047: Expected Obj, but got F4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		CourseEventParam eventParam = _eventParam;
		float num = eventParam.<FirstMoveLanePointDistance>k__BackingField;
		bool flag = num < 0f;
		bool flag2 = num == 0f;
		object obj = num ^ num;
		object obj2 = num & obj;
		bool flag3 = (nint)obj2 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	[SpecialName]
	public bool get_IsFirstMoveLaneIsIn()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<IsEmptyInMove>k__BackingField;
	}

	[SpecialName]
	public bool get_IsExistLastStraightEvent()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<IsExistLastStraightEvent>k__BackingField;
	}

	public void Init(CourseParamTable courseParamTable, Mode bootMode)
	{
		(_eventParam = new CourseEventParam()).InitCourseEvent(courseParamTable, bootMode);
		CourseEventParam eventParam = _eventParam;
		float firstCornerDistance = eventParam.CalcFirstCornerDistance();
		_firstCornerDistance = firstCornerDistance;
	}

	[SpecialName]
	public float get_FirstBgmStopDistance()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<FirstBgmStopDistance>k__BackingField;
	}

	[SpecialName]
	public float get_SecondBgmPlayDistance()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<SecondBgmPlayDistance>k__BackingField;
	}

	[SpecialName]
	public Dictionary<CrowdMode, float> get_RaceResidentCrowdDistanceDict()
	{
		CourseEventParam eventParam = _eventParam;
		return eventParam.<RaceResidentCrowdDistanceDict>k__BackingField;
	}
}

