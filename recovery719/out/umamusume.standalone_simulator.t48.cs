
// ===== chunk: 297 types from umamusume.dll =====
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface ICourseAttribute
{
	[SpecialName]
	float get_StartDistance();

	[SpecialName]
	float get_EndDistance();
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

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

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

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

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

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

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public class CourseEventParam
{
	private List<CourseParam> <CourseEventList>k__BackingField;

	private CourseParam[] <CourseEventCorner>k__BackingField;

	private CourseParam[] <CourseEventStraight>k__BackingField;

	private CourseParam[] <CourseEventSlope>k__BackingField;

	private float <FirstMoveLanePointDistance>k__BackingField;

	private bool <IsEmptyInMove>k__BackingField;

	private bool <IsExistLastStraightEvent>k__BackingField;

	private const float SECOND_BGM_DISTANCE_NULL = -1f;

	private float <FirstBgmStopDistance>k__BackingField = 0f;

	private float <SecondBgmPlayDistance>k__BackingField;

	private Dictionary<CrowdMode, float> <RaceResidentCrowdDistanceDict>k__BackingField = new Dictionary<CrowdMode, float>();

	[SpecialName]
	public List<CourseParam> get_CourseEventList()
	{
		return <CourseEventList>k__BackingField;
	}

	[SpecialName]
	private void set_CourseEventList(List<CourseParam> value)
	{
		<CourseEventList>k__BackingField = value;
	}

	[SpecialName]
	public CourseParam[] get_CourseEventCorner()
	{
		return <CourseEventCorner>k__BackingField;
	}

	[SpecialName]
	private void set_CourseEventCorner(CourseParam[] value)
	{
		<CourseEventCorner>k__BackingField = value;
	}

	[SpecialName]
	public CourseParam[] get_CourseEventStraight()
	{
		return <CourseEventStraight>k__BackingField;
	}

	[SpecialName]
	private void set_CourseEventStraight(CourseParam[] value)
	{
		<CourseEventStraight>k__BackingField = value;
	}

	[SpecialName]
	public CourseParam[] get_CourseEventSlope()
	{
		return <CourseEventSlope>k__BackingField;
	}

	[SpecialName]
	private void set_CourseEventSlope(CourseParam[] value)
	{
		<CourseEventSlope>k__BackingField = value;
	}

	[SpecialName]
	public float get_FirstMoveLanePointDistance()
	{
		return <FirstMoveLanePointDistance>k__BackingField;
	}

	[SpecialName]
	private void set_FirstMoveLanePointDistance(float value)
	{
		<FirstMoveLanePointDistance>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsEnableFirstMoveLane()
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_0022: Invalid comparison between F4 and I4
		//IL_0035: Expected Obj, but got F4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		float num = <FirstMoveLanePointDistance>k__BackingField;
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
	public bool get_IsEmptyInMove()
	{
		return <IsEmptyInMove>k__BackingField;
	}

	[SpecialName]
	private void set_IsEmptyInMove(bool value)
	{
		<IsEmptyInMove>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsExistLastStraightEvent()
	{
		return <IsExistLastStraightEvent>k__BackingField;
	}

	[SpecialName]
	private void set_IsExistLastStraightEvent(bool value)
	{
		<IsExistLastStraightEvent>k__BackingField = value;
	}

	public CourseEventParam()
	{
		<CourseEventList>k__BackingField = new List<CourseParam>();
		<FirstMoveLanePointDistance>k__BackingField = 0f;
		<IsEmptyInMove>k__BackingField = true;
	}

	public void InitCourseEvent(CourseParamTable courseParamTable)
	{
		if (!(null != courseParamTable))
		{
			return;
		}
		CourseParam[] courseParams = courseParamTable.courseParams;
		int num = courseParams.Length;
		if (num >= 1)
		{
			int num2 = num - 1;
			int num3 = 0;
			while (true)
			{
				CourseParam courseEvent = courseParams[num3];
				_AddCourseEvent(courseEvent);
				if (num2 == num3)
				{
					break;
				}
				courseParams = courseParamTable.courseParams;
				num3++;
			}
		}
		List<CourseParam> list = <CourseEventList>k__BackingField;
		Comparison<CourseParam> comparison = <>c.static_8;
		if (comparison == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			comparison = (<>c.static_8 = (CourseParam a, CourseParam b) =>
			{
				//IL_0050: Expected I4, but got I8
				float distance = a._distance;
				float distance2 = b._distance;
				if (distance < distance2)
				{
					return -1;
				}
				return (distance > distance2) ? 1 : 0;
			});
		}
		list.Sort(comparison);
		_CacheEvent();
		_CacheFirstMoveLanePoint();
		CacheIsExistLastStraightEvent();
	}

	private void _CacheEvent()
	{
		IEnumerable<CourseParam> source = (IEnumerable<CourseParam>)<CourseEventList>k__BackingField;
		Func<, > func = <>c.static_10;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_10 = (CourseParam e) =>
			{
				CourseParamType paramType = e._paramType;
				return paramType == CourseParamType.Corner;
			});
		}
		IEnumerable<CourseParam> source2 = Enumerable.Where(source, func);
		object obj = Enumerable.ToArray(source2);
		<CourseEventCorner>k__BackingField = (CourseParam[])obj;
		IEnumerable<CourseParam> source3 = (IEnumerable<CourseParam>)<CourseEventList>k__BackingField;
		Func<, > func2 = <>c.static_18;
		if (func2 == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			func2 = (Func<, >)(object)(<>c.static_18 = (CourseParam e) =>
			{
				//IL_0020: Expected Obj, but got I4
				CourseParamType paramType = e._paramType;
				object obj4 = paramType - 2;
				return obj4 == null;
			});
		}
		IEnumerable<CourseParam> source4 = Enumerable.Where(source3, func2);
		object obj2 = Enumerable.ToArray(source4);
		<CourseEventStraight>k__BackingField = (CourseParam[])obj2;
		IEnumerable<CourseParam> source5 = (IEnumerable<CourseParam>)<CourseEventList>k__BackingField;
		Func<, > func3 = <>c.static_20;
		if (func3 == null)
		{
			object CS$<>8__locals2 = <>c.<>9;
			func3 = (Func<, >)(object)(<>c.static_20 = (CourseParam e) =>
			{
				//IL_0020: Expected Obj, but got I4
				CourseParamType paramType = e._paramType;
				object obj4 = paramType - 11;
				return obj4 == null;
			});
		}
		IEnumerable<CourseParam> source6 = Enumerable.Where(source5, func3);
		object obj3 = Enumerable.ToArray(source6);
		<CourseEventSlope>k__BackingField = (CourseParam[])obj3;
	}

	private void _CacheFirstMoveLanePoint()
	{
		//IL_00b6: Invalid comparison between F4 and I4
		//IL_001a: Expected Obj, but got I
		//IL_002f: Expected Obj, but got I
		//IL_005f: Expected F4, but got I
		//IL_0079: Expected Obj, but got I
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		IEnumerable<CourseParam> source = (IEnumerable<CourseParam>)<CourseEventList>k__BackingField;
		Func<, > func = <>c.static_28;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_28 = (CourseParam e) =>
			{
				//IL_0020: Expected Obj, but got I4
				CourseParamType paramType = e._paramType;
				object obj6 = paramType - 7;
				return obj6 == null;
			});
		}
		object obj = Enumerable.FirstOrDefault(source, func);
		int num2;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ X0_v6 (System.Object)+20]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ X8_v10+18]");
			object obj3 = 0;
			if ((nint)obj3 == 1)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ X0_v6 (System.Object)+14]");
				float num = 0f;
				<FirstMoveLanePointDistance>k__BackingField = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ X8_v10+20]");
				object obj4 = 0;
				object obj5 = obj4 - 1;
				bool flag = obj5 == null;
				num2 = (flag ? 1 : 0);
				goto IL_016f;
			}
		}
		float num3 = CalcFirstCornerDistance();
		if (num3 > 0f)
		{
			<FirstMoveLanePointDistance>k__BackingField = num3;
			num2 = 1;
		}
		else
		{
			<FirstMoveLanePointDistance>k__BackingField = 0f;
			num2 = 0;
		}
		goto IL_016f;
		IL_016f:
		<IsEmptyInMove>k__BackingField = (byte)num2 != 0;
	}

	private void CacheIsExistLastStraightEvent()
	{
		//IL_005f: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_00a1: Expected Obj, but got I
		CourseParam[] array = <CourseEventStraight>k__BackingField;
		<IsExistLastStraightEvent>k__BackingField = false;
		int num = array.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			CourseParam courseParam = array[num2];
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ X11_v5 (CourseParam)+20]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ X11_v6+18]");
			object obj2 = 0;
			if ((nint)obj2 >= 3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ X11_v6+28]");
				object obj3 = 0;
				if ((nint)obj3 == 1)
				{
					break;
				}
			}
			num2++;
			if (num == num2)
			{
				return;
			}
		}
		<IsExistLastStraightEvent>k__BackingField = true;
	}

	private void _AddCourseEvent(CourseParam courseEvent)
	{
		<>c__DisplayClass35_0 CS$<>8__locals3 = new <>c__DisplayClass35_0();
		CS$<>8__locals3.courseEvent = courseEvent;
		List<CourseParam> list = <CourseEventList>k__BackingField;
		Predicate<CourseParam> match = (CourseParam item) =>
		{
			CourseParam courseEvent3 = CS$<>8__locals3.courseEvent;
			object obj = (object)item - (object)courseEvent3;
			return obj == null;
		};
		CourseParam courseParam = list.Find(match);
		if (courseParam == null)
		{
			List<CourseParam> list2 = <CourseEventList>k__BackingField;
			CourseParam courseEvent2 = CS$<>8__locals3.courseEvent;
			int version = list2._version;
			CourseParam[] items = list2._items;
			int version2 = version + 1;
			list2._version = version2;
			int size = list2._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				list2._size = size2;
				items[size] = courseEvent2;
			}
			else
			{
				list2.AddWithResize(courseEvent2);
			}
		}
	}

	public float CalcFirstCornerDistance()
	{
		//IL_0022: Expected F4, but got I4
		//IL_0052: Expected F4, but got I4
		//IL_008f: Expected F4, but got I4
		CourseParam[] array = <CourseEventCorner>k__BackingField;
		bool flag = array == null;
		float result = 0f;
		if (!flag)
		{
			int num = array.Length;
			bool flag2 = num == 0;
			result = 0f;
			if (!flag2)
			{
				CourseParam courseParam = array[0];
				bool flag3 = courseParam == null;
				result = 0f;
				if (!flag3)
				{
					result = courseParam._distance;
				}
			}
		}
		return result;
	}

	[SpecialName]
	public float get_FirstBgmStopDistance()
	{
		return <FirstBgmStopDistance>k__BackingField;
	}

	[SpecialName]
	private void set_FirstBgmStopDistance(float value)
	{
		<FirstBgmStopDistance>k__BackingField = value;
	}

	[SpecialName]
	public float get_SecondBgmPlayDistance()
	{
		return <SecondBgmPlayDistance>k__BackingField;
	}

	[SpecialName]
	private void set_SecondBgmPlayDistance(float value)
	{
		<SecondBgmPlayDistance>k__BackingField = value;
	}

	[SpecialName]
	public Dictionary<CrowdMode, float> get_RaceResidentCrowdDistanceDict()
	{
		return <RaceResidentCrowdDistanceDict>k__BackingField;
	}

	[SpecialName]
	private void set_RaceResidentCrowdDistanceDict(Dictionary<CrowdMode, float> value)
	{
		<RaceResidentCrowdDistanceDict>k__BackingField = value;
	}

	public void InitCourseEvent(CourseParamTable courseParamTable, Mode bootMode)
	{
		InitCourseEvent(courseParamTable);
		CacheFirstBgmControl(bootMode);
		CacheSecondBgmControl(bootMode);
		CacheEventCrowdModeControl();
	}

	private void CacheFirstBgmControl(Mode bootMode)
	{
		//IL_0010: Expected VT, but got I4
		//IL_0095: Expected F4, but got I
		<>c__DisplayClass51_0 CS$<>8__locals2 = new <>c__DisplayClass51_0();
		<FirstBgmStopDistance>k__BackingField = -1f;
		Mode? mode = (Mode)bootMode;
		CourseParamType targetparamType = ((!Gallop.RaceUtil.GetRaceLandScapeSettingData((Mode?)(object)0)) ? CourseParamType.FirstBgm : CourseParamType.FirstBgmLandscape);
		CS$<>8__locals2.targetparamType = targetparamType;
		List<CourseParam> source = <CourseEventList>k__BackingField;
		Func<CourseParam, bool> predicate = (CourseParam e) =>
		{
			//IL_0029: Expected Obj, but got I4
			CourseParamType paramType = e._paramType;
			CourseParamType targetparamType2 = CS$<>8__locals2.targetparamType;
			object obj2 = paramType - targetparamType2;
			return obj2 == null;
		};
		object obj = Enumerable.FirstOrDefault((IEnumerable<CourseParam>)source, (Func<, >)(object)predicate);
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ X0_v11 (System.Object)+14]");
			float num = 0f;
			<FirstBgmStopDistance>k__BackingField = num;
		}
	}

	private void CacheSecondBgmControl(Mode bootMode)
	{
		//IL_0010: Expected VT, but got I4
		//IL_0095: Expected F4, but got I
		<>c__DisplayClass52_0 CS$<>8__locals2 = new <>c__DisplayClass52_0();
		<SecondBgmPlayDistance>k__BackingField = -1f;
		Mode? mode = (Mode)bootMode;
		CourseParamType targetparamType = ((!Gallop.RaceUtil.GetRaceLandScapeSettingData((Mode?)(object)0)) ? CourseParamType.SecondBgm : CourseParamType.SecondBgmLandscape);
		CS$<>8__locals2.targetparamType = targetparamType;
		List<CourseParam> source = <CourseEventList>k__BackingField;
		Func<CourseParam, bool> predicate = (CourseParam e) =>
		{
			//IL_0029: Expected Obj, but got I4
			CourseParamType paramType = e._paramType;
			CourseParamType targetparamType2 = CS$<>8__locals2.targetparamType;
			object obj2 = paramType - targetparamType2;
			return obj2 == null;
		};
		object obj = Enumerable.FirstOrDefault((IEnumerable<CourseParam>)source, (Func<, >)(object)predicate);
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ X0_v11 (System.Object)+14]");
			float num = 0f;
			<SecondBgmPlayDistance>k__BackingField = num;
		}
	}

	private unsafe void CacheEventCrowdModeControl()
	{
		//IL_00f7: Expected VT, but got Obj
		<>c__DisplayClass53_0 CS$<>8__locals2 = new <>c__DisplayClass53_0();
		Dictionary<CrowdMode, float> dictionary = <RaceResidentCrowdDistanceDict>k__BackingField;
		dictionary.Clear();
		CS$<>8__locals2.targetparamType = CourseParamType.CrowdMode;
		List<CourseParam> source = <CourseEventList>k__BackingField;
		Func<CourseParam, bool> predicate = (CourseParam e) =>
		{
			//IL_0029: Expected Obj, but got I4
			CourseParamType paramType = e._paramType;
			CourseParamType targetparamType = CS$<>8__locals2.targetparamType;
			object obj = paramType - targetparamType;
			return obj == null;
		};
		IEnumerable<CourseParam> source2 = Enumerable.Where((IEnumerable<CourseParam>)source, (Func<, >)(object)predicate);
		List<CourseParam> list = Enumerable.ToList(source2);
		int size = list._size;
		if (size < 1)
		{
			return;
		}
		int num = default;
		num.m_value = num.m_value;
		int num2 = 0;
		int num3 = default;
		bool flag;
		do
		{
			CourseParam courseParam = list.get_Item(num2);
			int[] values = courseParam._values;
			num = values[0];
			Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(CrowdMode));
			CourseParam courseParam2 = ((List<CourseParam>)(object)typeof(int)).get_Item((int)(&num3));
			if (Enum.IsDefined(typeFromHandle, (object)courseParam2))
			{
				Dictionary<CrowdMode, float> dictionary2 = <RaceResidentCrowdDistanceDict>k__BackingField;
				float distance = courseParam._distance;
				dictionary2.Add((CrowdMode)num, distance);
				num2++;
				flag = size != num2;
				num.m_value = num;
				continue;
			}
			break;
		}
		while (flag);
	}
}

using System.Collections.Generic;

namespace StandaloneSimulator;

public interface IRaceCourseAttributeAccessor
{
	List<CourseStraight> GetStraightList();

	List<CourseStraight> GetStraightListByType(StraightFrontType type);

	List<CourseCorner> GetCornerList();

	List<CourseSlope> GetSlopeList();
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Gallop;

namespace StandaloneSimulator;

public class EventHandler<T>
{
	protected List<T> callbackList;

	protected RaceManager raceManager;

	[SpecialName]
	protected int get_HorseCount()
	{
		Gallop.RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		return raceInfo.<NumRaceHorses>k__BackingField;
	}

	public EventHandler(RaceManager raceManager)
	{
		List<T> list = new List<T>();
		callbackList = list;
		this.raceManager = raceManager;
	}

	public void Add(T callback)
	{
		List<T> list = callbackList;
		if (!list.Contains(callback))
		{
			List<T> list2 = callbackList;
			int version = list2._version;
			T[] items = list2._items;
			int version2 = version + 1;
			list2._version = version2;
			int size = list2._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				list2._size = size2;
				items[size] = callback;
			}
			else
			{
				list2.AddWithResize(callback);
			}
		}
	}

	public bool IsExist(T callback)
	{
		List<T> list = callbackList;
		return list.Contains(callback);
	}

	public void Remove(T callback)
	{
		List<T> list = callbackList;
		if (list.Contains(callback))
		{
			List<T> list2 = callbackList;
			bool flag = list2.Remove(callback);
		}
	}

	public IHorseRaceInfo GetHorse(int index)
	{
		RaceManager raceManager = this.raceManager;
		return raceManager.GetHorseInfo(index);
	}

	public virtual void CheckEvent()
	{
	}

	public virtual void InitialEvent()
	{
	}

	public void Release()
	{
		List<T> list = callbackList;
		if (list != null)
		{
			int size = list._size;
			int version = list._version;
			int version2 = version + 1;
			list._size = 0;
			list._version = version2;
			if (size >= 1)
			{
				Array items = list._items;
				Array.Clear(items, 0, size);
			}
		}
		raceManager = null;
	}
}

using System.Collections.Generic;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public class EventHandlerHorse1 : EventHandler<>
{
	public EventHandlerHorse1(RaceManager raceManager)
	{
		((EventHandler<RaceEventCallbackHorse1>)(object)this)..ctor(raceManager);
	}

	protected void CallbackExec(IHorseRaceInfo horse1, int param)
	{
		//IL_0070: Expected Obj, but got I
		//IL_004c: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1)+10]");
		List<RaceEventCallbackHorse1> list = (List<RaceEventCallbackHorse1>)0;
		int num = 0;
		while (true)
		{
			int size = list._size;
			if (num < size)
			{
				RaceEventCallbackHorse1 raceEventCallbackHorse = list.get_Item(num);
				raceEventCallbackHorse(horse1, param);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1)+10]");
				list = (List<RaceEventCallbackHorse1>)0;
				num++;
				continue;
			}
			break;
		}
	}
}

using System.Collections.Generic;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public class EventHandlerHorse1Values : EventHandler<>
{
	public EventHandlerHorse1Values(RaceManager raceManager)
	{
		((EventHandler<RaceEventCallbackHorse1Values>)(object)this)..ctor(raceManager);
	}

	protected void CallbackExec(IHorseRaceInfo horse1, int param, int[] values)
	{
		//IL_0074: Expected Obj, but got I
		//IL_0050: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1Values)+10]");
		List<RaceEventCallbackHorse1Values> list = (List<RaceEventCallbackHorse1Values>)0;
		int num = 0;
		while (true)
		{
			int size = list._size;
			if (num < size)
			{
				RaceEventCallbackHorse1Values raceEventCallbackHorse1Values = list.get_Item(num);
				raceEventCallbackHorse1Values(horse1, param, values);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1Values)+10]");
				list = (List<RaceEventCallbackHorse1Values>)0;
				num++;
				continue;
			}
			break;
		}
	}
}

namespace StandaloneSimulator;

public enum RaceEvent
{
	None,
	Distance,
	NOUSE,
	EventParam,
	Max
}

using Gallop;

namespace StandaloneSimulator;

public delegate void RaceEventCallbackHorse1(IHorseRaceInfo horse1, int param);

using Gallop;

namespace StandaloneSimulator;

public delegate void RaceEventCallbackHorse1Values(IHorseRaceInfo horse1, int param, int[] values);

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Gallop;
using UnityEngine;

namespace StandaloneSimulator;

public class RaceEventManager
{
	private bool <IsInitialEvent>k__BackingField;

	private Dictionary<RaceEvent, EventHandlerHorse1> _handleDictHorse1;

	private Dictionary<RaceEvent, EventHandlerHorse1Values> _handleDictHorse1Values;

	[SpecialName]
	public bool get_IsInitialEvent()
	{
		return <IsInitialEvent>k__BackingField;
	}

	[SpecialName]
	private void set_IsInitialEvent(bool value)
	{
		<IsInitialEvent>k__BackingField = value;
	}

	public unsafe void InitProcess()
	{
		//IL_0095: Expected Obj, but got I
		//IL_0051: Expected Obj, but got I
		//IL_0061: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_0125: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		int num = 0;
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		<IsInitialEvent>k__BackingField = true;
		nint num2 = 0;
		nint num3 = 0;
		nint num4 = 0;
		global::Enumerator<> enumerator = handleDictHorse.GetEnumerator();
		global::Enumerator<> enumerator2 = enumerator;
		object obj2 = default;
		while (((global::Enumerator<T>*)(&enumerator2))->MoveNext())
		{
			object obj = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ X8_v24+188]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ X8_v24+190]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v174 @ X9_v8 (should have been resolved before IL gen)");
		}
		((global::Enumerator<T>*)(&enumerator2))->Dispose();
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		object obj5 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AFE4");
		object obj8 = default;
		object obj10 = default;
		while (true)
		{
			object obj6 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB10F8");
			object obj7 = obj8 & 1;
			if (obj7 == null)
			{
				break;
			}
			object obj9 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ X8_v18+188]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ X8_v18+190]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v290 @ X9_v6 (should have been resolved before IL gen)");
		}
		object obj13 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB1210");
		<IsInitialEvent>k__BackingField = false;
	}

	private unsafe void _CheckUpdate()
	{
		//IL_0095: Expected Obj, but got I
		//IL_0051: Expected Obj, but got I
		//IL_0061: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_0125: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		int num = 0;
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		nint num2 = 0;
		nint num3 = 0;
		nint num4 = 0;
		global::Enumerator<> enumerator = handleDictHorse.GetEnumerator();
		global::Enumerator<> enumerator2 = enumerator;
		object obj2 = default;
		while (((global::Enumerator<T>*)(&enumerator2))->MoveNext())
		{
			object obj = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ X8_v22+178]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ X8_v22+180]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v176 @ X9_v8 (should have been resolved before IL gen)");
		}
		((global::Enumerator<T>*)(&enumerator2))->Dispose();
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		object obj5 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AFE4");
		object obj8 = default;
		object obj10 = default;
		while (true)
		{
			object obj6 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB10F8");
			object obj7 = obj8 & 1;
			if (obj7 == null)
			{
				break;
			}
			object obj9 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v293 @ X8_v16+178]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v293 @ X8_v16+180]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v287 @ X9_v6 (should have been resolved before IL gen)");
		}
		object obj13 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB1210");
	}

	public unsafe void Release()
	{
		//IL_0061: Expected Obj, but got I
		//IL_00f5: Expected Obj, but got I
		global::Enumerator<> enumerator = default;
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		if (handleDictHorse != null)
		{
			nint num = 0;
			global::Enumerator<> enumerator2 = handleDictHorse.GetEnumerator();
			global::Enumerator<> enumerator3 = enumerator2;
			EventHandler<RaceEventCallbackHorse1> eventHandler = default;
			while (((global::Enumerator<T>*)(&enumerator3))->MoveNext())
			{
				eventHandler.Release();
			}
			((global::Enumerator<T>*)(&enumerator3))->Dispose();
			Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse2 = _handleDictHorse1;
			object obj = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AD44");
			_handleDictHorse1 = null;
		}
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		if (handleDictHorse1Values != null)
		{
			nint num2 = 0;
			enumerator = handleDictHorse1Values.GetEnumerator();
			EventHandler<RaceEventCallbackHorse1Values> eventHandler2 = default;
			while (((global::Enumerator<T>*)(&enumerator))->MoveNext())
			{
				eventHandler2.Release();
			}
			((global::Enumerator<T>*)(&enumerator))->Dispose();
			Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values2 = _handleDictHorse1Values;
			object obj2 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AD44");
			_handleDictHorse1Values = null;
		}
	}

	public RaceEventManager(int runUpDistance)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = new Dictionary<RaceEvent, EventHandlerHorse1>();
		_handleDictHorse1 = handleDictHorse;
		Dictionary<RaceEvent, EventHandlerHorse1Values> dictionary = new Dictionary<RaceEvent, EventHandlerHorse1Values>();
		dictionary..ctor();
		_handleDictHorse1Values = dictionary;
		base..ctor();
		Dictionary<RaceEvent, EventHandlerHorse1> dictionary2 = (_handleDictHorse1 = new Dictionary<RaceEvent, EventHandlerHorse1>());
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		EventDistance value = new EventDistance(instance, runUpDistance);
		dictionary2.Add(RaceEvent.Distance, value);
		Dictionary<RaceEvent, EventHandlerHorse1Values> dictionary3 = (_handleDictHorse1Values = new Dictionary<RaceEvent, EventHandlerHorse1Values>());
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		EventCourseParam value2 = new EventCourseParam(instance2);
		dictionary3.Add(RaceEvent.EventParam, value2);
	}

	public bool IsExist(RaceEvent raceEvent, RaceEventCallbackHorse1 callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		int num;
		if (handleDictHorse.TryGetValue(raceEvent, out var value))
		{
			bool flag = ((EventHandler<RaceEventCallbackHorse1>)(object)value).IsExist(callback);
			num = (flag ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		return (byte)(num & 1) != 0;
	}

	public bool IsExist(RaceEvent raceEvent, RaceEventCallbackHorse1Values callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		int num;
		if (handleDictHorse1Values.TryGetValue(raceEvent, out var value))
		{
			bool flag = ((EventHandler<RaceEventCallbackHorse1Values>)(object)value).IsExist(callback);
			num = (flag ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		return (byte)(num & 1) != 0;
	}

	public void Add(RaceEvent raceEvent, RaceEventCallbackHorse1 callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		if (handleDictHorse.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1>)(object)value).Add(callback);
		}
	}

	public void Add(RaceEvent raceEvent, RaceEventCallbackHorse1Values callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		if (handleDictHorse1Values.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1Values>)(object)value).Add(callback);
		}
	}

	public void Remove(RaceEvent raceEvent, RaceEventCallbackHorse1 callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		if (handleDictHorse.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1>)(object)value).Remove(callback);
		}
	}

	public void Remove(RaceEvent raceEvent, RaceEventCallbackHorse1Values callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		if (handleDictHorse1Values.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1Values>)(object)value).Remove(callback);
		}
	}

	public void Update()
	{
		//IL_0046: Expected I, but got Obj
		//IL_0056: Expected Obj, but got I
		//IL_0066: Expected Obj, but got I
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		if (UnityEngine.Object.op_Implicit(instance))
		{
			RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
			nint num = (nint)instance2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ X8_v5 (Il2CppClass<Gallop.RaceManager>)+668]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ X8_v5 (Il2CppClass<Gallop.RaceManager>)+670]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v92 @ X9_v3 (should have been resolved before IL gen)");
			object obj3 = default;
			if ((nint)obj3 == 4)
			{
				_CheckUpdate();
			}
		}
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseCompeteBeforeSpurtCalculatorNull : IHorseConsumeStaminaCalculator
{
	private readonly float <AddSpeedValue>k__BackingField;

	[SpecialName]
	public float get_AddSpeedValue()
	{
		return <AddSpeedValue>k__BackingField;
	}

	public float GetAndResetConsumeStaminaValue()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void UpdateStates(float deltaTime)
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseSecureLeadCalculatorNull : IHorseConsumeStaminaCalculator
{
	private readonly float <AddSpeedValue>k__BackingField;

	[SpecialName]
	public float get_AddSpeedValue()
	{
		return <AddSpeedValue>k__BackingField;
	}

	public float GetAndResetConsumeStaminaValue()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void UpdateStates(float deltaTime)
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseStaminaKeepCalculatorNull : IHorseStaminaKeepCalculator
{
	[SpecialName]
	public bool get_IsStaminaKeepState()
	{
		return false;
	}

	public void UpdateStates(float deltaTime)
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseConsumeStaminaCalculator
{
	[SpecialName]
	float get_AddSpeedValue();

	float GetAndResetConsumeStaminaValue();

	void UpdateStates(float deltaTime);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseStaminaKeepCalculator
{
	[SpecialName]
	bool get_IsStaminaKeepState();

	void UpdateStates(float deltaTime);
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Gallop;

namespace StandaloneSimulator;

public interface IHorseRaceAI
{
	void Init(IHorseRaceInfo owner, IHorseRaceInfo[] horses, System.Action onTemptationStart, IHorsePaseMakerCalculator paseMakerCalculator);

	void Release();

	void Update(float elapsedTime);

	void UpdateAroundHorsesParam(float deltaTime);

	void UpdateAfterGoalTime(float deltaTime);

	void LotTemptation();

	[SpecialName]
	AroundHorse[] get_VisibleHorses();

	[SpecialName]
	int get_VisibleHorseCount();

	[SpecialName]
	AroundHorse[] get_NearHorses();

	[SpecialName]
	int get_NearHorseCount();

	[SpecialName]
	bool get_IsSurrounded();

	AroundHorse[] GetAroundHorses();

	[SpecialName]
	int get_CongestionCount();

	[SpecialName]
	bool get_IsCongestion();

	bool IsBlockFront();

	bool IsBlockSide();

	AroundHorse GetBlockHorse();

	AroundHorse GetBlockHorseIn();

	AroundHorse GetBlockHorseOut();

	[SpecialName]
	float get_InLaneSpace();

	[SpecialName]
	float get_OutLaneSpace();

	[SpecialName]
	bool get_IsEnableInMove();

	[SpecialName]
	bool get_IsEnableOutMove();

	float GetBaseTargetSpeed();

	float GetBaseTargetSpeedWithoutRandom(HorsePhase phase);

	void CalcBaseTargetSpeed();

	float GetTargetSpeed();

	float GetTargetLane();

	bool CheckLaneSpace(float laneGapRange);

	bool IsOverTake();

	bool IsOverTakeOrCoolDown();

	List<AroundHorse> GetOverTakeHorse();

	[SpecialName]
	bool get_IsTemptation();

	[SpecialName]
	TemptationMode get_TemptationMode();

	[SpecialName]
	int get_TemptationCount();

	[SpecialName]
	bool get_IsTemptationStartEnable();

	[SpecialName]
	bool get_IsDownSlopeAccelMode();

	[SpecialName]
	bool get_IsLastSpurt();

	[SpecialName]
	float get_LastSpurtStartDistance();

	[SpecialName]
	LastSpurtCalcResult get_LastSpurtCalcResult();

	[SpecialName]
	float get_FirstCalcLastSpurtTargetSpeed();

	[SpecialName]
	float get_LastSpurtTargetSpeed();

	[SpecialName]
	bool get_IsReqCalcLastSpurt();

	[SpecialName]
	void set_IsReqCalcLastSpurt(bool value);

	[SpecialName]
	bool get_IsCalcLastSpurt();

	[SpecialName]
	bool get_IsRunAtFullSpeed();

	[SpecialName]
	float get_ExtraTargetSpeed();

	[SpecialName]
	void set_ExtraTargetSpeed(float value);

	[SpecialName]
	float get_ExtraTotalSpeed();

	[SpecialName]
	void set_ExtraTotalSpeed(float value);

	[SpecialName]
	float get_SlopeUpSpeed();

	[SpecialName]
	void set_SlopeUpSpeed(float value);

	[SpecialName]
	PositionKeepMode get_PositionKeepMode();

	[SpecialName]
	bool get_IsPositionKeepSection();

	[SpecialName]
	bool get_IsPositionKeep();

	[SpecialName]
	float get_PositionKeepBaseTargetSpeedMultiply();

	[SpecialName]
	bool get_IsForceCheckNextLaneOneTime();

	[SpecialName]
	void set_IsForceCheckNextLaneOneTime(bool value);

	[SpecialName]
	bool get_IsOverRunSpeedDownMode();

	[SpecialName]
	bool get_IsForceInMoveEnable();

	void UpdateActivateStatusConservePower();

	void IncreaseConservePower(IncreaseConservePowerMode mode);

	void DecreaseConservePower(DecreaseConservePowerMode mode);

	void DecreaseConservePower(List<DecreaseConservePowerMode> modeList);

	[SpecialName]
	float get_ConservePowerAddAccel();

	void UpdateActivateStatusStaminaLimitBreakBuff();

	[SpecialName]
	float get_StaminaLimitBreakBuffAddTargetSpeed();

	void UpdateActivateStatusWizLimitBreakBuff();

	float GetWizLimitBreakBuffValue();

	[SpecialName]
	IHorseWizLimitBreakBuffCalculator get_WizLimitBreakBuffCalculator();

	void UpdateCompeteBeforeSpurtCalculator(float deltaTime);

	[SpecialName]
	float get_CompeteBeforeSpurtAddSpeed();

	float GetCompeteBeforeSpurtConsumeStamina();

	void UpdateSecureLeadCalculator(float deltaTime);

	[SpecialName]
	float get_SecureLeadAddSpeed();

	float GetSecureLeadConsumeStamina();
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseAccumulateConservePowerCalculatorNull : IHorseAccumulateConservePowerCalculator
{
	[SpecialName]
	public float get_ConservePower()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void UpdateConservePower(float deltaTime)
	{
	}

	public void IncreaseConservePower(IncreaseConservePowerMode mode)
	{
	}

	public void DecreaseConservePower(DecreaseConservePowerMode mode)
	{
	}

	public void DecreaseConservePower(List<DecreaseConservePowerMode> modeList)
	{
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseConservePowerCalculatorNull : IHorseConservePowerCalculator
{
	[SpecialName]
	public float get_AccelValue()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void UpdateConservePower(float deltaTime)
	{
	}

	public void IncreaseConservePower(IncreaseConservePowerMode mode)
	{
	}

	public void DecreaseConservePower(DecreaseConservePowerMode mode)
	{
	}

	public void DecreaseConservePower(List<DecreaseConservePowerMode> modeList)
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseRunAtFullSpeedCalculatorNull : IHorseRunAtFullSpeedCalculator
{
	public bool UpdateRunAtFullSpeed(float deltaTime)
	{
		return false;
	}

	[SpecialName]
	public bool get_IsRunAtFullSpeed()
	{
		return false;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseAccumulateConservePowerCalculator
{
	[SpecialName]
	float get_ConservePower();

	void UpdateConservePower(float deltaTime);

	void IncreaseConservePower(IncreaseConservePowerMode mode);

	void DecreaseConservePower(DecreaseConservePowerMode mode);

	void DecreaseConservePower(List<DecreaseConservePowerMode> modeList);
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseConservePowerCalculator
{
	[SpecialName]
	float get_AccelValue();

	void UpdateConservePower(float deltaTime);

	void IncreaseConservePower(IncreaseConservePowerMode mode);

	void DecreaseConservePower(DecreaseConservePowerMode mode);

	void DecreaseConservePower(List<DecreaseConservePowerMode> modeList);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseRunAtFullSpeedCalculator
{
	bool UpdateRunAtFullSpeed(float deltaTime);

	[SpecialName]
	bool get_IsRunAtFullSpeed();
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseStaminaLimitBreakBuffCalculatorNull : IHorseStaminaLimitBreakBuffCalculator
{
	[SpecialName]
	public float get_TargetSpeed()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void UpdateStaminaLimitBreakBuff(float deltaTime)
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseStaminaLimitBreakBuffCalculator
{
	[SpecialName]
	float get_TargetSpeed();

	void UpdateStaminaLimitBreakBuff(float deltaTime);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseWizLimitBreakBuffCalculatorNull : IHorseWizLimitBreakBuffCalculator
{
	private static HorseWizLimitBreakBuffCalculatorNull _instance;

	[SpecialName]
	public static HorseWizLimitBreakBuffCalculatorNull get_Instance()
	{
		HorseWizLimitBreakBuffCalculatorNull horseWizLimitBreakBuffCalculatorNull = _instance;
		if (horseWizLimitBreakBuffCalculatorNull == null)
		{
			horseWizLimitBreakBuffCalculatorNull = (_instance = new HorseWizLimitBreakBuffCalculatorNull());
		}
		return horseWizLimitBreakBuffCalculatorNull;
	}

	public float GetValue()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void Setup()
	{
	}
}

namespace StandaloneSimulator;

public interface IHorseWizLimitBreakBuffCalculator
{
	const float DISABLE_VALUE = default(float);

	float GetValue();

	void Setup();
}

namespace StandaloneSimulator;

public abstract class HorseDefeatCalculator
{
}

using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public abstract class HorseHpCalculator
{
	public static float CalcInitialHp(HpParam hpParam, int courseDistance, float stamina, RunningStyle runningStyle, RunningStyleEx runningStyleEx)
	{
		//IL_0073: Expected Obj, but got I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00d0: Expected Obj, but got I4
		//IL_00fd: Expected Obj, but got I
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected I4, but got Unknown
		Gallop.RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		if (raceInfo != null)
		{
			bool flag = raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff);
			int num = 0;
			UnlockFlag unlockFlag = UnlockFlag.StaminaLimitBreakBuff;
		}
		double num2;
		if (runningStyleEx == RunningStyleEx.Oonige)
		{
			num2 = hpParam.HpMaxCoefOoNige;
		}
		else
		{
			object obj = runningStyle & (RunningStyle)0xFF;
			object obj2 = obj - 1;
			bool flag2 = (nint)obj2 < 3;
			bool flag3 = !flag2;
			object obj3 = obj2 - 3;
			bool flag4 = obj3 == null;
			bool flag5 = !flag4;
			object obj4 = flag3 & flag5;
			if (obj4 == null)
			{
				int num3 = 37429248 + 2991;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ X9_v2 (System.Int32)+v69 @ X8_v10]");
				object obj5 = 0;
				object obj6 = obj5 << 2;
				int num4 = 122152752 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v102 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
			}
			num2 = 1.0;
		}
		float hpInitialVal = hpParam.HpInitialVal1;
		float num5 = hpInitialVal * stamina;
		double num6 = num2 * (double)num5;
		return (float)num6 + (float)courseDistance;
	}
}

using Cpp2ILInjected;

namespace StandaloneSimulator;

public abstract class HorseInitialLaneCalculator
{
	private const int LANE_EXTRA_SPACE_AFTER_8_INDEX = 7;

	public const float LANE_EXTRA_SPACE_AFTER_8 = 0.0333333f;

	private const int LANE_EXTRA_SPACE_AFTER_9_INDEX = 8;

	public const float LANE_EXTRA_SPACE_AFTER_9 = 0.0333333f;

	private const int LANE_EXTRA_SPACE_AFTER_14_INDEX = 13;

	public const float LANE_EXTRA_SPACE_AFTER_14 = 0.103333f;

	public static float CalcInitialLane(int horseIndex, InitialLaneType type, bool isHalfGate, float maxLaneDistance, int horseNum, bool isOuterPlaceRace)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		//IL_0081: Expected I4, but got F4
		//IL_0308: Expected Obj, but got I
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Expected I4, but got Unknown
		//IL_03e4: Expected Obj, but got I4
		//IL_020c: Expected Obj, but got I
		//IL_0290: Expected Obj, but got I
		//IL_0385: Expected F4, but got I4
		//IL_00ca: Expected F4, but got I4
		//IL_0378: Expected F4, but got I4
		//IL_00fa: Expected F4, but got I4
		//IL_0118: Expected Obj, but got I
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected I4, but got Unknown
		//IL_01ae: Expected Obj, but got I4
		//IL_01da: Expected F4, but got I4
		//IL_01cd: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3910]");
		object obj = 0;
		int num = horseNum - horseIndex;
		int num2 = horseIndex * obj;
		int num3 = num * obj;
		bool flag = !isOuterPlaceRace;
		float num4 = maxLaneDistance - (float)num3;
		int num5 = (flag ? num2 : ((int)num4));
		float result;
		object obj5;
		bool flag10;
		bool flag11;
		bool flag12;
		if (type != InitialLaneType.ExtraSpaceAfter9)
		{
			if (type != InitialLaneType.ExtraSpaceAfter14)
			{
				bool flag2 = type != InitialLaneType.ExtraSpaceAfter8;
				result = num5;
				if (!flag2)
				{
					bool flag3 = !isHalfGate;
					bool flag4 = !flag3;
					result = num5;
					if (!flag4)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3358]");
						object obj2 = 0;
						int num6 = horseIndex - 7;
						bool flag5 = num6 < 0;
						bool flag6 = num6 == 0;
						int num7 = horseIndex ^ 7;
						int num8 = horseIndex ^ num6;
						int num9 = num7 & num8;
						bool flag7 = num9 < 0;
						int num10 = num5 + obj2;
						bool flag8 = flag5 == flag7;
						bool flag9 = !flag6;
						object obj3 = flag8 & flag9;
						object obj4 = ~obj3;
						if (obj4 == null)
						{
							return num10;
						}
						return num5;
					}
				}
				goto IL_03a7;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D37A0]");
			obj5 = 0;
			int num11 = horseIndex - 13;
			flag10 = num11 < 0;
			flag11 = num11 == 0;
			int num12 = horseIndex ^ 0xD;
			int num13 = horseIndex ^ num11;
			int num14 = num12 & num13;
			flag12 = num14 < 0;
		}
		else if (isOuterPlaceRace)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3460]");
			obj5 = 0;
			int num15 = horseNum - 9;
			int num16 = num15 - horseIndex;
			flag10 = num16 < 0;
			flag11 = num16 == 0;
			int num17 = num15 ^ horseIndex;
			int num18 = num15 ^ num16;
			int num19 = num17 & num18;
			flag12 = num19 < 0;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3358]");
			obj5 = 0;
			int num20 = horseIndex - 8;
			flag10 = num20 < 0;
			flag11 = num20 == 0;
			int num21 = horseIndex ^ 8;
			int num22 = horseIndex ^ num20;
			int num23 = num21 & num22;
			flag12 = num23 < 0;
		}
		int num24 = num5 + obj5;
		bool flag13 = flag10 == flag12;
		bool flag14 = !flag11;
		object obj6 = flag13 & flag14;
		object obj7 = ~obj6;
		result = ((obj7 != null) ? ((float)num5) : ((float)num24));
		goto IL_03a7;
		IL_03a7:
		return result;
	}
}

namespace StandaloneSimulator;

public enum LastSpurtCalcResult
{
	TrueExceedNeedMaxHp = 1,
	True = 2,
	FalseBelowNeedMinHp = 4,
	False = 8,
	TrueFlags = 3,
	FalseFlags = 12
}

using System;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public class HorseOrderCalculator
{
	private CurOrderInfo[] _horseArrayByOrder;

	private IHorseRaceInfo[] _horseArrayByIndex;

	private unsafe static void SortCurOrder(CurOrderInfo[] pairArray)
	{
		Comparison<CurOrderInfo> comparison = <>c.static_8;
		if (comparison == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			comparison = (<>c.static_8 = (CurOrderInfo x, CurOrderInfo y) =>
			{
				//IL_0036: Expected Ref, but got F4
				//IL_006b: Expected Obj, but got VT
				//IL_0085: Expected Obj, but got VT
				object obj = default;
				float num = (float)(ref obj) + 8f;
				float value = default;
				int num2 = ((float*)num)->CompareTo(value);
				if (num2 == 0)
				{
					int horseIndex = ((IHorseRaceInfo)x).get_HorseIndex();
					int num3 = horseIndex;
					int horseIndex2 = ((IHorseRaceInfo)y).get_HorseIndex();
					num2 = num3.CompareTo(horseIndex2);
				}
				return num2;
			});
		}
		Array.Sort(pairArray, comparison);
	}

	public void Init(IHorseRaceInfo[] horseArray)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_009f: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		_horseArrayByIndex = horseArray;
		int num = horseArray.Length;
		CurOrderInfo[] array = (_horseArrayByOrder = new CurOrderInfo[num]);
		int num2 = array.Length;
		int num3 = num2 << 32;
		if (num3 >= 1)
		{
			object obj = array + 40;
			object obj2 = horseArray + 32;
			int num4 = 0;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ X13_v3+v86 @ X9_v5 (System.Int32)*8]");
				object obj3 = 0;
				num4++;
				obj = 0;
				obj += 16;
			}
			while (num4 < num2);
		}
	}

	public void UpdateHorseOrder()
	{
		//IL_0033: Expected Obj, but got VT
		//IL_0040: Expected I, but got Obj
		//IL_0050: Expected Obj, but got I
		//IL_0160: Expected Obj, but got VT
		//IL_007d: Expected Obj, but got I
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected I4, but got Unknown
		//IL_01b6: Expected Obj, but got I
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		CurOrderInfo[] horseArrayByOrder = _horseArrayByOrder;
		int num = 0;
		CurOrderInfo[] array = horseArrayByOrder;
		while (true)
		{
			int num2 = array.Length;
			if (num >= num2)
			{
				break;
			}
			IHorseRaceInfo horseRaceInfo = (IHorseRaceInfo)array[num];
			nint num3 = (nint)horseRaceInfo;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ X8_v31 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
			object obj = 0;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ X8_v31 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj2 = 0;
				object obj3 = obj2 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ X10_v34-8]");
					object obj4 = 0;
					if (obj4 != typeof(IHorseRaceInfo))
					{
						obj--;
						obj3 += 16;
						if ((nint)obj != 1)
						{
							continue;
						}
						goto IL_00cc;
					}
					break;
				}
				goto IL_01d8;
			}
			goto IL_00cc;
			IL_01d8:
			float distance = horseRaceInfo.GetDistance();
			int num4 = num << 4;
			int num5 = array + num4;
			array = _horseArrayByOrder;
			num++;
			continue;
			IL_00cc:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			goto IL_01d8;
		}
		SortCurOrder(array);
		CurOrderInfo[] horseArrayByOrder2 = _horseArrayByOrder;
		int num6 = 0;
		while (true)
		{
			int num7 = horseArrayByOrder2.Length;
			if (num6 < num7)
			{
				IHorseRaceInfo horseRaceInfo2 = (IHorseRaceInfo)horseArrayByOrder2[num6];
				IHorseRaceInfo[] horseArrayByIndex = _horseArrayByIndex;
				int horseIndex = horseRaceInfo2.get_HorseIndex();
				IHorseRaceInfo horseRaceInfo3 = horseArrayByIndex[horseIndex];
				int curOrder = horseRaceInfo3.get_CurOrder();
				horseRaceInfo3.set_PrevOrder(curOrder);
				horseRaceInfo3.set_CurOrder(num6);
				horseArrayByOrder2 = _horseArrayByOrder;
				num6++;
				continue;
			}
			break;
		}
	}

	private IHorseRaceInfo GetHorseByOrder(int order)
	{
		//IL_0012: Expected I4, but got I8
		//IL_008a: Expected Obj, but got VT
		if ((int)(order & 0x80000000L) == 0)
		{
			CurOrderInfo[] horseArrayByOrder = _horseArrayByOrder;
			int num = horseArrayByOrder.Length;
			if (num > order)
			{
				return (IHorseRaceInfo)horseArrayByOrder[order];
			}
		}
		return null;
	}

	public int GetHorseIndexByOrder(int order)
	{
		//IL_001d: Expected I4, but got Obj
		//IL_0043: Expected Obj, but got I4
		int num = (int)GetHorseByOrder(order);
		if (num == 0)
		{
			return num;
		}
		return ((IHorseRaceInfo)num).get_HorseIndex();
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseOrderChangeCounter
{
	[SpecialName]
	int get_ChangeCountPhaseStart();

	[SpecialName]
	int get_ChangeCountPhaseMiddle();

	[SpecialName]
	int get_ChangeCountPhaseEndAfter();

	[SpecialName]
	int get_ChangeCountCorner();

	[SpecialName]
	int get_ChangeCountCornerPhaseEndAfter();

	[SpecialName]
	int get_ChangeCountLastSpurt();

	[SpecialName]
	int get_ChangeCountDistance1();

	[SpecialName]
	int get_ChangeCountFinalCornerAfter();

	[SpecialName]
	int get_ChangeCountLaterHalf();

	[SpecialName]
	bool get_IsOrderChangePerFrame();

	void Update(float deltaTime);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseOrderChangeCounterNull : IHorseOrderChangeCounter
{
	[SpecialName]
	public int get_ChangeCountPhaseStart()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountPhaseMiddle()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountPhaseEndAfter()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountCorner()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountCornerPhaseEndAfter()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountLastSpurt()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountDistance1()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountFinalCornerAfter()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountLaterHalf()
	{
		return 0;
	}

	[SpecialName]
	public bool get_IsOrderChangePerFrame()
	{
		return false;
	}

	public void Update(float deltaTime)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public class HorseOvertakeTargetCalculator
{
	private List<AroundHorse> <OverTakeHorseList>k__BackingField;

	private readonly IHorseRaceInfo _ownerHorse;

	private readonly IHorseRaceAI _ownerAI;

	private readonly RaceParamDefine _paramDefine;

	[SpecialName]
	public List<AroundHorse> get_OverTakeHorseList()
	{
		return <OverTakeHorseList>k__BackingField;
	}

	[SpecialName]
	private void set_OverTakeHorseList(List<AroundHorse> value)
	{
		<OverTakeHorseList>k__BackingField = value;
	}

	public HorseOvertakeTargetCalculator(IHorseRaceInfo ownerHorse, IHorseRaceAI ownerAI, RaceParamDefine paramDefine)
	{
		List<AroundHorse> list = new List<AroundHorse>(20);
		<OverTakeHorseList>k__BackingField = list;
		_ownerHorse = ownerHorse;
		_ownerAI = ownerAI;
		_paramDefine = paramDefine;
	}

	public bool HasOverTakeTarget()
	{
		List<AroundHorse> list = <OverTakeHorseList>k__BackingField;
		int size = list._size;
		bool flag = size < 0;
		bool flag2 = size == 0;
		int num = size ^ size;
		int num2 = size & num;
		bool flag3 = num2 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	public void CollectOvertakeTarget()
	{
		//IL_0581: Expected I, but got Obj
		//IL_0591: Expected Obj, but got I
		//IL_0027: Expected Obj, but got I
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0230: Expected Obj, but got I
		//IL_0247: Expected Obj, but got I
		//IL_04e7: Expected Obj, but got I
		//IL_00a5: Expected I, but got Obj
		//IL_00b5: Expected Obj, but got I
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0284: Expected I, but got Obj
		//IL_028c: Expected Obj, but got I
		//IL_029c: Expected Obj, but got I
		//IL_00e2: Expected Obj, but got I
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_05f2: Expected Obj, but got I
		//IL_02c9: Expected Obj, but got I
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_0545: Expected Obj, but got I
		//IL_05be: Expected Obj, but got I
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected Obj, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected Obj, but got Unknown
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected Obj, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_038b: Expected Obj, but got I
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected Obj, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected Obj, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Expected Obj, but got Unknown
		//IL_03fc: Expected Obj, but got I
		//IL_049d: Expected Obj, but got I
		//IL_04ad: Expected Obj, but got I
		//IL_04bd: Expected Obj, but got I
		IHorseRaceAI ownerAI = _ownerAI;
		int num = 0;
		int num4 = default;
		while (true)
		{
			nint num2 = (nint)ownerAI;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ X8_v15 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj = 0;
			if (obj == null)
			{
				goto IL_0076;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ X8_v15 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj2 = 0;
			object obj3 = obj2 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ X10_v28-8]");
				object obj4 = 0;
				if (obj4 == typeof(IHorseRaceAI))
				{
					break;
				}
				obj--;
				obj3 += 16;
				if ((nint)obj != 1)
				{
					continue;
				}
				goto IL_0076;
			}
			goto IL_0509;
			IL_0567:
			IHorseRaceAI ownerAI2;
			AroundHorse[] visibleHorses = ownerAI2.get_VisibleHorses();
			AroundHorse aroundHorse = visibleHorses[num];
			bool flag = CheckOvertakeTarget(aroundHorse);
			bool flag2 = !flag;
			nint num3 = num4;
			if (!flag2)
			{
				List<AroundHorse> list = <OverTakeHorseList>k__BackingField;
				bool flag3 = list.Contains(aroundHorse);
				bool flag4 = !flag3;
				bool flag5 = !flag4;
				num3 = 0;
				if (!flag5)
				{
					List<AroundHorse> list2 = <OverTakeHorseList>k__BackingField;
					list2.Add(aroundHorse);
				}
			}
			ownerAI = _ownerAI;
			num++;
			num4 = (int)num3;
			continue;
			IL_0131:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			num4 = 6;
			goto IL_0567;
			IL_0076:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			num4 = 7;
			goto IL_0509;
			IL_0509:
			int visibleHorseCount = ownerAI.get_VisibleHorseCount();
			if (num >= visibleHorseCount)
			{
				break;
			}
			ownerAI2 = _ownerAI;
			nint num5 = (nint)ownerAI2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ X8_v18 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj5 = 0;
			if (obj5 == null)
			{
				goto IL_0131;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ X8_v18 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj6 = 0;
			object obj7 = obj6 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ X10_v23-8]");
				object obj8 = 0;
				if (obj8 == typeof(IHorseRaceAI))
				{
					break;
				}
				obj5--;
				obj7 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_0131;
			}
			goto IL_0567;
		}
		IntPtr intPtr = default;
		object obj9 = (nint)intPtr;
		List<AroundHorse> list3 = <OverTakeHorseList>k__BackingField;
		object obj10 = null;
		IntPtr intPtr2 = default;
		object obj11 = (nint)intPtr2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @5D0DB54");
		IntPtr intPtr3 = default;
		int num6 = (int)(nint)intPtr3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @5980440");
		IHorseRaceAI ownerAI3 = _ownerAI;
		nint num7 = (nint)ownerAI3;
		IntPtr intPtr4 = default;
		object obj12 = (nint)intPtr4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ X8_v4 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj13 = 0;
		if (obj13 == null)
		{
			goto IL_0318;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ X8_v4 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj14 = 0;
		object obj15 = obj14 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v456 @ X10_v10-8]");
			object obj16 = 0;
			if (obj16 == obj12)
			{
				break;
			}
			obj13--;
			obj15 += 16;
			if ((nint)obj13 != 1)
			{
				continue;
			}
			goto IL_0318;
		}
		object obj17 = obj15;
		object obj18 = obj17 + 16;
		object obj19 = obj18 << 4;
		object obj20 = num7 + obj19;
		object obj21 = obj20 + 312;
		goto IL_05da;
		IL_0318:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num6 = 16;
		goto IL_05da;
		IL_05da:
		object obj22 = obj21;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ X0_v7+8]");
		object obj23 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v235 @ X8_v6 (should have been resolved before IL gen)");
		object obj24 = default;
		if (obj24 == null)
		{
			return;
		}
		List<AroundHorse> list4 = <OverTakeHorseList>k__BackingField;
		IntPtr intPtr5 = default;
		object obj25 = (nint)intPtr5;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @597F07C");
		object obj27 = default;
		object obj26 = obj27 & 1;
		if (obj26 == null)
		{
			List<AroundHorse> list5 = <OverTakeHorseList>k__BackingField;
			int version = list5._version;
			AroundHorse[] items = list5._items;
			IntPtr intPtr6 = default;
			object obj28 = (nint)intPtr6;
			int version2 = version + 1;
			list5._version = version2;
			int size = list5._size;
			int num8 = items.Length;
			if (size < num8)
			{
				int size2 = size + 1;
				list5._size = size2;
				items[size] = (AroundHorse)obj24;
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ X9_v5+20]");
			object obj29 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ X8_v9+C0]");
			object obj30 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v573 @ X8_v10+70]");
			object obj31 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @597ECF4");
		}
	}

	private bool CheckOvertakeTarget(AroundHorse frontHorse)
	{
		//IL_00cd: Invalid comparison between F4 and I4
		float distanceGap = frontHorse.distanceGap;
		if ((double)distanceGap < -1.0)
		{
			goto IL_017b;
		}
		IHorseRaceInfo ownerHorse = _ownerHorse;
		float targetSpeedWithSkill = ownerHorse.GetTargetSpeedWithSkill();
		IHorseRaceInfo info = frontHorse.info;
		float targetSpeedWithSkill2 = info.GetTargetSpeedWithSkill();
		IHorseRaceInfo info2 = frontHorse.info;
		float lastSpeed = info2.GetLastSpeed();
		IHorseRaceInfo ownerHorse2 = _ownerHorse;
		IHorseRaceInfo blockHorseFront = ownerHorse2.GetBlockHorseFront();
		IHorseRaceInfo info3 = frontHorse.info;
		if (blockHorseFront == info3)
		{
			goto IL_0132;
		}
		float distanceGap2 = frontHorse.distanceGap;
		bool flag = (double)distanceGap2 < 1.0;
		bool result = false;
		if (!flag)
		{
			bool flag2 = (double)distanceGap2 > 20.0;
			result = false;
			if (!flag2)
			{
				float speedGap = frontHorse.speedGap;
				if (!(speedGap < 0f))
				{
					RaceParamDefine paramDefine = _paramDefine;
					float overTakeDistPerSpeed = paramDefine.overTakeDistPerSpeed;
					float num = distanceGap2 / speedGap;
					if (!(num > overTakeDistPerSpeed))
					{
						IHorseRaceInfo blockHorseFront2 = info3.GetBlockHorseFront();
						if (blockHorseFront2 != null)
						{
							goto IL_0132;
						}
						if (distanceGap < distanceGap)
						{
							goto IL_0151;
						}
					}
				}
				goto IL_017b;
			}
		}
		goto IL_021e;
		IL_017b:
		result = false;
		goto IL_021e;
		IL_0151:
		result = true;
		goto IL_021e;
		IL_021e:
		return result;
		IL_0132:
		if (distanceGap < distanceGap)
		{
			goto IL_0151;
		}
		goto IL_017b;
	}

	private bool <CollectOvertakeTarget>b__9_0(AroundHorse h)
	{
		bool flag = CheckOvertakeTarget(h);
		return !flag;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public abstract class HorseParameterOrderCalculator
{
	public static void CalcGutsOrder(IHorseRaceInfo[] allHorseArray)
	{
		Func<IHorseRaceInfo, float> func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (<>c.static_8 = (IHorseRaceInfo h) => h.get_Guts());
		}
		Action<IHorseRaceInfo, int> action = <>c.static_10;
		if (action == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			action = (<>c.static_10 = (IHorseRaceInfo h, int order) =>
			{
				//IL_000d: Expected I, but got Obj
				//IL_001d: Expected Obj, but got I
				//IL_013b: Expected Obj, but got I
				//IL_004a: Expected Obj, but got I
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Expected Obj, but got Unknown
				//IL_0101: Expected Obj, but got I
				//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00be: Expected Obj, but got Unknown
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d9: Expected Obj, but got Unknown
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Expected Obj, but got Unknown
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Expected Obj, but got Unknown
				//IL_0074: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Expected Obj, but got Unknown
				nint num = (nint)h;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ X8_v3 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj = 0;
				if (obj == null)
				{
					goto IL_0099;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ X8_v3 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj2 = 0;
				object obj3 = obj2 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ X10_v7-8]");
					object obj4 = 0;
					if (obj4 == typeof(IHorseRaceInfo))
					{
						break;
					}
					obj--;
					obj3 += 16;
					if ((nint)obj != 1)
					{
						continue;
					}
					goto IL_0099;
				}
				object obj5 = obj3;
				object obj6 = obj5 + 29;
				object obj7 = obj6 << 4;
				object obj8 = num + obj7;
				object obj9 = obj8 + 312;
				goto IL_0123;
				IL_0099:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_0123;
				IL_0123:
				object obj10 = obj9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ X0_v3+8]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X3_v1 (should have been resolved before IL gen)");
				/*Error: End of method reached without returning.*/;
			});
		}
		ApplyOrder(allHorseArray, func, action);
	}

	public static void CalcWizOrder(IHorseRaceInfo[] allHorseArray)
	{
		Func<IHorseRaceInfo, float> func = <>c.static_18;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (<>c.static_18 = (IHorseRaceInfo h) => h.get_Wiz());
		}
		Action<IHorseRaceInfo, int> action = <>c.static_20;
		if (action == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			action = (<>c.static_20 = (IHorseRaceInfo h, int order) =>
			{
				h.set_WizOrder(order);
			});
		}
		ApplyOrder(allHorseArray, func, action);
	}

	private static void ApplyOrder(IHorseRaceInfo[] allHorseArray, Func<IHorseRaceInfo, float> getter, Action<IHorseRaceInfo, int> orderSetter)
	{
		<>c__DisplayClass2_0 obj = new <>c__DisplayClass2_0();
		obj.getter = getter;
		List<IHorseRaceInfo> list = Enumerable.ToList(allHorseArray);
		Comparison<IHorseRaceInfo> comparison = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @68B577C");
		list.Sort(comparison);
		int size = list._size;
		if (size >= 1)
		{
			int num = 0;
			int size2;
			do
			{
				IHorseRaceInfo horseRaceInfo = list.get_Item(num);
				orderSetter(horseRaceInfo, num);
				size2 = list._size;
				num++;
			}
			while (num < size2);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public abstract class HorsePostNumberCalculator
{
	private const int POST_NUMBER_ERROR = 1;

	private static readonly int[][] POST_NUMBER_ASSIGN_TABLE;

	public static int GetPostNumber(int horseIndex, int horseNum)
	{
		//IL_0013: Expected I, but got Obj
		//IL_0051: Expected Obj, but got I
		//IL_009e: Expected I4, but got I8
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected I4, but got Unknown
		//IL_00f1: Expected Obj, but got I
		//IL_0106: Expected Obj, but got I
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected I4, but got Unknown
		int num = horseNum - 1;
		if (num >= 1)
		{
			nint num2 = (nint)typeof(HorsePostNumberCalculator);
			int[][] pOST_NUMBER_ASSIGN_TABLE = POST_NUMBER_ASSIGN_TABLE;
			int num3 = pOST_NUMBER_ASSIGN_TABLE.Length;
			if (num < num3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ X0_v6 (Il2CppClass<StandaloneSimulator.HorsePostNumberCalculator>)+E0]");
				object obj = 0;
				if (obj == null)
				{
					pOST_NUMBER_ASSIGN_TABLE = POST_NUMBER_ASSIGN_TABLE;
				}
				if ((int)(horseIndex & 0x80000000L) == 0)
				{
					int num4 = num << 3;
					int num5 = pOST_NUMBER_ASSIGN_TABLE + num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ X8_v11 (System.Int32)+20]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ X8_v12+18]");
					object obj3 = 0;
					if ((nint)obj3 > horseIndex)
					{
						int num6 = horseIndex << 2;
						int num7 = obj2 + num6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v130 @ X8_v13 (System.Int32)+20]");
						return 0;
					}
				}
			}
		}
		return 1;
	}

	public static int GetPostNumberMax(int horseNum)
	{
		//IL_0013: Expected I, but got Obj
		//IL_0051: Expected Obj, but got I
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected I4, but got Unknown
		//IL_00b7: Expected Obj, but got I
		int num = horseNum - 1;
		if (num >= 1)
		{
			nint num2 = (nint)typeof(HorsePostNumberCalculator);
			int[][] pOST_NUMBER_ASSIGN_TABLE = POST_NUMBER_ASSIGN_TABLE;
			int num3 = pOST_NUMBER_ASSIGN_TABLE.Length;
			if (num < num3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ X0_v5 (Il2CppClass<StandaloneSimulator.HorsePostNumberCalculator>)+E0]");
				object obj = 0;
				if (obj == null)
				{
					pOST_NUMBER_ASSIGN_TABLE = POST_NUMBER_ASSIGN_TABLE;
				}
				int num4 = num << 3;
				int num5 = pOST_NUMBER_ASSIGN_TABLE + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ X8_v10 (System.Int32)+20]");
				IEnumerable<> source = (IEnumerable<>)0;
				return Enumerable.Max(source);
			}
		}
		return 1;
	}

	public static TrackSuitColor GetPostNumberColor(int horseIndex, int horseNum)
	{
		//IL_0104: Expected I4, but got I8
		//IL_00bf: Expected Obj, but got I4
		int num = (int)(horseIndex & 0x80000000L);
		bool flag = num == 0;
		bool flag2 = !flag;
		TrackSuitColor result = default;
		if (!flag2)
		{
			bool flag3 = horseIndex >= horseNum;
			result = default;
			if (!flag3)
			{
				int postNumber = GetPostNumber(horseIndex, horseNum);
				int result2 = postNumber - 1;
				bool flag4 = postNumber < 0;
				bool flag5 = postNumber == 0;
				int num2 = postNumber ^ postNumber;
				int num3 = postNumber & num2;
				bool flag6 = num3 < 0;
				bool flag7 = flag4 == flag6;
				bool flag8 = !flag5;
				object obj = flag7 & flag8;
				object obj2 = ~obj;
				if (obj2 == null)
				{
					return (TrackSuitColor)result2;
				}
				result = default;
			}
		}
		return result;
	}

	public static TrackSuitColor GetPostNumberColor(int postNumber)
	{
		//IL_007b: Expected Obj, but got I4
		int result = postNumber - 1;
		bool flag = postNumber < 0;
		bool flag2 = postNumber == 0;
		int num = postNumber ^ postNumber;
		int num2 = postNumber & num;
		bool flag3 = num2 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		object obj = flag4 & flag5;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			return (TrackSuitColor)result;
		}
		return default;
	}

	static HorsePostNumberCalculator()
	{
		//IL_007f: Expected Obj, but got I
		//IL_0095: Expected VT, but got Obj
		//IL_00bc: Expected Obj, but got I
		//IL_00d2: Expected VT, but got Obj
		//IL_00f9: Expected Obj, but got I
		//IL_010f: Expected VT, but got Obj
		//IL_0136: Expected Obj, but got I
		//IL_014c: Expected VT, but got Obj
		//IL_0173: Expected Obj, but got I
		//IL_0189: Expected VT, but got Obj
		//IL_01b0: Expected Obj, but got I
		//IL_01c6: Expected VT, but got Obj
		//IL_01ed: Expected Obj, but got I
		//IL_0203: Expected VT, but got Obj
		//IL_022a: Expected Obj, but got I
		//IL_0240: Expected VT, but got Obj
		//IL_0267: Expected Obj, but got I
		//IL_027d: Expected VT, but got Obj
		//IL_02a4: Expected Obj, but got I
		//IL_02ba: Expected VT, but got Obj
		//IL_02e1: Expected Obj, but got I
		//IL_02f7: Expected VT, but got Obj
		//IL_031e: Expected Obj, but got I
		//IL_0334: Expected VT, but got Obj
		//IL_035b: Expected Obj, but got I
		//IL_0371: Expected VT, but got Obj
		//IL_0398: Expected Obj, but got I
		//IL_03ae: Expected VT, but got Obj
		//IL_03d5: Expected Obj, but got I
		//IL_03eb: Expected VT, but got Obj
		//IL_0412: Expected Obj, but got I
		//IL_0428: Expected VT, but got Obj
		//IL_044f: Expected Obj, but got I
		//IL_0465: Expected VT, but got Obj
		//IL_048c: Expected Obj, but got I
		//IL_04a2: Expected VT, but got Obj
		int[] array = new int[1] { 1 };
		int[] array2 = new int[2] { 1, 2 };
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287C0]");
		object obj = 0;
		int[] array3 = new int[3];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array3, fldHandle);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228828]");
		object obj2 = 0;
		int[] array4 = new int[4];
		RuntimeFieldHandle fldHandle2 = (RuntimeFieldHandle)obj2;
		RuntimeHelpers.InitializeArray(array4, fldHandle2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287D8]");
		object obj3 = 0;
		int[] array5 = new int[5];
		RuntimeFieldHandle fldHandle3 = (RuntimeFieldHandle)obj3;
		RuntimeHelpers.InitializeArray(array5, fldHandle3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287F8]");
		object obj4 = 0;
		int[] array6 = new int[6];
		RuntimeFieldHandle fldHandle4 = (RuntimeFieldHandle)obj4;
		RuntimeHelpers.InitializeArray(array6, fldHandle4);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287D0]");
		object obj5 = 0;
		int[] array7 = new int[7];
		RuntimeFieldHandle fldHandle5 = (RuntimeFieldHandle)obj5;
		RuntimeHelpers.InitializeArray(array7, fldHandle5);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287F0]");
		object obj6 = 0;
		int[] array8 = new int[8];
		RuntimeFieldHandle fldHandle6 = (RuntimeFieldHandle)obj6;
		RuntimeHelpers.InitializeArray(array8, fldHandle6);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228840]");
		object obj7 = 0;
		int[] array9 = new int[9];
		RuntimeFieldHandle fldHandle7 = (RuntimeFieldHandle)obj7;
		RuntimeHelpers.InitializeArray(array9, fldHandle7);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287C8]");
		object obj8 = 0;
		int[] array10 = new int[10];
		RuntimeFieldHandle fldHandle8 = (RuntimeFieldHandle)obj8;
		RuntimeHelpers.InitializeArray(array10, fldHandle8);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228818]");
		object obj9 = 0;
		int[] array11 = new int[11];
		RuntimeFieldHandle fldHandle9 = (RuntimeFieldHandle)obj9;
		RuntimeHelpers.InitializeArray(array11, fldHandle9);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228800]");
		object obj10 = 0;
		int[] array12 = new int[12];
		RuntimeFieldHandle fldHandle10 = (RuntimeFieldHandle)obj10;
		RuntimeHelpers.InitializeArray(array12, fldHandle10);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287E8]");
		object obj11 = 0;
		int[] array13 = new int[13];
		RuntimeFieldHandle fldHandle11 = (RuntimeFieldHandle)obj11;
		RuntimeHelpers.InitializeArray(array13, fldHandle11);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287B8]");
		object obj12 = 0;
		int[] array14 = new int[14];
		RuntimeFieldHandle fldHandle12 = (RuntimeFieldHandle)obj12;
		RuntimeHelpers.InitializeArray(array14, fldHandle12);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228838]");
		object obj13 = 0;
		int[] array15 = new int[15];
		RuntimeFieldHandle fldHandle13 = (RuntimeFieldHandle)obj13;
		RuntimeHelpers.InitializeArray(array15, fldHandle13);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228820]");
		object obj14 = 0;
		int[] array16 = new int[16];
		RuntimeFieldHandle fldHandle14 = (RuntimeFieldHandle)obj14;
		RuntimeHelpers.InitializeArray(array16, fldHandle14);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228810]");
		object obj15 = 0;
		int[] array17 = new int[17];
		RuntimeFieldHandle fldHandle15 = (RuntimeFieldHandle)obj15;
		RuntimeHelpers.InitializeArray(array17, fldHandle15);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228808]");
		object obj16 = 0;
		int[] array18 = new int[18];
		RuntimeFieldHandle fldHandle16 = (RuntimeFieldHandle)obj16;
		RuntimeHelpers.InitializeArray(array18, fldHandle16);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287E0]");
		object obj17 = 0;
		int[] array19 = new int[19];
		RuntimeFieldHandle fldHandle17 = (RuntimeFieldHandle)obj17;
		RuntimeHelpers.InitializeArray(array19, fldHandle17);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B228830]");
		object obj18 = 0;
		int[] array20 = new int[20];
		RuntimeFieldHandle fldHandle18 = (RuntimeFieldHandle)obj18;
		RuntimeHelpers.InitializeArray(array20, fldHandle18);
		POST_NUMBER_ASSIGN_TABLE = new int[20][]
		{
			array, array2, array3, array4, array5, array6, array7, array8, array9, array10,
			array11, array12, array13, array14, array15, array16, array17, array18, array19, array20
		};
	}
}

using Cpp2ILInjected;

namespace StandaloneSimulator;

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
		//IL_00a1: Invalid comparison between F4 and I4
		//IL_0093: Expected F4, but got I4
		//IL_0065: Invalid comparison between F4 and I4
		//IL_0085: Expected F4, but got I4
		float result;
		if (slopePer > 0f)
		{
			float upSlopeAddSpeedVal = paramDefine.UpSlopeAddSpeedVal1;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FABS not yet implemented.\"");
			float num = upSlopeAddSpeedVal / pow;
			float num2 = pow * num;
			float num3 = pow * num;
			result = 0f - num3;
			if (num2 < 0f)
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
		//IL_0077: Invalid comparison between F4 and I4
		//IL_0069: Expected F4, but got I4
		float result;
		if (slopePer < 0f)
		{
			float downSlopeAddSpeedVal = paramDefine.DownSlopeAddSpeedVal1;
			float downSlopeAddSpeedVal2 = paramDefine.DownSlopeAddSpeedVal2;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FABS not yet implemented.\"");
			object obj = default;
			float num = (float)obj / downSlopeAddSpeedVal2;
			result = downSlopeAddSpeedVal + num;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FMAX not yet implemented.\"");
		}
		else
		{
			result = 0f;
		}
		return result;
	}

	public static float CalcDownSlopeAccelStartPer(SlopeParam paramDefine, float wiz)
	{
		float downSlopeAddSpeedStartWizRate = paramDefine.DownSlopeAddSpeedStartWizRate;
		float result = downSlopeAddSpeedStartWizRate * wiz;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FMIN not yet implemented.\"");
		return result;
	}

	public static float CalcDownSlopeAccelEndPer(SlopeParam paramDefine)
	{
		return paramDefine.DownSlopeAddSpeedEndPer;
	}
}

using Cpp2ILInjected;

namespace StandaloneSimulator;

public abstract class HorseDelayCalculator
{
	private const float GOOD_START_DELAY_RATE = 0.2f;

	private const float BAD_START_DELAY_RATE = 0.8f;

	public static bool IsGoodStart(float delayTime, float delayTimeMax)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0037: Invalid comparison between F4 and I4
		//IL_0046: Invalid comparison between F4 and I4
		//IL_0059: Expected Obj, but got F4
		//IL_0066: Expected Obj, but got F4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3A7C]");
		object obj = 0;
		float num = delayTimeMax * (float)obj;
		float num2 = num - delayTime;
		bool flag = num2 < 0f;
		bool flag2 = num2 == 0f;
		object obj2 = num ^ delayTime;
		object obj3 = num ^ num2;
		object obj4 = obj2 & obj3;
		bool flag3 = (nint)obj4 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	public static bool IsBadStart(float delayTime, float delayTimeMax)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0037: Invalid comparison between F4 and I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3110]");
		object obj = 0;
		float num = delayTimeMax * (float)obj;
		float num2 = num - delayTime;
		return num2 < 0f;
	}

	private static float _GetGoodStartDelayTime(float startDelayMax)
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3A7C]");
		object obj = 0;
		return startDelayMax * (float)obj;
	}

	private static float _GetBadStartDelayTime(float startDelayMax)
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3110]");
		object obj = 0;
		return startDelayMax * (float)obj;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Gallop;

namespace StandaloneSimulator;

public sealed class HorseTeamInfo
{
	private int <TeamId>k__BackingField;

	private IHorseRaceInfo[] <TeamMemberArray>k__BackingField;

	private readonly TeamScoreCalculator _scoreCalc;

	private readonly int _selfEvaluate;

	private readonly int _opponentEvaluate;

	private readonly int _supportCardScoreBonus;

	[SpecialName]
	public int get_TeamId()
	{
		return <TeamId>k__BackingField;
	}

	[SpecialName]
	private void set_TeamId(int value)
	{
		<TeamId>k__BackingField = value;
	}

	[SpecialName]
	public IHorseRaceInfo[] get_TeamMemberArray()
	{
		return <TeamMemberArray>k__BackingField;
	}

	[SpecialName]
	private void set_TeamMemberArray(IHorseRaceInfo[] value)
	{
		<TeamMemberArray>k__BackingField = value;
	}

	[SpecialName]
	public List<ScoreData> get_ScoreList()
	{
		TeamScoreCalculator scoreCalc = _scoreCalc;
		return scoreCalc.<ScoreList>k__BackingField;
	}

	public HorseTeamInfo(int teamId, IHorseRaceInfo[] teamMemberArray)
	{
		<TeamId>k__BackingField = teamId;
		<TeamMemberArray>k__BackingField = teamMemberArray;
		TeamScoreCalculator scoreCalc = new TeamScoreCalculator(teamMemberArray);
		_scoreCalc = scoreCalc;
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IRaceParameter
{
	[SpecialName]
	int get_RawSpeed();

	[SpecialName]
	int get_RawStamina();

	[SpecialName]
	int get_RawPow();

	[SpecialName]
	int get_RawGuts();

	[SpecialName]
	int get_RawWiz();

	[SpecialName]
	float get_BaseSpeed();

	[SpecialName]
	float get_BaseStamina();

	[SpecialName]
	float get_BasePow();

	[SpecialName]
	float get_BaseGuts();

	[SpecialName]
	float get_BaseWiz();

	[SpecialName]
	Motivation get_Motivation();

	[SpecialName]
	float get_MotivationCoef();
}

namespace StandaloneSimulator;

public interface IHorsePaseMakerCalculator
{
	void Update();
}

namespace StandaloneSimulator;

public sealed class HorsePaseMakerCalculatorNull : IHorsePaseMakerCalculator
{
	public void Update()
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorsePositionKeepCalculatorNull : IHorsePositionKeepCalculator
{
	private readonly bool <IsPositionKeep>k__BackingField;

	private readonly bool <IsPositionKeepSection>k__BackingField;

	private readonly PositionKeepMode <PositionKeepMode>k__BackingField;

	private readonly float <BaseTargetSpeedMultiply>k__BackingField;

	[SpecialName]
	public bool get_IsPositionKeep()
	{
		return <IsPositionKeep>k__BackingField;
	}

	[SpecialName]
	public bool get_IsPositionKeepSection()
	{
		return <IsPositionKeepSection>k__BackingField;
	}

	[SpecialName]
	public PositionKeepMode get_PositionKeepMode()
	{
		return <PositionKeepMode>k__BackingField;
	}

	[SpecialName]
	public float get_BaseTargetSpeedMultiply()
	{
		return <BaseTargetSpeedMultiply>k__BackingField;
	}

	public void Update(float deltaTime)
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorsePositionKeepCalculator
{
	[SpecialName]
	bool get_IsPositionKeepSection();

	[SpecialName]
	bool get_IsPositionKeep();

	[SpecialName]
	PositionKeepMode get_PositionKeepMode();

	[SpecialName]
	float get_BaseTargetSpeedMultiply();

	void Update(float deltaTime);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IProperDistanceAccessor
{
	[SpecialName]
	ProperGrade get_ProperDistanceShort();

	[SpecialName]
	ProperGrade get_ProperDistanceMile();

	[SpecialName]
	ProperGrade get_ProperDistanceMiddle();

	[SpecialName]
	ProperGrade get_ProperDistanceLong();
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IProperGroundTypeAccessor
{
	[SpecialName]
	ProperGrade get_ProperGroundTurf();

	[SpecialName]
	ProperGrade get_ProperGroundDirt();
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IProperRunningStyleAccessor
{
	[SpecialName]
	ProperGrade get_ProperRunningStyleNige();

	[SpecialName]
	ProperGrade get_ProperRunningStyleSenko();

	[SpecialName]
	ProperGrade get_ProperRunningStyleSashi();

	[SpecialName]
	ProperGrade get_ProperRunningStyleOikomi();
}

using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public class RaceParameter : IRaceParameter
{
	public const int STATUS_THRESHOLD = 1200;

	private int <RawSpeed>k__BackingField;

	private int <RawStamina>k__BackingField;

	private int <RawPow>k__BackingField;

	private int <RawGuts>k__BackingField;

	private int <RawWiz>k__BackingField;

	private float <BaseSpeed>k__BackingField;

	private float <BaseStamina>k__BackingField;

	private float <BasePow>k__BackingField;

	private float <BaseGuts>k__BackingField;

	private float <BaseWiz>k__BackingField;

	private Motivation <Motivation>k__BackingField;

	private float <MotivationCoef>k__BackingField;

	[SpecialName]
	public int get_RawSpeed()
	{
		return <RawSpeed>k__BackingField;
	}

	[SpecialName]
	private void set_RawSpeed(int value)
	{
		<RawSpeed>k__BackingField = value;
	}

	[SpecialName]
	public int get_RawStamina()
	{
		return <RawStamina>k__BackingField;
	}

	[SpecialName]
	private void set_RawStamina(int value)
	{
		<RawStamina>k__BackingField = value;
	}

	[SpecialName]
	public int get_RawPow()
	{
		return <RawPow>k__BackingField;
	}

	[SpecialName]
	private void set_RawPow(int value)
	{
		<RawPow>k__BackingField = value;
	}

	[SpecialName]
	public int get_RawGuts()
	{
		return <RawGuts>k__BackingField;
	}

	[SpecialName]
	private void set_RawGuts(int value)
	{
		<RawGuts>k__BackingField = value;
	}

	[SpecialName]
	public int get_RawWiz()
	{
		return <RawWiz>k__BackingField;
	}

	[SpecialName]
	private void set_RawWiz(int value)
	{
		<RawWiz>k__BackingField = value;
	}

	[SpecialName]
	public float get_BaseSpeed()
	{
		return <BaseSpeed>k__BackingField;
	}

	[SpecialName]
	private void set_BaseSpeed(float value)
	{
		<BaseSpeed>k__BackingField = value;
	}

	[SpecialName]
	public float get_BaseStamina()
	{
		return <BaseStamina>k__BackingField;
	}

	[SpecialName]
	private void set_BaseStamina(float value)
	{
		<BaseStamina>k__BackingField = value;
	}

	[SpecialName]
	public float get_BasePow()
	{
		return <BasePow>k__BackingField;
	}

	[SpecialName]
	private void set_BasePow(float value)
	{
		<BasePow>k__BackingField = value;
	}

	[SpecialName]
	public float get_BaseGuts()
	{
		return <BaseGuts>k__BackingField;
	}

	[SpecialName]
	private void set_BaseGuts(float value)
	{
		<BaseGuts>k__BackingField = value;
	}

	[SpecialName]
	public float get_BaseWiz()
	{
		return <BaseWiz>k__BackingField;
	}

	[SpecialName]
	private void set_BaseWiz(float value)
	{
		<BaseWiz>k__BackingField = value;
	}

	[SpecialName]
	public Motivation get_Motivation()
	{
		return <Motivation>k__BackingField;
	}

	[SpecialName]
	private void set_Motivation(Motivation value)
	{
		<Motivation>k__BackingField = value;
	}

	[SpecialName]
	public float get_MotivationCoef()
	{
		return <MotivationCoef>k__BackingField;
	}

	[SpecialName]
	private void set_MotivationCoef(float value)
	{
		<MotivationCoef>k__BackingField = value;
	}

	public RaceParameter(int speed, int stamina, int pow, int guts, int wiz, Motivation motivation, int singleModeTeamRank)
	{
		//IL_004f: Expected I4, but got I8
		//IL_0061: Expected I4, but got I8
		//IL_0073: Expected I4, but got I8
		//IL_0085: Expected I4, but got I8
		//IL_0097: Expected I4, but got I8
		//IL_01a4: Expected Obj, but got I4
		//IL_0429: Expected Obj, but got I4
		//IL_01c3: Expected I4, but got F8
		//IL_04d9: Expected Obj, but got I4
		//IL_01dd: Expected I4, but got F8
		//IL_0589: Expected Obj, but got I4
		//IL_01f7: Expected I4, but got F8
		//IL_0629: Expected Obj, but got I4
		//IL_0211: Expected I4, but got F8
		//IL_022b: Expected I4, but got F8
		<RawSpeed>k__BackingField = speed;
		<RawStamina>k__BackingField = stamina;
		<RawPow>k__BackingField = pow;
		<RawGuts>k__BackingField = guts;
		<RawWiz>k__BackingField = wiz;
		Gallop.RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		bool flag = raceInfo == null;
		int num = wiz;
		int num2 = guts;
		int num3 = pow;
		int num4 = stamina;
		int num5 = speed;
		if (!flag)
		{
			int num6 = (int)(speed + 3298164736L);
			int num7 = (int)(stamina + 3298164736L);
			int num8 = (int)(pow + 3298164736L);
			int num9 = (int)(guts + 3298164736L);
			int num10 = (int)(wiz + 3298164736L);
			double num11 = (double)num6 * 0.5;
			double num12 = (double)num7 * 0.5;
			double num13 = (double)num8 * 0.5;
			double num14 = (double)num9 * 0.5;
			double num15 = (double)num10 * 0.5;
			double num16 = num11 + 1150681088.0;
			int num17 = speed - 1200;
			bool flag2 = num17 < 0;
			bool flag3 = num17 == 0;
			int num18 = speed ^ 0x4B0;
			int num19 = speed ^ num17;
			int num20 = num18 & num19;
			bool flag4 = num20 < 0;
			double num21 = num12 + 1150681088.0;
			bool flag5 = flag2 == flag4;
			bool flag6 = !flag3;
			object obj = flag5 & flag6;
			object obj2 = ~obj;
			num5 = ((obj2 != null) ? speed : ((int)num16));
			int num22 = stamina - 1200;
			bool flag7 = num22 < 0;
			bool flag8 = num22 == 0;
			int num23 = stamina ^ 0x4B0;
			int num24 = stamina ^ num22;
			int num25 = num23 & num24;
			bool flag9 = num25 < 0;
			double num26 = num13 + 1150681088.0;
			bool flag10 = flag7 == flag9;
			bool flag11 = !flag8;
			object obj3 = flag10 & flag11;
			object obj4 = ~obj3;
			num4 = ((obj4 != null) ? stamina : ((int)num21));
			int num27 = pow - 1200;
			bool flag12 = num27 < 0;
			bool flag13 = num27 == 0;
			int num28 = pow ^ 0x4B0;
			int num29 = pow ^ num27;
			int num30 = num28 & num29;
			bool flag14 = num30 < 0;
			double num31 = num14 + 1150681088.0;
			bool flag15 = flag12 == flag14;
			bool flag16 = !flag13;
			object obj5 = flag15 & flag16;
			object obj6 = ~obj5;
			num3 = ((obj6 != null) ? pow : ((int)num26));
			int num32 = guts - 1200;
			bool flag17 = num32 < 0;
			bool flag18 = num32 == 0;
			int num33 = guts ^ 0x4B0;
			int num34 = guts ^ num32;
			int num35 = num33 & num34;
			bool flag19 = num35 < 0;
			double num36 = num15 + 1150681088.0;
			bool flag20 = flag17 == flag19;
			bool flag21 = !flag18;
			object obj7 = flag20 & flag21;
			object obj8 = ~obj7;
			num2 = ((obj8 != null) ? guts : ((int)num31));
			int num37 = wiz - 1200;
			bool flag22 = num37 < 0;
			bool flag23 = num37 == 0;
			int num38 = wiz ^ 0x4B0;
			int num39 = wiz ^ num37;
			int num40 = num38 & num39;
			bool flag24 = num40 < 0;
			bool flag25 = flag22 == flag24;
			bool flag26 = !flag23;
			object obj9 = flag25 & flag26;
			object obj10 = ~obj9;
			num = ((obj10 != null) ? wiz : ((int)num36));
		}
		bool flag27 = singleModeTeamRank == 0;
		int num41 = 0;
		if (!flag27)
		{
			RaceSingleModeTeamStatus teamStatusBonus = Gallop.RaceUtil.GetTeamStatusBonus(singleModeTeamRank);
			bool flag28 = teamStatusBonus == null;
			num41 = 0;
			if (!flag28)
			{
				int addStatus = teamStatusBonus.AddStatus;
				num41 = addStatus;
			}
		}
		float motivationCoef = (<MotivationCoef>k__BackingField = GetMotivationCoef(motivation));
		float baseParam = (float)num5 + (float)num41;
		float num42 = AdjustByMotivation(baseParam, motivationCoef);
		float motivationCoef2 = <MotivationCoef>k__BackingField;
		<BaseSpeed>k__BackingField = num42;
		float baseParam2 = (float)num4 + (float)num41;
		float num43 = AdjustByMotivation(baseParam2, motivationCoef2);
		float motivationCoef3 = <MotivationCoef>k__BackingField;
		<BaseStamina>k__BackingField = num43;
		float baseParam3 = (float)num3 + (float)num41;
		float num44 = AdjustByMotivation(baseParam3, motivationCoef3);
		float motivationCoef4 = <MotivationCoef>k__BackingField;
		<BasePow>k__BackingField = num44;
		float baseParam4 = (float)num2 + (float)num41;
		float num45 = AdjustByMotivation(baseParam4, motivationCoef4);
		float motivationCoef5 = <MotivationCoef>k__BackingField;
		<BaseGuts>k__BackingField = num45;
		float baseParam5 = (float)num + (float)num41;
		float num46 = AdjustByMotivation(baseParam5, motivationCoef5);
		<BaseWiz>k__BackingField = num46;
		<Motivation>k__BackingField = motivation;
	}

	public static float AdjustRawStatus(float rawStatus)
	{
		//IL_0041: Invalid comparison between F4 and I4
		//IL_006b: Invalid comparison between F4 and I4
		//IL_0089: Expected Obj, but got I4
		float num2 = default;
		float num = num2 + 3.2981647E+09f;
		float num3 = num * 0.5f;
		float result = num3 + 1.1506811E+09f;
		bool flag = num2 < 1.1506811E+09f;
		bool flag2 = !flag;
		float num4 = num2 - 1.1506811E+09f;
		bool flag3 = num4 == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		object obj2 = ~obj;
		if (obj2 == null)
		{
		}
		return result;
	}

	private static int GetTeamRankStatusBonus(int singleModeTeamRank)
	{
		//IL_0041: Expected I4, but got Obj
		int num = default;
		if (num != 0)
		{
			RaceSingleModeTeamStatus teamStatusBonus = Gallop.RaceUtil.GetTeamStatusBonus(num);
			bool flag = teamStatusBonus == null;
			num = (int)teamStatusBonus;
			if (!flag)
			{
				num = teamStatusBonus.AddStatus;
			}
		}
		return num;
	}

	private static float AdjustByMotivation(float baseParam, float motivationCoef)
	{
		//IL_00eb: Expected F4, but got I
		//IL_0025: Expected I, but got Obj
		//IL_0035: Expected Obj, but got I
		//IL_00ae: Expected F4, but got I4
		//IL_00b7: Expected F4, but got I4
		//IL_00d2: Expected F4, but got I4
		//IL_00d2: Expected F4, but got I
		//IL_0083: Expected F4, but got I4
		//IL_008c: Expected F4, but got I4
		float result = baseParam * motivationCoef;
		Gallop.RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float max = default;
		float min = default;
		if (raceInfo != null)
		{
			bool flag = raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff);
			nint num = (nint)typeof(RaceUtilMath);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ X8_v14 (Il2CppClass<StandaloneSimulator.RaceUtilMath>)+E0]");
			object obj = 0;
			if (obj != null)
			{
				if (flag)
				{
					goto IL_00c5;
				}
				max = 0f;
				min = 8f;
			}
			else
			{
				bool flag2 = !flag;
				max = 0f;
				min = 8f;
				if (!flag2)
				{
					goto IL_00c5;
				}
			}
		}
		float num2 = RaceUtilMath.Clamp(0f, min, max);
		return result;
		IL_00c5:
		float num3 = RaceUtilMath.Max(0f, 8f);
		return result;
	}

	public static float GetMotivationCoef(Motivation motivation)
	{
		int value;
		if (Singleton<MasterDataManager>.HasInstance())
		{
			if (Singleton<MasterDataManager>.HasInstance())
			{
				MasterDataManager instance = Singleton<MasterDataManager>._instance;
				MasterRaceMotivationRate masterRaceMotivationRate = instance.<masterRaceMotivationRate>k__BackingField;
				RaceMotivationRate raceMotivationRate = masterRaceMotivationRate.Get((int)motivation);
				if (raceMotivationRate != null)
				{
					value = raceMotivationRate.MotivationRate;
					goto IL_00b0;
				}
			}
			value = 1;
			goto IL_00b0;
		}
		return 1f;
		IL_00b0:
		return RaceUtilMath.MasterInt2Float(value);
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public sealed class HorseTargetLaneCalculatorNull : IHorseTargetLaneCalculator
{
	private bool <IsForceCheckNextLaneOneTime>k__BackingField;

	private readonly bool <IsUseExtraMove>k__BackingField;

	private readonly float <ExtraMoveLane>k__BackingField;

	private readonly IHorseRaceAI _ownerAI;

	[SpecialName]
	public float get_TargetLane()
	{
		IHorseRaceAI ownerAI = _ownerAI;
		return ownerAI.GetTargetLane();
	}

	[SpecialName]
	public bool get_IsForceCheckNextLaneOneTime()
	{
		return <IsForceCheckNextLaneOneTime>k__BackingField;
	}

	[SpecialName]
	public void set_IsForceCheckNextLaneOneTime(bool value)
	{
		<IsForceCheckNextLaneOneTime>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsUseExtraMove()
	{
		return <IsUseExtraMove>k__BackingField;
	}

	[SpecialName]
	public float get_ExtraMoveLane()
	{
		return <ExtraMoveLane>k__BackingField;
	}

	public HorseTargetLaneCalculatorNull(IHorseRaceAI ownerAI)
	{
		_ownerAI = ownerAI;
	}

	public void Update(float deltaTime)
	{
	}

	public bool IsTargetLaneFixed()
	{
		return false;
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseTargetLaneCalculator
{
	[SpecialName]
	float get_TargetLane();

	[SpecialName]
	bool get_IsForceCheckNextLaneOneTime();

	[SpecialName]
	void set_IsForceCheckNextLaneOneTime(bool value);

	[SpecialName]
	bool get_IsUseExtraMove();

	[SpecialName]
	float get_ExtraMoveLane();

	void Update(float deltaTime);

	bool IsTargetLaneFixed();
}

namespace StandaloneSimulator;

public interface ITargetLaneStrategy
{
	float Search();
}

using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public abstract class TargetLaneStrategyBase : ITargetLaneStrategy
{
	protected const float MOVE_LANE_DIRECTION_DELTA = 0.05f;

	protected readonly IHorseRaceInfo _ownerHorse;

	protected readonly IHorseRaceAI _ownerAI;

	protected readonly IHorseTargetLaneCalculator _ownerLaneCalc;

	protected readonly RaceParamDefine _paramDefine;

	[SpecialName]
	protected float get_OwnerDistance()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.GetDistance();
	}

	[SpecialName]
	protected float get_OwnerLane()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.GetLaneDistance();
	}

	[SpecialName]
	protected HorsePhase get_OwnerPhase()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.GetPhase();
	}

	public TargetLaneStrategyBase(IHorseRaceInfo ownerHorse, IHorseRaceAI ownerAI, IHorseTargetLaneCalculator ownerLaneCalc, RaceParamDefine paramDefine)
	{
		_ownerHorse = ownerHorse;
		_ownerAI = ownerAI;
		_ownerLaneCalc = ownerLaneCalc;
		_paramDefine = paramDefine;
	}

	public abstract float Search();

	protected float AddLaneByDirection(bool isIn, float targetLane)
	{
		//IL_0087: Expected Obj, but got I
		//IL_00ae: Invalid comparison between F4 and I4
		//IL_00bd: Invalid comparison between F4 and I4
		//IL_00d0: Expected Obj, but got F4
		//IL_00dd: Expected Obj, but got F4
		//IL_011f: Expected Obj, but got I4
		//IL_0037: Expected Obj, but got I
		float ownerLane = get_OwnerLane();
		float num2 = default;
		if (isIn)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D335C]");
			object obj = 0;
			float num = ownerLane + (float)obj;
			if (!(num < num2))
			{
				return num;
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D35E4]");
			object obj2 = 0;
			float num3 = ownerLane + (float)obj2;
			float num4 = num3 - num2;
			bool flag = num4 < 0f;
			bool flag2 = num4 == 0f;
			object obj3 = num3 ^ num2;
			object obj4 = num3 ^ num4;
			object obj5 = obj3 & obj4;
			bool flag3 = (nint)obj5 < 0;
			bool flag4 = flag == flag3;
			bool flag5 = !flag2;
			object obj6 = flag4 & flag5;
			object obj7 = ~obj6;
			if (obj7 != null)
			{
				return num3;
			}
		}
		return num2;
	}
}

using Gallop;

namespace StandaloneSimulator;

public class TargetLaneStrategyNull : TargetLaneStrategyBase
{
	public TargetLaneStrategyNull(IHorseRaceInfo ownerHorse, IHorseRaceAI ownerAI, IHorseTargetLaneCalculator ownerLaneCalc, RaceParamDefine paramDefine)
	{
		_ownerHorse = ownerHorse;
		_ownerAI = ownerAI;
		_ownerLaneCalc = ownerLaneCalc;
		_paramDefine = paramDefine;
	}

	public override float Search()
	{
		return get_OwnerLane();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public sealed class TargetLaneStrategyOverTake : TargetLaneStrategyBase
{
	private readonly List<float> _overtakeLaneCandidate = new List<float>(8);

	private bool _isOuterPlaceRace;

	public TargetLaneStrategyOverTake(IHorseRaceInfo ownerHorse, IHorseRaceAI ownerAI, IHorseTargetLaneCalculator ownerLaneCalc, RaceParamDefine paramDefine, bool isOuterPlaceRace)
	{
		_ownerHorse = ownerHorse;
		_ownerAI = ownerAI;
		_ownerLaneCalc = ownerLaneCalc;
		_paramDefine = paramDefine;
		_isOuterPlaceRace = isOuterPlaceRace;
	}

	public override float Search()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_120b: Expected Obj, but got I
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_010e: Expected I, but got Obj
		//IL_011e: Expected Obj, but got I
		//IL_014b: Expected Obj, but got I
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_1268: Expected Obj, but got I
		//IL_01fc: Expected F4, but got I
		//IL_020c: Expected Obj, but got I
		//IL_021c: Expected Obj, but got I
		//IL_022d: Expected Obj, but got I
		//IL_023d: Expected Obj, but got I
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected Obj, but got Unknown
		//IL_0a0a: Expected I, but got Obj
		//IL_0a1a: Expected Obj, but got I
		//IL_0863: Expected I, but got Obj
		//IL_0873: Expected Obj, but got I
		//IL_0277: Expected I, but got Obj
		//IL_0287: Expected Obj, but got I
		//IL_0a47: Expected Obj, but got I
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Expected Obj, but got Unknown
		//IL_0abf: Expected Obj, but got I
		//IL_0acf: Expected Obj, but got I
		//IL_1891: Expected Obj, but got I
		//IL_08a0: Expected Obj, but got I
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Expected Obj, but got Unknown
		//IL_12e5: Invalid comparison between I4 and F4
		//IL_02b4: Expected Obj, but got I
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected Obj, but got Unknown
		//IL_17d1: Expected Obj, but got I
		//IL_12ad: Expected Obj, but got I
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Expected Obj, but got Unknown
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Expected Obj, but got Unknown
		//IL_0922: Expected Obj, but got I
		//IL_092a: Invalid comparison between F4 and Obj
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Expected Obj, but got Unknown
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Expected Obj, but got Unknown
		//IL_0336: Expected I, but got Obj
		//IL_0346: Expected Obj, but got I
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected Obj, but got Unknown
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected Obj, but got Unknown
		//IL_0ddb: Expected I, but got Obj
		//IL_0deb: Expected Obj, but got I
		//IL_0958: Expected I, but got Obj
		//IL_0968: Expected Obj, but got I
		//IL_03e8: Expected I, but got Obj
		//IL_03f8: Expected Obj, but got I
		//IL_1344: Expected I4, but got F4
		//IL_0373: Expected Obj, but got I
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_130c: Expected Obj, but got I
		//IL_0e18: Expected Obj, but got I
		//IL_0e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e26: Expected Obj, but got Unknown
		//IL_0d52: Invalid comparison between F4 and I4
		//IL_0995: Expected Obj, but got I
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Expected Obj, but got Unknown
		//IL_0425: Expected Obj, but got I
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Expected Obj, but got Unknown
		//IL_1935: Expected Obj, but got I
		//IL_0c17: Expected Obj, but got I
		//IL_0c27: Expected Obj, but got I
		//IL_0c37: Expected Obj, but got I
		//IL_182e: Expected Obj, but got I
		//IL_1392: Expected Obj, but got I
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Expected Obj, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected Obj, but got Unknown
		//IL_0f12: Expected I, but got Obj
		//IL_0f22: Expected Obj, but got I
		//IL_0ebb: Invalid comparison between F4 and I4
		//IL_0ed9: Expected Obj, but got I4
		//IL_0e34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Expected Obj, but got Unknown
		//IL_0e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e47: Expected Obj, but got Unknown
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Expected Obj, but got Unknown
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Expected Obj, but got Unknown
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Expected Obj, but got Unknown
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected Obj, but got Unknown
		//IL_0f4f: Expected Obj, but got I
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Expected Obj, but got Unknown
		//IL_0db2: Expected I4, but got F4
		//IL_19be: Expected Obj, but got I
		//IL_0ff2: Invalid comparison between F4 and I4
		//IL_1010: Expected Obj, but got I4
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f70: Expected Obj, but got Unknown
		//IL_0f79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Expected Obj, but got Unknown
		//IL_1049: Expected I, but got Obj
		//IL_1059: Expected Obj, but got I
		//IL_0608: Expected I, but got Obj
		//IL_0618: Expected Obj, but got I
		//IL_1a2b: Invalid comparison between F4 and I4
		//IL_04b3: Expected I, but got Obj
		//IL_04c3: Expected Obj, but got I
		//IL_1086: Expected Obj, but got I
		//IL_108f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1094: Expected Obj, but got Unknown
		//IL_1622: Invalid comparison between F4 and I4
		//IL_1640: Expected Obj, but got I4
		//IL_0645: Expected Obj, but got I
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected Obj, but got Unknown
		//IL_1a52: Expected Obj, but got I
		//IL_15b2: Expected Obj, but got I
		//IL_14b6: Expected I, but got Obj
		//IL_14c6: Expected Obj, but got I
		//IL_04f0: Expected Obj, but got I
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Expected Obj, but got Unknown
		//IL_1474: Expected Obj, but got I
		//IL_11af: Expected F4, but got I4
		//IL_10a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a7: Expected Obj, but got Unknown
		//IL_10b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Expected Obj, but got Unknown
		//IL_06c4: Expected I, but got Obj
		//IL_06d4: Expected Obj, but got I
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Expected Obj, but got Unknown
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Expected Obj, but got Unknown
		//IL_0568: Expected Obj, but got I
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Expected Obj, but got Unknown
		//IL_14f3: Expected Obj, but got I
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Expected Obj, but got Unknown
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Expected Obj, but got Unknown
		//IL_16a0: Expected I, but got Obj
		//IL_16b0: Expected Obj, but got I
		//IL_0701: Expected Obj, but got I
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Expected Obj, but got Unknown
		//IL_165e: Expected Obj, but got I
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Expected Obj, but got Unknown
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Expected Obj, but got Unknown
		//IL_0779: Expected Obj, but got I
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Expected Obj, but got Unknown
		//IL_16dd: Expected Obj, but got I
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Expected Obj, but got Unknown
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected Obj, but got Unknown
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Expected Obj, but got Unknown
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Expected Obj, but got Unknown
		IHorseRaceAI ownerAI = _ownerAI;
		nint num = (nint)ownerAI;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ X8_v4 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ X8_v4 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v775 @ X10_v151-8]");
			object obj4 = 0;
			if (obj4 != typeof(IHorseRaceAI))
			{
				obj--;
				obj3 += 16;
				if ((nint)obj != 1)
				{
					continue;
				}
				goto IL_0099;
			}
			break;
		}
		goto IL_122d;
		IL_08ef:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_17f3;
		IL_17f3:
		IHorseRaceAI ownerAI2;
		IHorseRaceAI ownerAI3;
		if (ownerAI2.get_IsEnableInMove())
		{
			float ownerLane = get_OwnerLane();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3910]");
			object obj5 = 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)ownerLane) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
			{
				ownerAI3 = _ownerAI;
				nint num2 = (nint)ownerAI3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1406 @ X8_v58 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
				object obj6 = 0;
				if (obj6 == null)
				{
					goto IL_09e4;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1406 @ X8_v58 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
				object obj7 = 0;
				object obj8 = obj7 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1533 @ X10_v66-8]");
					object obj9 = 0;
					if (obj9 != typeof(IHorseRaceAI))
					{
						obj6--;
						obj8 += 16;
						if ((nint)obj6 != 1)
						{
							continue;
						}
						goto IL_09e4;
					}
					break;
				}
				goto IL_1850;
			}
		}
		goto IL_09f3;
		IL_1850:
		AroundHorse[] visibleHorses = ownerAI3.get_VisibleHorses();
		float ownerDistance = get_OwnerDistance();
		float ownerLane2 = get_OwnerLane();
		float ownerLane3 = get_OwnerLane();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3A10]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D2DB8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3884]");
		object obj12 = 0;
		float num3 = ownerLane2 + (float)obj10;
		float num4 = ownerLane3 + (float)obj11;
		int num5;
		float distanceMax = (float)num5 + 3f;
		float laneDistanceMin = num3 + (float)obj12;
		float laneDistanceMax = num4 + (float)obj12;
		if (CheckHorseExist(visibleHorses, ownerDistance, distanceMax, laneDistanceMin, laneDistanceMax))
		{
			goto IL_0cc1;
		}
		List<float> overtakeLaneCandidate = _overtakeLaneCandidate;
		float ownerLane4 = get_OwnerLane();
		int version = overtakeLaneCandidate._version;
		float[] items = overtakeLaneCandidate._items;
		int version2 = version + 1;
		overtakeLaneCandidate._version = version2;
		int size = overtakeLaneCandidate._size;
		int num6 = items.Length;
		float num7 = ownerLane4 + (float)obj12;
		goto IL_1aad;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_122d;
		IL_122d:
		IHorseRaceAI ownerAI4;
		if (ownerAI.IsOverTakeOrCoolDown())
		{
			List<float> overtakeLaneCandidate2 = _overtakeLaneCandidate;
			int version3 = overtakeLaneCandidate2._version;
			int version4 = version3 + 1;
			overtakeLaneCandidate2._size = 0;
			overtakeLaneCandidate2._version = version4;
			ownerAI4 = _ownerAI;
			nint num8 = (nint)ownerAI4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v952 @ X8_v8 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj13 = 0;
			if (obj13 == null)
			{
				goto IL_019a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v952 @ X8_v8 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj14 = 0;
			object obj15 = obj14 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1000 @ X10_v146-8]");
				object obj16 = 0;
				if (obj16 != typeof(IHorseRaceAI))
				{
					obj13--;
					obj15 += 16;
					if ((nint)obj13 != 1)
					{
						continue;
					}
					goto IL_019a;
				}
				break;
			}
			goto IL_128a;
		}
		return get_OwnerLane();
		IL_0cc1:
		float ownerLane5 = get_OwnerLane();
		List<float> overtakeLaneCandidate3 = _overtakeLaneCandidate;
		int num9 = 2139095039;
		float num10 = ownerLane5;
		int num11 = 0;
		while (true)
		{
			int size2 = overtakeLaneCandidate3._size;
			if (num11 >= size2)
			{
				break;
			}
			float num12 = overtakeLaneCandidate3.get_Item(num11);
			float num13 = ownerLane5 - num12;
			float num14 = CalcLaneGapCoefByPhase(num13);
			float num15 = CalcLaneGapCoefBySkill(num13);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FABS not yet implemented.\"");
			if (num13 < (float)num9)
			{
				bool flag = CheckEnableMoveLane(num12);
				bool flag2 = !flag;
				if (!flag2)
				{
					num9 = (int)num13;
				}
				if (!flag2)
				{
					num10 = num12;
				}
			}
			overtakeLaneCandidate3 = _overtakeLaneCandidate;
			num11++;
		}
		IHorseTargetLaneCalculator ownerLaneCalc = _ownerLaneCalc;
		nint num16 = (nint)ownerLaneCalc;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1651 @ X8_v21 (Il2CppClass<StandaloneSimulator.IHorseTargetLaneCalculator>)+12E]");
		object obj17 = 0;
		if (obj17 == null)
		{
			goto IL_0e67;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1651 @ X8_v21 (Il2CppClass<StandaloneSimulator.IHorseTargetLaneCalculator>)+B0]");
		object obj18 = 0;
		object obj19 = obj18 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1705 @ X10_v45-8]");
			object obj20 = 0;
			if (obj20 != typeof(IHorseTargetLaneCalculator))
			{
				obj17--;
				obj19 += 16;
				if ((nint)obj17 != 1)
				{
					continue;
				}
				goto IL_0e67;
			}
			break;
		}
		goto IL_1957;
		IL_10d5:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_1a74;
		IL_1957:
		float ownerLane6;
		IHorseTargetLaneCalculator ownerLaneCalc3;
		if (ownerLaneCalc.get_IsUseExtraMove())
		{
			ownerLane6 = get_OwnerLane();
			bool flag3 = ownerLane6 < num10;
			bool flag4 = !flag3;
			float num17 = ownerLane6 - num10;
			bool flag5 = num17 == 0f;
			bool flag6 = !flag5;
			object obj21 = flag4 & flag6;
			if (obj21 == null)
			{
				IHorseTargetLaneCalculator ownerLaneCalc2 = _ownerLaneCalc;
				float extraMoveLane = ownerLaneCalc2.get_ExtraMoveLane();
				if (num10 < ownerLane6)
				{
					ownerLaneCalc3 = _ownerLaneCalc;
					nint num18 = (nint)ownerLaneCalc3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2183 @ X8_v37 (Il2CppClass<StandaloneSimulator.IHorseTargetLaneCalculator>)+12E]");
					object obj22 = 0;
					if (obj22 == null)
					{
						goto IL_10d5;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2183 @ X8_v37 (Il2CppClass<StandaloneSimulator.IHorseTargetLaneCalculator>)+B0]");
					object obj23 = 0;
					object obj24 = obj23 + 8;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2350 @ X10_v35-8]");
						object obj25 = 0;
						if (obj25 != typeof(IHorseTargetLaneCalculator))
						{
							obj22--;
							obj24 += 16;
							if ((nint)obj22 != 1)
							{
								continue;
							}
							goto IL_10d5;
						}
						break;
					}
					goto IL_1a74;
				}
			}
			goto IL_11df;
		}
		IHorseTargetLaneCalculator ownerLaneCalc4 = _ownerLaneCalc;
		nint num19 = (nint)ownerLaneCalc4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1819 @ X8_v26 (Il2CppClass<StandaloneSimulator.IHorseTargetLaneCalculator>)+12E]");
		object obj26 = 0;
		if (obj26 == null)
		{
			goto IL_0f9e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1819 @ X8_v26 (Il2CppClass<StandaloneSimulator.IHorseTargetLaneCalculator>)+B0]");
		object obj27 = 0;
		object obj28 = obj27 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1965 @ X10_v22-8]");
			object obj29 = 0;
			if (obj29 != typeof(IHorseTargetLaneCalculator))
			{
				obj26--;
				obj28 += 16;
				if ((nint)obj26 != 1)
				{
					continue;
				}
				goto IL_0f9e;
			}
			break;
		}
		goto IL_19e0;
		IL_0e67:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_1957;
		IL_1aad:
		if (size < num6)
		{
			int size3 = size + 1;
			overtakeLaneCandidate._size = size3;
			items[size] = num7;
		}
		else
		{
			overtakeLaneCandidate.AddWithResize(num7);
		}
		goto IL_0cc1;
		IL_019a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_128a;
		IL_128a:
		List<AroundHorse> overTakeHorse = ownerAI4.GetOverTakeHorse();
		int size4 = overTakeHorse._size;
		if (size4 >= 1)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3360]");
			float num20 = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D33D4]");
			object obj30 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3364]");
			object obj31 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3A10]");
			object obj32 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D2DB8]");
			object obj33 = 0;
			object obj34 = obj30;
			num5 = 2139095039;
			int num21 = 0;
			float num24 = default;
			int size5;
			do
			{
				AroundHorse aroundHorse = overTakeHorse.get_Item(num21);
				IHorseRaceInfo horseRaceInfo = aroundHorse.info;
				nint num22 = (nint)horseRaceInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1104 @ X8_v70 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj35 = 0;
				if (obj35 == null)
				{
					goto IL_0303;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1104 @ X8_v70 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj36 = 0;
				object obj37 = obj36 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1213 @ X10_v141-8]");
					object obj38 = 0;
					if (obj38 != typeof(IHorseRaceInfo))
					{
						obj35--;
						obj37 += 16;
						if ((nint)obj35 != 1)
						{
							continue;
						}
						goto IL_0303;
					}
					break;
				}
				goto IL_12cf;
				IL_0694:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_15d4;
				IL_15d4:
				float num23 = num20 + (float)obj31;
				IHorseRaceInfo ownerHorse;
				float laneDistanceMax2 = ownerHorse.get_LaneDistanceMax();
				bool flag7 = num23 < num24;
				bool flag8 = !flag7;
				float num25 = num23 - num24;
				bool flag9 = num25 == 0f;
				bool flag10 = !flag9;
				object obj39 = flag8 & flag10;
				if (obj39 != null)
				{
					goto IL_0802;
				}
				IHorseRaceAI ownerAI5 = _ownerAI;
				nint num26 = (nint)ownerAI5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2477 @ X8_v89 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
				object obj40 = 0;
				if (obj40 == null)
				{
					goto IL_0750;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2477 @ X8_v89 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
				object obj41 = 0;
				object obj42 = obj41 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2555 @ X10_v95-8]");
					object obj43 = 0;
					if (obj43 != typeof(IHorseRaceAI))
					{
						obj40--;
						obj42 += 16;
						if ((nint)obj40 != 1)
						{
							continue;
						}
						goto IL_0750;
					}
					break;
				}
				goto IL_1680;
				IL_0303:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_12cf;
				IL_12cf:
				float distance = horseRaceInfo.GetDistance();
				IHorseRaceInfo info;
				if ((float)num5 > num24)
				{
					info = aroundHorse.info;
					nint num27 = (nint)info;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1336 @ X8_v117 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
					object obj44 = 0;
					if (obj44 == null)
					{
						goto IL_03c2;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1336 @ X8_v117 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
					object obj45 = 0;
					object obj46 = obj45 + 8;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1395 @ X10_v136-8]");
						object obj47 = 0;
						if (obj47 != typeof(IHorseRaceInfo))
						{
							obj44--;
							obj46 += 16;
							if ((nint)obj44 != 1)
							{
								continue;
							}
							goto IL_03c2;
						}
						break;
					}
					goto IL_132e;
				}
				goto IL_1aeb;
				IL_053f:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_1496;
				IL_1496:
				IHorseRaceAI ownerAI6;
				AroundHorse[] visibleHorses2 = ownerAI6.get_VisibleHorses();
				num24 = get_OwnerDistance();
				IHorseRaceInfo horseRaceInfo2;
				nint num28 = (nint)horseRaceInfo2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2382 @ X8_v105 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj48 = 0;
				if (obj48 == null)
				{
					goto IL_05b7;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2382 @ X8_v105 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj49 = 0;
				object obj50 = obj49 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2493 @ X10_v110-8]");
					object obj51 = 0;
					if (obj51 != typeof(IHorseRaceInfo))
					{
						obj48--;
						obj50 += 16;
						if ((nint)obj48 != 1)
						{
							continue;
						}
						goto IL_05b7;
					}
					break;
				}
				goto IL_1515;
				IL_16ff:
				float distance2 = horseRaceInfo.GetDistance();
				float distanceMax2 = num24 + 0.5f;
				float laneDistanceMin2 = num23 + (float)obj32;
				float laneDistanceMax3 = num23 + (float)obj33;
				AroundHorse[] visibleHorses3;
				if (!CheckHorseExist(visibleHorses3, num24, distanceMax2, laneDistanceMin2, laneDistanceMax3))
				{
					List<float> overtakeLaneCandidate4 = _overtakeLaneCandidate;
					overtakeLaneCandidate4.Add(num23);
				}
				goto IL_0802;
				IL_03c2:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_132e;
				IL_132e:
				float distance3 = info.GetDistance();
				num5 = (int)num24;
				goto IL_1aeb;
				IL_1aeb:
				horseRaceInfo2 = horseRaceInfo;
				do
				{
					horseRaceInfo2 = CalcInHorse(horseRaceInfo2, num20);
				}
				while (horseRaceInfo2 != null);
				nint num29 = (nint)horseRaceInfo2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1422 @ X8_v74 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj52 = 0;
				if (obj52 == null)
				{
					goto IL_0474;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1422 @ X8_v74 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj53 = 0;
				object obj54 = obj53 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1554 @ X10_v130-8]");
					object obj55 = 0;
					if (obj55 != typeof(IHorseRaceInfo))
					{
						obj52--;
						obj54 += 16;
						if ((nint)obj52 != 1)
						{
							continue;
						}
						goto IL_0474;
					}
					break;
				}
				goto IL_13b4;
				IL_0802:
				size5 = overTakeHorse._size;
				num21++;
				continue;
				IL_05b7:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_1515;
				IL_1515:
				float distance4 = horseRaceInfo2.GetDistance();
				float distanceMax3 = num24 + 0.5f;
				float num30;
				float laneDistanceMin3 = num30 + (float)obj32;
				float laneDistanceMax4 = num30 + (float)obj33;
				bool flag11 = CheckHorseExist(visibleHorses2, num24, distanceMax3, laneDistanceMin3, laneDistanceMax4);
				bool flag12 = !flag11;
				bool flag13 = !flag12;
				obj34 = obj30;
				if (!flag13)
				{
					List<float> overtakeLaneCandidate5 = _overtakeLaneCandidate;
					overtakeLaneCandidate5.Add(num30);
				}
				goto IL_05f1;
				IL_07c8:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_16ff;
				IL_0474:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_13b4;
				IL_13b4:
				float laneDistance = horseRaceInfo2.GetLaneDistance();
				IHorseRaceInfo horseRaceInfo3;
				bool flag15;
				do
				{
					horseRaceInfo3 = CalcOutHorse(horseRaceInfo, num20);
					bool flag14 = horseRaceInfo3 == null;
					flag15 = !flag14;
					horseRaceInfo = horseRaceInfo3;
				}
				while (flag15);
				float laneDistance2 = horseRaceInfo3.GetLaneDistance();
				IHorseRaceInfo ownerHorse2 = _ownerHorse;
				num30 = num20 + (float)obj34;
				float laneDistanceMin4 = ownerHorse2.get_LaneDistanceMin();
				bool flag16 = num30 < num20;
				num24 = num20;
				if (flag16)
				{
					goto IL_05f1;
				}
				ownerAI6 = _ownerAI;
				nint num31 = (nint)ownerAI6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2117 @ X8_v102 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
				object obj56 = 0;
				if (obj56 == null)
				{
					goto IL_053f;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2117 @ X8_v102 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
				object obj57 = 0;
				object obj58 = obj57 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2202 @ X10_v115-8]");
					object obj59 = 0;
					if (obj59 != typeof(IHorseRaceAI))
					{
						obj56--;
						obj58 += 16;
						if ((nint)obj56 != 1)
						{
							continue;
						}
						goto IL_053f;
					}
					break;
				}
				goto IL_1496;
				IL_05f1:
				ownerHorse = _ownerHorse;
				nint num32 = (nint)ownerHorse;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2121 @ X8_v84 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj60 = 0;
				if (obj60 == null)
				{
					goto IL_0694;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2121 @ X8_v84 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj61 = 0;
				object obj62 = obj61 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2223 @ X10_v100-8]");
					object obj63 = 0;
					if (obj63 != typeof(IHorseRaceInfo))
					{
						obj60--;
						obj62 += 16;
						if ((nint)obj60 != 1)
						{
							continue;
						}
						goto IL_0694;
					}
					break;
				}
				goto IL_15d4;
				IL_0750:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_1680;
				IL_1680:
				visibleHorses3 = ownerAI5.get_VisibleHorses();
				num24 = get_OwnerDistance();
				nint num33 = (nint)horseRaceInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2630 @ X8_v92 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj64 = 0;
				if (obj64 == null)
				{
					goto IL_07c8;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2630 @ X8_v92 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj65 = 0;
				object obj66 = obj65 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2704 @ X10_v90-8]");
					object obj67 = 0;
					if (obj67 != typeof(IHorseRaceInfo))
					{
						obj64--;
						obj66 += 16;
						if ((nint)obj64 != 1)
						{
							continue;
						}
						goto IL_07c8;
					}
					break;
				}
				goto IL_16ff;
			}
			while (num21 < size5);
		}
		else
		{
			num5 = 2139095039;
		}
		HorsePhase ownerPhase = get_OwnerPhase();
		if (ownerPhase > HorsePhase.MiddleRun)
		{
			goto IL_09f3;
		}
		ownerAI2 = _ownerAI;
		nint num34 = (nint)ownerAI2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1108 @ X8_v54 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj68 = 0;
		if (obj68 == null)
		{
			goto IL_08ef;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1108 @ X8_v54 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj69 = 0;
		object obj70 = obj69 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1234 @ X10_v71-8]");
			object obj71 = 0;
			if (obj71 != typeof(IHorseRaceAI))
			{
				obj68--;
				obj70 += 16;
				if ((nint)obj68 != 1)
				{
					continue;
				}
				goto IL_08ef;
			}
			break;
		}
		goto IL_17f3;
		IL_11df:
		return num10;
		IL_18b3:
		IHorseRaceAI ownerAI7;
		AroundHorse[] visibleHorses4 = ownerAI7.get_VisibleHorses();
		float ownerDistance2 = get_OwnerDistance();
		float ownerLane7 = get_OwnerLane();
		float ownerLane8 = get_OwnerLane();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3A10]");
		object obj72 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D2DB8]");
		object obj73 = 0;
		float distanceMax4 = (float)num5 + 3f;
		float laneDistanceMin5 = ownerLane7 + (float)obj72;
		float laneDistanceMax5 = ownerLane8 + (float)obj73;
		if (CheckHorseExist(visibleHorses4, ownerDistance2, distanceMax4, laneDistanceMin5, laneDistanceMax5))
		{
			goto IL_0cc1;
		}
		overtakeLaneCandidate = _overtakeLaneCandidate;
		num7 = get_OwnerLane();
		int version5 = overtakeLaneCandidate._version;
		items = overtakeLaneCandidate._items;
		int version6 = version5 + 1;
		overtakeLaneCandidate._version = version6;
		size = overtakeLaneCandidate._size;
		num6 = items.Length;
		goto IL_1aad;
		IL_0a96:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_18b3;
		IL_09f3:
		ownerAI7 = _ownerAI;
		nint num35 = (nint)ownerAI7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1112 @ X8_v48 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj74 = 0;
		if (obj74 == null)
		{
			goto IL_0a96;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1112 @ X8_v48 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj75 = 0;
		object obj76 = obj75 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1255 @ X10_v55-8]");
			object obj77 = 0;
			if (obj77 != typeof(IHorseRaceAI))
			{
				obj74--;
				obj76 += 16;
				if ((nint)obj74 != 1)
				{
					continue;
				}
				goto IL_0a96;
			}
			break;
		}
		goto IL_18b3;
		IL_19e0:
		if (ownerLaneCalc4.IsTargetLaneFixed())
		{
			float ownerLane9 = get_OwnerLane();
			bool flag17 = ownerLane9 < num10;
			bool flag18 = !flag17;
			float num36 = ownerLane9 - num10;
			bool flag19 = num36 == 0f;
			bool flag20 = !flag19;
			object obj78 = flag18 & flag20;
			if (obj78 == null)
			{
				IHorseRaceInfo ownerHorse3 = _ownerHorse;
				float num37 = ownerHorse3.ApplyModifier(SkillModifierParam.TargetLane, 0f);
				if (num10 < 0f)
				{
					if (CheckEnableMoveLane(0f))
					{
						return 0f;
					}
					return num10;
				}
			}
		}
		goto IL_11df;
		IL_09e4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_1850;
		IL_0f9e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_19e0;
		IL_1a74:
		float extraMoveLane2 = ownerLaneCalc3.get_ExtraMoveLane();
		if (CheckEnableMoveLane(ownerLane6))
		{
			IHorseTargetLaneCalculator ownerLaneCalc5 = _ownerLaneCalc;
			return ownerLaneCalc5.get_ExtraMoveLane();
		}
		goto IL_11df;
	}

	private float CalcLaneGapCoefByPhase(float laneGap)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_00cd: Invalid comparison between F4 and I4
		//IL_00ed: Expected F4, but got I4
		//IL_009b: Invalid comparison between F4 and I4
		HorsePhase ownerPhase = get_OwnerPhase();
		object obj = ownerPhase + 1;
		if (obj != null && get_OwnerPhase() != HorsePhase.Start)
		{
			HorsePhase ownerPhase2 = get_OwnerPhase();
			if (ownerPhase2 >= HorsePhase.End)
			{
				RaceParamDefine paramDefine = _paramDefine;
				if (laneGap > 0f)
				{
					return paramDefine.overTakeOutLaneCoefEnd;
				}
				return paramDefine.overTakeInLaneCoefEnd;
			}
		}
		else if (laneGap > 0f)
		{
			return 1.1204035E+09f;
		}
		return 1f;
	}

	private float CalcLaneGapCoefBySkill(float laneGap)
	{
		//IL_0018: Invalid comparison between F4 and I4
		//IL_007e: Invalid comparison between F4 and I4
		//IL_003d: Expected Obj, but got I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_00a3: Expected Obj, but got I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		IHorseRaceInfo ownerHorse = _ownerHorse;
		bool flag = ownerHorse.ApplyModifier(SkillModifierParam.ForceOvertakeIn, value: false);
		IHorseRaceInfo ownerHorse2 = _ownerHorse;
		bool flag2 = ownerHorse2.ApplyModifier(SkillModifierParam.ForceOvertakeOut, value: false);
		float result;
		if (flag != flag2)
		{
			if (laneGap > 0f)
			{
				object obj = (flag ? 1 : 0) ^ 1;
				object obj2 = obj & 1;
				bool flag3 = obj2 == null;
				result = 1.5f;
				if (flag3)
				{
					goto IL_0155;
				}
			}
			if (laneGap < 0f)
			{
				object obj3 = (flag2 ? 1 : 0) ^ 1;
				object obj4 = obj3 & 1;
				bool flag4 = obj4 == null;
				result = 1.5f;
				if (flag4)
				{
					goto IL_0155;
				}
			}
		}
		result = 1f;
		goto IL_0155;
		IL_0155:
		return result;
	}

	private bool CheckEnableMoveLane(float lane)
	{
		//IL_001c: Expected I, but got Obj
		//IL_002c: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_04c9: Expected Obj, but got I
		//IL_00ec: Invalid comparison between F4 and I4
		//IL_01c7: Invalid comparison between F4 and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_011a: Expected I, but got Obj
		//IL_012a: Expected Obj, but got I
		//IL_01f5: Expected I, but got Obj
		//IL_0205: Expected Obj, but got I
		//IL_0157: Expected Obj, but got I
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_0232: Expected Obj, but got I
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected Obj, but got Unknown
		//IL_0525: Expected Obj, but got I
		//IL_0581: Expected Obj, but got I
		//IL_02b0: Expected I, but got Obj
		//IL_02c0: Expected Obj, but got I
		//IL_02dd: Expected I, but got Obj
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		//IL_0374: Expected I, but got Obj
		//IL_0384: Expected Obj, but got I
		//IL_03a1: Expected I, but got Obj
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		//IL_0651: Expected Obj, but got I
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Expected Obj, but got Unknown
		//IL_02fb: Expected Obj, but got I
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected Obj, but got Unknown
		//IL_03bf: Expected Obj, but got I
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected Obj, but got Unknown
		//IL_05dd: Expected Obj, but got I
		//IL_060f: Expected Obj, but got I
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Expected Obj, but got Unknown
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Expected Obj, but got Unknown
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Expected Obj, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected Obj, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected Obj, but got Unknown
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Expected Obj, but got Unknown
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Expected Obj, but got Unknown
		//IL_040e: Expected I, but got Obj
		//IL_0358: Expected I, but got Obj
		float laneDistanceMin = Gallop.RaceInfo.get_LaneDistanceMin();
		if (laneDistanceMin > lane)
		{
			goto IL_0486;
		}
		IHorseRaceInfo ownerHorse = _ownerHorse;
		nint num = (nint)ownerHorse;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ X8_v6 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_00a8;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ X8_v6 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ X10_v34-8]");
			object obj4 = 0;
			if (obj4 != typeof(IHorseRaceInfo))
			{
				obj--;
				obj3 += 16;
				if ((nint)obj != 1)
				{
					continue;
				}
				goto IL_00a8;
			}
			break;
		}
		goto IL_04eb;
		IL_0281:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num2 = 22;
		goto IL_05a3;
		IL_05a3:
		IHorseRaceAI ownerAI;
		object obj7;
		nint num5;
		nint num4;
		if (ownerAI.get_IsEnableOutMove())
		{
			IHorseRaceAI ownerAI2 = _ownerAI;
			nint num3 = (nint)ownerAI2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v18 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj5 = 0;
			bool flag = obj5 == null;
			num4 = (nint)typeof(IHorseRaceAI);
			if (flag)
			{
				goto IL_041c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v18 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj6 = 0;
			obj7 = obj6 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ X10_v9-8]");
				object obj8 = 0;
				bool flag2 = obj8 == typeof(IHorseRaceAI);
				num5 = num3;
				if (flag2)
				{
					break;
				}
				obj5--;
				obj7 += 16;
				bool flag3 = (nint)obj5 != 1;
				num4 = (nint)typeof(IHorseRaceAI);
				if (flag3)
				{
					continue;
				}
				goto IL_041c;
			}
			goto IL_0434;
		}
		goto IL_0486;
		IL_01a6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 21;
		goto IL_0547;
		IL_034a:
		num4 = (nint)typeof(IHorseRaceAI);
		goto IL_041c;
		IL_00a8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 131;
		goto IL_04eb;
		IL_04eb:
		float laneDistanceMax = ownerHorse.get_LaneDistanceMax();
		if (laneDistanceMin < lane)
		{
			goto IL_0486;
		}
		float ownerLane = get_OwnerLane();
		float num6 = lane - ownerLane;
		IHorseRaceAI ownerAI3;
		if (num6 < 0f)
		{
			ownerAI3 = _ownerAI;
			nint num7 = (nint)ownerAI3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ X8_v20 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj9 = 0;
			if (obj9 == null)
			{
				goto IL_01a6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ X8_v20 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj10 = 0;
			object obj11 = obj10 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X10_v29-8]");
				object obj12 = 0;
				if (obj12 == typeof(IHorseRaceAI))
				{
					break;
				}
				obj9--;
				obj11 += 16;
				if ((nint)obj9 != 1)
				{
					continue;
				}
				goto IL_01a6;
			}
			goto IL_0547;
		}
		if (!(num6 > 0f))
		{
			goto IL_0478;
		}
		ownerAI = _ownerAI;
		nint num8 = (nint)ownerAI;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ X8_v15 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj13 = 0;
		if (obj13 == null)
		{
			goto IL_0281;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ X8_v15 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj14 = 0;
		object obj15 = obj14 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v461 @ X10_v19-8]");
			object obj16 = 0;
			if (obj16 == typeof(IHorseRaceAI))
			{
				break;
			}
			obj13--;
			obj15 += 16;
			if ((nint)obj13 != 1)
			{
				continue;
			}
			goto IL_0281;
		}
		goto IL_05a3;
		IL_0434:
		object obj17 = obj7;
		object obj18 = obj17 + 28;
		object obj19 = obj18 << 4;
		object obj20 = num5 + obj19;
		object obj21 = obj20 + 312;
		goto IL_0639;
		IL_0478:
		return true;
		IL_0547:
		if (ownerAI3.get_IsEnableInMove())
		{
			IHorseRaceAI ownerAI2 = _ownerAI;
			num5 = (nint)ownerAI2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v602 @ X8_v12 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj22 = 0;
			bool flag4 = obj22 == null;
			num4 = (nint)typeof(IHorseRaceAI);
			if (flag4)
			{
				goto IL_041c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v602 @ X8_v12 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj23 = 0;
			obj7 = obj23 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ X10_v9-8]");
				object obj24 = 0;
				if (obj24 == typeof(IHorseRaceAI))
				{
					break;
				}
				obj22--;
				obj7 += 16;
				if ((nint)obj22 != 1)
				{
					continue;
				}
				goto IL_034a;
			}
			goto IL_0434;
		}
		goto IL_0486;
		IL_0639:
		object obj25 = obj21;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v610 @ X0_v12+8]");
		object obj26 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v162 @ X8_v10 (should have been resolved before IL gen)");
		object obj28 = default;
		object obj27 = obj28 & 1;
		if (obj27 != null)
		{
			goto IL_0478;
		}
		goto IL_0486;
		IL_041c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 28;
		goto IL_0639;
		IL_0486:
		return false;
	}

	private static bool CheckHorseExist(AroundHorse[] horses, float distanceMin, float distanceMax, float laneDistanceMin, float laneDistanceMax)
	{
		//IL_00f7: Expected Obj, but got I
		int num = horses.Length;
		bool flag = num < 0;
		bool flag2 = num == 0;
		int num2 = num ^ num;
		int num3 = num & num2;
		bool flag3 = num3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		bool flag6 = flag4 & flag5;
		bool flag7 = num < 1;
		bool result = flag6;
		if (!flag7)
		{
			int num4 = 0;
			bool flag8 = flag6;
			bool flag14;
			do
			{
				AroundHorse aroundHorse = horses[num4];
				if (aroundHorse != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ X8_v9 (Gallop.AroundHorse)+10]");
					IHorseRaceInfo horseRaceInfo = (IHorseRaceInfo)0;
					float distance = horseRaceInfo.GetDistance();
					float laneDistance = horseRaceInfo.GetLaneDistance();
					if (!(distanceMin > laneDistanceMax) && !(distanceMin < distanceMin) && !(distanceMin > distanceMax))
					{
						bool flag9 = !(distanceMin < laneDistanceMin);
						result = flag8;
						if (flag9)
						{
							break;
						}
					}
				}
				int num5 = horses.Length;
				num4++;
				int num6 = num4 - num5;
				bool flag10 = num6 < 0;
				int num7 = num4 ^ num5;
				int num8 = num4 ^ num6;
				int num9 = num7 & num8;
				bool flag11 = num9 < 0;
				bool flag12 = flag10 == flag11;
				bool flag13 = !flag12;
				flag14 = num4 < num5;
				result = flag13;
				flag8 = flag13;
			}
			while (flag14);
		}
		return result;
	}

	private static IHorseRaceInfo CalcInHorse(IHorseRaceInfo horse, float laneGap)
	{
		//IL_022c: Expected Obj, but got I4
		//IL_0078: Expected Obj, but got I
		//IL_00a2: Invalid comparison between Obj and F8
		//IL_00c6: Expected Obj, but got I
		//IL_00f6: Expected F4, but got I
		//IL_0125: Expected Obj, but got I
		//IL_013f: Expected Obj, but got I
		int num4;
		if (horse != null)
		{
			float laneDistance = horse.GetLaneDistance();
			AroundHorse[] aroundHorses = horse.GetAroundHorses();
			int num = aroundHorses.Length;
			if (num >= 1)
			{
				float num2 = laneGap;
				int num3 = 0;
				num4 = 0;
				int num6;
				do
				{
					AroundHorse aroundHorse = aroundHorses[num3];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+18]");
					object obj = 0;
					if ((nint)obj >= 0 && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)3.0))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+20]");
						object obj2 = 0;
						if ((nint)obj2 < 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+24]");
							float num5 = 0f;
							if (num5 < laneGap)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+10]");
								IHorseRaceInfo horseRaceInfo = (IHorseRaceInfo)0;
								float laneDistance2 = horseRaceInfo.GetLaneDistance();
								if (num2 > num5)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+10]");
									IHorseRaceInfo horseRaceInfo2 = (IHorseRaceInfo)0;
									float laneDistance3 = horseRaceInfo2.GetLaneDistance();
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+10]");
									num4 = 0;
									num2 = num5;
								}
							}
						}
					}
					num6 = aroundHorses.Length;
					num3++;
				}
				while (num3 < num6);
				goto IL_0227;
			}
		}
		num4 = 0;
		goto IL_0227;
		IL_0227:
		return (IHorseRaceInfo)num4;
	}

	private static IHorseRaceInfo CalcOutHorse(IHorseRaceInfo horse, float laneGap)
	{
		//IL_022c: Expected Obj, but got I4
		//IL_0078: Expected Obj, but got I
		//IL_00a2: Invalid comparison between Obj and F8
		//IL_00c6: Expected Obj, but got I
		//IL_00f6: Expected F4, but got I
		//IL_0125: Expected Obj, but got I
		//IL_013f: Expected Obj, but got I
		int num4;
		if (horse != null)
		{
			float laneDistance = horse.GetLaneDistance();
			AroundHorse[] aroundHorses = horse.GetAroundHorses();
			int num = aroundHorses.Length;
			if (num >= 1)
			{
				float num2 = laneGap;
				int num3 = 0;
				num4 = 0;
				int num6;
				do
				{
					AroundHorse aroundHorse = aroundHorses[num3];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+18]");
					object obj = 0;
					if ((nint)obj >= 0 && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)3.0))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+20]");
						object obj2 = 0;
						if ((nint)obj2 > 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+24]");
							float num5 = 0f;
							if (num5 < laneGap)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+10]");
								IHorseRaceInfo horseRaceInfo = (IHorseRaceInfo)0;
								float laneDistance2 = horseRaceInfo.GetLaneDistance();
								if (num2 < num5)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+10]");
									IHorseRaceInfo horseRaceInfo2 = (IHorseRaceInfo)0;
									float laneDistance3 = horseRaceInfo2.GetLaneDistance();
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ X24_v6 (Gallop.AroundHorse)+10]");
									num4 = 0;
									num2 = num5;
								}
							}
						}
					}
					num6 = aroundHorses.Length;
					num3++;
				}
				while (num3 < num6);
				goto IL_0227;
			}
		}
		num4 = 0;
		goto IL_0227;
		IL_0227:
		return (IHorseRaceInfo)num4;
	}

	private IHorseRaceInfo CalcInHorseRecursively(IHorseRaceInfo horse, float laneGap)
	{
		IHorseRaceInfo horseRaceInfo = horse;
		do
		{
			horseRaceInfo = CalcInHorse(horseRaceInfo, laneGap);
		}
		while (horseRaceInfo != null);
		return horseRaceInfo;
	}

	private IHorseRaceInfo CalcOutHorseRecursively(IHorseRaceInfo horse, float laneGap)
	{
		IHorseRaceInfo horseRaceInfo = horse;
		do
		{
			horseRaceInfo = CalcOutHorse(horseRaceInfo, laneGap);
		}
		while (horseRaceInfo != null);
		return horseRaceInfo;
	}
}

namespace StandaloneSimulator;

public class HorseBaseTargetSpeedCalculatorNull : IHorseBaseTargetSpeedCalculator
{
	public float GetBaseTargetSpeed(float distance)
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public float GetBaseTargetSpeedWithoutRandom(HorsePhase phase)
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public sealed class HorseTargetSpeedCalculatorNull : IHorseTargetSpeedCalculator
{
	[SpecialName]
	public float get_BaseTargetSpeed()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	[SpecialName]
	public float get_TargetSpeed()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void Update(float deltaTime)
	{
	}
}

namespace StandaloneSimulator;

public interface IHorseBaseTargetSpeedCalculator
{
	float GetBaseTargetSpeed(float distance);

	float GetBaseTargetSpeedWithoutRandom(HorsePhase phase);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseTargetSpeedCalculator
{
	[SpecialName]
	float get_BaseTargetSpeed();

	[SpecialName]
	float get_TargetSpeed();

	void Update(float deltaTime);
}

namespace StandaloneSimulator;

public enum TemptationMode
{
	Null,
	PositionSashi,
	PositionSenko,
	PositionNige,
	Boost
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public sealed class HorseTemptationCalculatorNull : IHorseTemptationCalculator
{
	public void LotTemptationStartEnable()
	{
	}

	[SpecialName]
	public TemptationMode get_Mode()
	{
		return TemptationMode.Null;
	}

	[SpecialName]
	public bool get_IsTemptation()
	{
		return false;
	}

	[SpecialName]
	public int get_TemptationCount()
	{
		return 0;
	}

	[SpecialName]
	public bool get_IsTemptationStartEnable()
	{
		return false;
	}

	public void Update(float deltaTime)
	{
	}

	public void SetForceEndTimeBySkill(float time)
	{
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IHorseTemptationCalculator
{
	void LotTemptationStartEnable();

	[SpecialName]
	bool get_IsTemptation();

	[SpecialName]
	TemptationMode get_Mode();

	[SpecialName]
	int get_TemptationCount();

	[SpecialName]
	bool get_IsTemptationStartEnable();

	void Update(float deltaTime);

	void SetForceEndTimeBySkill(float time);
}

using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public sealed class HorseVisibleCalculator : IHorseVisibleCalculator
{
	public const float VISIBLE_LANEDISTANCE_MIN = 0.111111f;

	public const float VISIBLE_LANEDISTANCE_MAX = 0.75f;

	private AroundHorse[] <VisibleHorses>k__BackingField;

	private int <VisibleHorseCount>k__BackingField;

	[SpecialName]
	public AroundHorse[] get_VisibleHorses()
	{
		return <VisibleHorses>k__BackingField;
	}

	[SpecialName]
	private void set_VisibleHorses(AroundHorse[] value)
	{
		<VisibleHorses>k__BackingField = value;
	}

	[SpecialName]
	public int get_VisibleHorseCount()
	{
		return <VisibleHorseCount>k__BackingField;
	}

	[SpecialName]
	private void set_VisibleHorseCount(int value)
	{
		<VisibleHorseCount>k__BackingField = value;
	}

	public HorseVisibleCalculator(int horseNum)
	{
		AroundHorse[] array = new AroundHorse[horseNum];
		<VisibleHorses>k__BackingField = array;
		<VisibleHorseCount>k__BackingField = 0;
	}

	public void CheckVisible(float visibleDistanceMax, AroundHorse horse)
	{
		//IL_006d: Expected I, but got Obj
		//IL_007d: Expected Obj, but got I
		if (!IsVisible(visibleDistanceMax, horse))
		{
			return;
		}
		AroundHorse[] array = <VisibleHorses>k__BackingField;
		int num = <VisibleHorseCount>k__BackingField;
		if (horse != null)
		{
			nint num2 = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ X8_v9 (Il2CppClass<Gallop.AroundHorse[]>)+40]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
			object obj2 = default;
			if (obj2 == null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5CA8");
				throw new OutOfMemoryException();
			}
		}
		array[num] = horse;
		int num3 = <VisibleHorseCount>k__BackingField;
		int num4 = num3 + 1;
		<VisibleHorseCount>k__BackingField = num4;
	}

	public void Clear()
	{
		Array array = <VisibleHorses>k__BackingField;
		<VisibleHorseCount>k__BackingField = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ X0_v1 (System.Array)+18]");
		int length = 0;
		Array.Clear(array, 0, length);
	}

	private bool IsVisible(float visibleDistanceMax, AroundHorse horse)
	{
		//IL_0040: Invalid comparison between F4 and I4
		//IL_0069: Invalid comparison between F4 and I4
		//IL_0096: Expected Obj, but got I
		//IL_00a6: Expected Obj, but got I
		//IL_010c: Invalid comparison between F4 and I4
		//IL_011b: Invalid comparison between F4 and I4
		//IL_012e: Expected Obj, but got F4
		//IL_013b: Expected Obj, but got F4
		float distanceGap = horse.distanceGap;
		bool flag = distanceGap > visibleDistanceMax;
		bool result = false;
		if (!flag)
		{
			bool flag2 = !(visibleDistanceMax > 0f);
			result = false;
			if (!flag2)
			{
				bool flag3 = distanceGap < 0f;
				result = false;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3368]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3360]");
					object obj2 = 0;
					float num = distanceGap / visibleDistanceMax;
					float laneGapAbs = horse.laneGapAbs;
					float num2 = num * (float)obj;
					float num3 = num2 + (float)obj2;
					float num4 = num3 * 0.5f;
					float num5 = laneGapAbs - num4;
					bool flag4 = num5 < 0f;
					bool flag5 = num5 == 0f;
					object obj3 = laneGapAbs ^ num4;
					object obj4 = laneGapAbs ^ num5;
					object obj5 = obj3 & obj4;
					bool flag6 = (nint)obj5 < 0;
					bool flag7 = flag4 == flag6;
					bool flag8 = !flag7;
					bool flag9 = flag8 | flag5;
					result = flag9;
				}
			}
		}
		return result;
	}

	private bool CalcVisibleLaneDistance(float visibleDistanceMax, float distanceGap, out float retLaneDistanceAbs)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_0023: Invalid comparison between F4 and I4
		//IL_0041: Expected Obj, but got I4
		//IL_004a: Invalid comparison between F4 and I4
		//IL_0073: Invalid comparison between F4 and I4
		//IL_0082: Invalid comparison between F4 and I4
		//IL_0095: Expected Obj, but got F4
		//IL_00a2: Expected Obj, but got F4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00f1: Expected Obj, but got I4
		//IL_00fe: Expected I4, but got Obj
		//IL_0119: Expected F4, but got I4
		//IL_0137: Expected Obj, but got I
		//IL_0147: Expected Obj, but got I
		bool flag = visibleDistanceMax < 0f;
		bool flag2 = !flag;
		bool flag3 = visibleDistanceMax == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		bool flag5 = distanceGap < 0f;
		bool flag6 = !flag5;
		float num = distanceGap - visibleDistanceMax;
		bool flag7 = num < 0f;
		bool flag8 = num == 0f;
		object obj2 = distanceGap ^ visibleDistanceMax;
		object obj3 = distanceGap ^ num;
		object obj4 = obj2 & obj3;
		bool flag9 = (nint)obj4 < 0;
		object obj5 = obj & flag6;
		bool flag10 = flag7 == flag9;
		bool flag11 = !flag10;
		object obj6 = flag11 | flag8;
		bool flag12 = (byte)(obj6 & obj5) != 0;
		bool flag13 = !flag12;
		float value = 0f;
		if (!flag13)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3368]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3360]");
			object obj8 = 0;
			float num2 = distanceGap / visibleDistanceMax;
			float num3 = num2 * (float)obj7;
			float num4 = num3 + (float)obj8;
			value = num4 * 0.5f;
		}
		retLaneDistanceAbs.m_value = value;
		return flag12;
	}
}

using System.Runtime.CompilerServices;
using Gallop;

namespace StandaloneSimulator;

public interface IHorseVisibleCalculator
{
	[SpecialName]
	AroundHorse[] get_VisibleHorses();

	[SpecialName]
	int get_VisibleHorseCount();

	void CheckVisible(float visibleDistanceMax, AroundHorse horse);

	void Clear();
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public sealed class RaceTeamVO
{
	private readonly int <Id>k__BackingField;

	[SpecialName]
	public int get_Id()
	{
		return <Id>k__BackingField;
	}

	public RaceTeamVO(int id)
	{
		<Id>k__BackingField = id;
	}

	[SpecialName]
	public bool get_IsUnassigned()
	{
		int num = <Id>k__BackingField;
		return num == 0;
	}

	public bool IsSameTeam(RaceTeamVO raceTeamVo)
	{
		if (raceTeamVo != null)
		{
			int num = <Id>k__BackingField;
			if (num != 0)
			{
				int num2 = raceTeamVo.<Id>k__BackingField;
				int num3 = num - num2;
				return num3 == 0;
			}
		}
		return false;
	}

	public bool IsDifferentTeam(RaceTeamVO raceTeamVo)
	{
		if (raceTeamVo != null)
		{
			int num = <Id>k__BackingField;
			if (num != 0)
			{
				int num2 = raceTeamVo.<Id>k__BackingField;
				int num3 = num - num2;
				bool flag = num3 == 0;
				return !flag;
			}
		}
		return true;
	}
}

using System;
using System.Text;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public abstract class YamlLoadHelper
{
	public static bool Int2Bool(int value)
	{
		bool flag = value == 0;
		return !flag;
	}

	public static int[] Hex2Int(string hexStr)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_0255: Expected I, but got Obj
		//IL_0265: Expected Obj, but got I
		//IL_0275: Expected Obj, but got I
		if (string.IsNullOrEmpty(hexStr))
		{
			return new int[0];
		}
		int num = hexStr._stringLength;
		int num2 = num + 7;
		bool flag = num < 0;
		int num3 = num ^ num;
		int num4 = num & num3;
		bool flag2 = num4 < 0;
		if (flag != flag2)
		{
			num = num2;
		}
		int num5 = num >> 3;
		int[] array = new int[num5];
		StringBuilder stringBuilder = new StringBuilder(8);
		stringBuilder.set_Length(8);
		int num6 = array.Length;
		if (num6 >= 1)
		{
			object obj = array + 32;
			int num7 = 0;
			int num8 = 3;
			string value9 = default;
			int num11;
			do
			{
				int index = num8 + 3;
				int index2 = num8 - 3;
				char value = hexStr.get_Chars(index);
				stringBuilder.set_Chars(0, value);
				int index3 = num8 + 4;
				char value2 = hexStr.get_Chars(index3);
				stringBuilder.set_Chars(1, value2);
				int index4 = num8 + 1;
				char value3 = hexStr.get_Chars(index4);
				stringBuilder.set_Chars(2, value3);
				int index5 = num8 + 2;
				char value4 = hexStr.get_Chars(index5);
				stringBuilder.set_Chars(3, value4);
				int index6 = num8 - 1;
				char value5 = hexStr.get_Chars(index6);
				stringBuilder.set_Chars(4, value5);
				char value6 = hexStr.get_Chars(num8);
				stringBuilder.set_Chars(5, value6);
				char value7 = hexStr.get_Chars(index2);
				stringBuilder.set_Chars(6, value7);
				int index7 = num8 - 2;
				char value8 = hexStr.get_Chars(index7);
				stringBuilder.set_Chars(7, value8);
				nint num9 = (nint)stringBuilder;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ X8_v12 (Il2CppClass<System.Text.StringBuilder>)+168]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ X8_v12 (Il2CppClass<System.Text.StringBuilder>)+170]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v329 @ X9_v5 (should have been resolved before IL gen)");
				int num10 = Convert.ToInt32(value9, 16);
				num11 = array.Length;
				num7++;
				num8 += 8;
			}
			while (num7 < num11);
		}
		return array;
	}
}

namespace StandaloneSimulator;

public interface IYamlLoadable
{
	void LoadPostProcess();
}

namespace StandaloneSimulator;

public sealed class HorseChallengeMatchPointCalculator
{
}

namespace StandaloneSimulator;

public sealed class HorseScoreCalculator
{
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Gallop;

namespace StandaloneSimulator;

public sealed class TeamScoreCalculator
{
	private List<ScoreData> <ScoreList>k__BackingField = new List<ScoreData>();

	private readonly IHorseRaceInfo[] _teamMember;

	[SpecialName]
	public List<ScoreData> get_ScoreList()
	{
		return <ScoreList>k__BackingField;
	}

	[SpecialName]
	private void set_ScoreList(List<ScoreData> value)
	{
		<ScoreList>k__BackingField = value;
	}

	public TeamScoreCalculator(IHorseRaceInfo[] teamMember)
	{
		_teamMember = teamMember;
	}
}

namespace StandaloneSimulator;

public abstract class SkillTriggerBase : ISkillTrigger
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerParamBase : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerParamBaseFloat : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerParamBaseInputFloat : SkillTriggerParamBaseFloat
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerDistanceBase : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerDistanceSetBase : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerAlways : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Start;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerMonth : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerGrade : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerCourseCornerCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerCourseRotation : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Track;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerGroundType : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return valueRh switch
		{
			1 => SkillTriggerTag.Turf, 
			2 => SkillTriggerTag.Dirt, 
			_ => default, 
		};
	}
}

namespace StandaloneSimulator;

public class SkillTriggerGroundCondition : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Track;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerFurlong : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerFurlongRandom : SkillTriggerDistanceBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerStraightRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Straight;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerWhileInStraightRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Straight;
	}
}

using System.Collections.Generic;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public class SkillTriggerPhaseStraightRandom : SkillTriggerDistanceBase
{
	public static List<SkillTriggerTag> GetTagList(int valueRh)
	{
		//IL_0116: Expected Obj, but got I4
		//IL_0143: Expected Obj, but got I
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected I4, but got Unknown
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		int version = list._version;
		SkillTriggerTag[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num = items.Length;
		if (size < num)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = SkillTriggerTag.Straight;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.Straight);
		}
		bool flag = valueRh < 3;
		bool flag2 = !flag;
		int num2 = valueRh - 3;
		bool flag3 = num2 == 0;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj == null)
		{
			int num3 = 35471360 + 1730;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ X9_v5 (System.Int32)+valueRh @ X0 (System.Int32)]");
			object obj2 = 0;
			object obj3 = obj2 << 2;
			int num4 = 122172824 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v130 @ X10_v7 (System.Int32) (should have been resolved before IL gen)");
		}
		return list;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseLatterHalfStraightRandom : SkillTriggerPhaseStraightRandom
{
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseFirstHalfStraightRandom : SkillTriggerPhaseStraightRandom
{
}

namespace StandaloneSimulator;

public class SkillTriggerLastStraightRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Straight;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerLastStraightOneTime : global::SkillTriggerBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Straight;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerLastStraight : global::SkillTriggerBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Straight;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerStraightFrontType : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Straight;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerSlope : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerSlopeRandom : SkillTriggerDistanceBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerUpSlopeRandom : SkillTriggerSlopeRandom
{
}

namespace StandaloneSimulator;

public class SkillTriggerDownSlopeRandom : SkillTriggerSlopeRandom
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerSlopeRandomLaterHalf : SkillTriggerDistanceBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerUpSlopeRandomLaterHalf : SkillTriggerSlopeRandomLaterHalf
{
}

namespace StandaloneSimulator;

public class SkillTriggerDownSlopeRandomLaterHalf : SkillTriggerSlopeRandomLaterHalf
{
}

namespace StandaloneSimulator;

public class SkillTriggerCorner : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerCornerRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Corner;
	}
}

using System.Collections.Generic;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public class SkillTriggerPhaseCornerRandom : SkillTriggerDistanceBase
{
	public static List<SkillTriggerTag> GetTagList(int valueRh)
	{
		//IL_0116: Expected Obj, but got I4
		//IL_0143: Expected Obj, but got I
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected I4, but got Unknown
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		int version = list._version;
		SkillTriggerTag[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num = items.Length;
		if (size < num)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = SkillTriggerTag.Corner;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.Corner);
		}
		bool flag = valueRh < 3;
		bool flag2 = !flag;
		int num2 = valueRh - 3;
		bool flag3 = num2 == 0;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj == null)
		{
			int num3 = 35471360 + 1730;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ X9_v5 (System.Int32)+valueRh @ X0 (System.Int32)]");
			object obj2 = 0;
			object obj3 = obj2 << 2;
			int num4 = 122173552 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v130 @ X10_v7 (System.Int32) (should have been resolved before IL gen)");
		}
		return list;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseLatterHalfCornerRandom : SkillTriggerPhaseCornerRandom
{
}

namespace StandaloneSimulator;

public class SkillTriggerAllCornerRandom : SkillTriggerDistanceSetBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Corner;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerFinalCorner : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Corner;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerFinalCornerRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Corner;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerFinalCornerLaterHalf : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Corner;
	}
}

using System.Collections.Generic;

namespace StandaloneSimulator;

public class SkillTriggerFinalCornerRandomPhaseMiddle : SkillTriggerPhaseFinalCornerRandom
{
	public static List<SkillTriggerTag> GetTagList()
	{
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		int version = list._version;
		SkillTriggerTag[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num = items.Length;
		SkillTriggerTag[] array;
		if (size < num)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = SkillTriggerTag.Corner;
			int version3 = list._version;
			int version4 = version3 + 1;
			list._version = version4;
			array = items;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.Corner);
			int version5 = list._version;
			array = list._items;
			int version6 = version5 + 1;
			list._version = version6;
		}
		int size3 = list._size;
		int num2 = array.Length;
		if (size3 < num2)
		{
			int size4 = size3 + 1;
			list._size = size4;
			array[size3] = SkillTriggerTag.PhaseMiddle;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.PhaseMiddle);
		}
		return list;
	}
}

using System.Collections.Generic;

namespace StandaloneSimulator;

public class SkillTriggerFinalCornerRandomPhaseEnd : SkillTriggerPhaseFinalCornerRandom
{
	public static List<SkillTriggerTag> GetTagList()
	{
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		int version = list._version;
		SkillTriggerTag[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num = items.Length;
		SkillTriggerTag[] array;
		if (size < num)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = SkillTriggerTag.Corner;
			int version3 = list._version;
			int version4 = version3 + 1;
			list._version = version4;
			array = items;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.Corner);
			int version5 = list._version;
			array = list._items;
			int version6 = version5 + 1;
			list._version = version6;
		}
		int size3 = list._size;
		int num2 = array.Length;
		if (size3 < num2)
		{
			int size4 = size3 + 1;
			list._size = size4;
			array[size3] = SkillTriggerTag.PhaseEnd;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.PhaseEnd);
		}
		return list;
	}
}

namespace StandaloneSimulator;

public abstract class SkillTriggerPhaseFinalCornerRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Corner;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerWeather : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Weather;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerSeason : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Season;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerRaceId : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRaceAccumulateTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRaceAccumulateTimeRandom : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerCourseBasisDistance : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Track;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerCourseDistanceType : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		int num = valueRh - 1;
		if (num < 4)
		{
			return (SkillTriggerTag)valueRh;
		}
		return default;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerCourseDistance : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRaceTrackId : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Track;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerRaceTightTrack : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Track;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerIsDirtGrade : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerAbroad : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Track;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerExistCharaId : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerActivateSpeedSkillCount : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerActivateParamSkillCount : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerActivateHealSkillCount : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerDistanceDiffTop : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerDistanceDiffTopFloat : SkillTriggerParamBaseInputFloat
{
}

namespace StandaloneSimulator;

public class SkillTriggerDistanceDiffInfront : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerDistanceDiffBehind : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBashinDiffInfront : SkillTriggerParamBaseFloat
{
}

namespace StandaloneSimulator;

public class SkillTriggerBashinDiffBehind : SkillTriggerParamBaseFloat
{
}

namespace StandaloneSimulator;

public class SkillTriggerIsLastSpurt : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.LastSpurt;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerLastSpurt : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.LastSpurt;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerFinalGradeHigherCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerFinalGradeLowerCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOvertake : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOvertakeTargetContinueTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOvertakeTargetHaveNoOrderUpContinueTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOvertakeTargetHaveNoOrderDownContinueTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerLaneType : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerLanePer : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerMoveLane : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderOneTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrder : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderUpPhaseMiddle : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderUpPhaseEndAfter : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderUpCorner : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderUpLastSpurt : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderUpFinalCornerAfter : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderUpLaterHalf : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderDownPhaseMiddle : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderDownPhaseEndAfter : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderDownCorner : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderDownLastSpurt : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderDownFinalCornerAfter : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerChangeOrderDownLaterHalf : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.OrderChange;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerRunningStyle : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		//IL_006b: Expected Obj, but got I4
		int num = valueRh - 1;
		int num2 = num & 0xFF;
		bool flag = num2 < 3;
		bool flag2 = !flag;
		int num3 = num2 - 3;
		bool flag3 = num3 == 0;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj == null)
		{
			return (SkillTriggerTag)(num2 + 5);
		}
		return SkillTriggerTag.Null;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerIsRunningStyleCountMax : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrderRateInContinue : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrderRateOutContinue : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrder : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrderRate : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrderRateLastSpurt : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrderLastSpurt : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrderRateFinalCornerEnd : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOrderFinalCornerEnd : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerMotivation : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerPopularity : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Popularity;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPopularityRate : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Popularity;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerGateNumber : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerGateNumberRate : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerPostNumber : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.PostNumber;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPostNumberRate : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.PostNumber;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerHorseDistanceRate : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseRemainDistance : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseDistance : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseViewerIdRemainDistance : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseDistanceDiffRate : SkillTriggerParamBase
{
}

using System.Collections.Generic;

namespace StandaloneSimulator;

public class SkillTriggerPhase : SkillTriggerParamBase
{
	private static readonly Dictionary<HorsePhase, SkillTriggerTag> PHASE_2_TAG_DIC;

	public static SkillTriggerTag GetTag(int valueRh)
	{
		Dictionary<HorsePhase, SkillTriggerTag> pHASE_2_TAG_DIC = PHASE_2_TAG_DIC;
		if (pHASE_2_TAG_DIC.TryGetValue((HorsePhase)valueRh, out var value))
		{
			return value;
		}
		return default;
	}

	public static List<SkillTriggerTag> GetTagList(SkillTriggerOperator op, int valueRh)
	{
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected I4, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected I4, but got Unknown
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		if (op != SkillTriggerOperator.Equal)
		{
			bool flag = op < SkillTriggerOperator.LesserEqual;
			bool flag2 = !flag;
			int num = (int)(op - 5);
			if (op != SkillTriggerOperator.LesserEqual)
			{
				bool flag3 = op < SkillTriggerOperator.GreaterEqual;
				bool flag4 = !flag3;
				if (op == SkillTriggerOperator.GreaterEqual)
				{
					nint num3 = default;
					nint num2 = num3;
					int num4 = valueRh;
					while (true)
					{
						Dictionary<HorsePhase, SkillTriggerTag> pHASE_2_TAG_DIC = PHASE_2_TAG_DIC;
						if (!pHASE_2_TAG_DIC.TryGetValue((HorsePhase)num4, out var value))
						{
							break;
						}
						if (!list.Contains(value))
						{
							int version = list._version;
							SkillTriggerTag[] items = list._items;
							num2 = 0;
							int version2 = version + 1;
							list._version = version2;
							int size = list._size;
							int num5 = items.Length;
							if (size < num5)
							{
								num2 = size + 1;
								int num6 = size << 2;
								int num7 = items + num6;
								list._size = (int)num2;
							}
							else
							{
								list.AddWithResize(value);
							}
						}
						num4++;
					}
				}
			}
			else
			{
				int num8 = valueRh;
				while (true)
				{
					Dictionary<HorsePhase, SkillTriggerTag> pHASE_2_TAG_DIC2 = PHASE_2_TAG_DIC;
					if (!pHASE_2_TAG_DIC2.TryGetValue((HorsePhase)num8, out var value2))
					{
						break;
					}
					if (!list.Contains(value2))
					{
						int version3 = list._version;
						SkillTriggerTag[] items2 = list._items;
						nint num3 = 0;
						int version4 = version3 + 1;
						list._version = version4;
						int size = list._size;
						int num5 = items2.Length;
						bool flag5 = size < num5;
						flag2 = !flag5;
						num = size - num5;
						bool flag6 = num == 0;
						if (!flag2)
						{
							num3 = size + 1;
							int num6 = size << 2;
							int num9 = items2 + num6;
							list._size = (int)num3;
						}
						else
						{
							list.AddWithResize(value2);
						}
					}
					num8--;
				}
			}
		}
		else
		{
			SkillTriggerTag tag = GetTag(valueRh);
			list.Add(tag);
		}
		return list;
	}

	static SkillTriggerPhase()
	{
		PHASE_2_TAG_DIC = new Dictionary<HorsePhase, SkillTriggerTag>
		{
			{
				HorsePhase.Start,
				SkillTriggerTag.PhaseStart
			},
			{
				HorsePhase.MiddleRun,
				SkillTriggerTag.PhaseMiddle
			},
			{
				HorsePhase.End,
				SkillTriggerTag.PhaseEnd
			},
			{
				HorsePhase.Last,
				SkillTriggerTag.PhaseEnd
			}
		};
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseFirstHalf : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseFirstQuarter : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseLaterHalf : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseLaterQuarter : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseLaterHalfRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseFirstHalfRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPhaseFirstQuarterRandom : SkillTriggerDistanceBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return SkillTriggerPhase.GetTag(valueRh);
	}
}

namespace StandaloneSimulator;

public class SkillTriggerAllPhaseRandom : SkillTriggerPhaseRandom
{
}

namespace StandaloneSimulator;

public class SkillTriggerDistanceRateAfterRandom : SkillTriggerDistanceBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseInfrontNearTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseBehindNearTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseInfrontNearLaneTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseBehindNearLaneTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseBehindNearLaneTimeParamSet : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseBehindIn : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHorseBehindOut : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOtherHorseBehind : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlocked : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlockedFront : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlockedSide : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlockedAllContinueTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlockedFrontContinueTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlockedSideContinueTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlockedFrontHpEmpty : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBeBlockedFrontHpEmptyContinueTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRunningStyleCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRunningStyleCountOtherSelf : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRunningStyleCountSame : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.RunningStyleSame;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerRunningStyleCountSameRate : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.RunningStyleSame;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerRunningStyleEqualPopularityOne : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Popularity;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPopularityTopIconNum : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Popularity;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerPopularityIconNum : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Popularity;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerActivateCountPhase : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerActivateCountLaterHalf : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerActivateCount : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerActivateCountAllTeam : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerIsActivateAnySkill : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerIsActivateHealSkill : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerActivateSkillTagGroup : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.SkillActivateCount;
	}
}

namespace StandaloneSimulator;

public abstract class SkillTriggerCharacterActivateAdvantageSkillBase : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerOtherCharacterActivateAdvantageSkill : SkillTriggerCharacterActivateAdvantageSkillBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerPopularityTopCharacterActivateAdvantageSkill : SkillTriggerCharacterActivateAdvantageSkillBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerActivateOtherSkillDetail : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerTemptationCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerTemptationBehind : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerTemptationInfront : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerTemptation : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag()
	{
		return SkillTriggerTag.Temptation;
	}
}

namespace StandaloneSimulator;

public class SkillTriggerRunningStyleTemptationCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerCompeteFightCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerGoodStart : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBadStart : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBaseSpeed : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBaseStamina : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBasePower : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBaseGuts : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerBaseWiz : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHp : SkillTriggerParamBaseFloat
{
}

namespace StandaloneSimulator;

public class SkillTriggerHpPer : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHpEmpty : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerHpEmptyOneTime : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerCurrentSpeed : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerSpeedOrder : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerSurrounded : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerNearHorseCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerNearAroundAccumulateTime : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerNearFrontHorseCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerNearBehindHorseCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerVisibleHorse : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerSameSkillHorseCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerUsedParticularSkillId : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerUsedParticularSkillIdWithDetailIndex : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRunAtFullSpeedRandom : SkillTriggerDistanceBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerSuccessionSkillCount : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRandomLot : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRandomLotShared : SkillTriggerParamBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerRandomLotOtherActivate : global::SkillTriggerBase
{
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public sealed class RaceSimulateData
{
	private const int FRAME_START_INDEX = 1;

	private const int FRAME_NEXT_OFFSET = 1;

	private RaceSimulateDataHeader <Header>k__BackingField;

	private List<RaceSimulateFrameData> _frameDataList;

	private RaceSimulateHorseResultData[] _horseResultDataArray;

	private List<RaceSimulateEventData> _simEvDataList;

	private int _horseNum;

	private float _distanceDiffMax;

	private int _lastFrameIdx;

	private int _lastDistanceIndex;

	private int _lastLaneIndex;

	private float _lastCalcFrameTime;

	[SpecialName]
	public RaceSimulateDataHeader get_Header()
	{
		return <Header>k__BackingField;
	}

	[SpecialName]
	private void set_Header(RaceSimulateDataHeader value)
	{
		<Header>k__BackingField = value;
	}

	[SpecialName]
	public List<RaceSimulateFrameData> get_FrameDataList()
	{
		return _frameDataList;
	}

	public RaceSimulateData(byte[] byteArrray)
	{
		List<RaceSimulateFrameData> frameDataList = new List<RaceSimulateFrameData>(100);
		_frameDataList = frameDataList;
		List<RaceSimulateEventData> list = new List<RaceSimulateEventData>(32);
		list..ctor(32);
		_simEvDataList = list;
		_lastFrameIdx = 1;
		_lastLaneIndex = 1;
		base..ctor();
		Deserialize(byteArrray);
	}

	public int GetHorseDataNum()
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		return horseResultDataArray.Length;
	}

	public RaceSimulateHorseResultData[] GetHorseResultDataArray()
	{
		return _horseResultDataArray;
	}

	public RaceSimulateHorseResultData GetHorseResultData(int horseIndex)
	{
		//IL_0012: Expected I4, but got I8
		if ((int)(horseIndex & 0x80000000L) == 0)
		{
			RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
			int num = horseResultDataArray.Length;
			if (num > horseIndex)
			{
				return horseResultDataArray[horseIndex];
			}
		}
		return null;
	}

	public float GetDistanceDiffMax()
	{
		return _distanceDiffMax;
	}

	public float GetStartDelayTime(int horseIndex)
	{
		//IL_003c: Expected F4, but got I
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ X8_v5 (StandaloneSimulator.RaceSimulateHorseResultData)+24]");
		return 0f;
	}

	public byte GetGutsOrder(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ X8_v5 (StandaloneSimulator.RaceSimulateHorseResultData)+28]");
		return 0;
	}

	public byte GetWizOrder(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ X8_v5 (StandaloneSimulator.RaceSimulateHorseResultData)+29]");
		return 0;
	}

	public void GetResult(int horseIndex, out int finishOrder, out float finishTime)
	{
		//IL_0009: Expected F4, but got I4
		float finishDiffTime = 0f;
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		raceSimulateHorseResultData.GetResult(out finishOrder, out finishTime, out var _, out finishDiffTime);
	}

	public void GetResult(int horseIndex, out int finishOrder, out float finishTime, out float finishTimeRaw, out float finishDiffTime)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		raceSimulateHorseResultData.GetResult(out finishOrder, out finishTime, out finishTimeRaw, out finishDiffTime);
	}

	public float GetLastSpurtStartDistance(int horseIndex)
	{
		//IL_003c: Expected F4, but got I
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ X8_v5 (StandaloneSimulator.RaceSimulateHorseResultData)+2C]");
		return 0f;
	}

	public DefeatType GetDefeat(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ X8_v5 (StandaloneSimulator.RaceSimulateHorseResultData)+34]");
		return DefeatType.Null;
	}

	public float GetLastFrameTime()
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		int index = size - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		return raceSimulateFrameData.Time;
	}

	public float GetLastFrameDistance(int horseIndex)
	{
		//IL_0076: Expected F4, but got I
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		int index = size - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[horseIndex];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ X8_v9 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
		return 0f;
	}

	public RaceSimulateFrameData GetFrameData(float targetTime)
	{
		int frameDataIndex = GetFrameDataIndex(targetTime, 1);
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		return frameDataList.get_Item(frameDataIndex);
	}

	public float GetTimeByDistance(int horseIndex, float targetDistance)
	{
		//IL_0227: Expected F4, but got I4
		//IL_00b8: Expected Obj, but got I
		//IL_00c0: Invalid comparison between Obj and F4
		//IL_00e9: Invalid comparison between F4 and I4
		//IL_0107: Expected Obj, but got I4
		//IL_013d: Expected Obj, but got I
		//IL_0148: Invalid comparison between Obj and F4
		//IL_020e: Expected I4, but got F4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		bool flag = size < 2;
		int num = 0;
		if (!flag)
		{
			int num2 = 1;
			RaceSimulateFrameData raceSimulateFrameData3 = default;
			RaceSimulateFrameData raceSimulateFrameData4 = default;
			object obj5 = default;
			object obj6 = default;
			while (true)
			{
				int index = num2 - 1;
				RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num2);
				RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
				RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[horseIndex];
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ X8_v10 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
				object obj = 0;
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)targetDistance);
				bool flag3 = !flag2;
				float num3 = (float)obj - targetDistance;
				bool flag4 = num3 == 0f;
				bool flag5 = !flag4;
				object obj2 = flag3 & flag5;
				if (obj2 == null)
				{
					RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray2[horseIndex];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v189 @ X8_v13 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
					object obj3 = 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)targetDistance))
					{
						float time = raceSimulateFrameData3.Time;
						float time2 = raceSimulateFrameData4.Time;
						object obj4 = obj5 - obj6;
						float num4 = targetDistance - (float)obj6;
						float num5 = time - time2;
						float num6 = num4 * num5;
						float num7 = num6 / (float)obj4;
						num = (int)(time2 + num7);
						break;
					}
				}
				num2++;
				bool flag6 = size == num2;
				num = 0;
				if (flag6)
				{
					break;
				}
				frameDataList = _frameDataList;
			}
		}
		return num;
	}

	private int GetTopHorseIndexByFrame(int frame)
	{
		//IL_00a1: Expected I8, but got I
		//IL_0128: Expected Obj, but got I4
		//IL_01af: Expected Obj, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(frame);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		int num = horseDataArray.Length;
		int result;
		if (num >= 1)
		{
			long num2 = 4286578687L;
			int num3 = 0;
			result = 0;
			do
			{
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[num3];
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ X11_v7 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
				long num4 = 0L;
				long num5 = num4 - num2;
				bool flag = num5 < 0;
				bool flag2 = num5 == 0;
				long num6 = num4 ^ num2;
				long num7 = num4 ^ num5;
				long num8 = num6 & num7;
				bool flag3 = num8 < 0;
				bool flag4 = flag == flag3;
				bool flag5 = !flag2;
				object obj = flag4 & flag5;
				object obj2 = ~obj;
				if (obj2 == null)
				{
					result = num3;
				}
				num3++;
				bool flag6 = flag == flag3;
				bool flag7 = !flag2;
				object obj3 = flag6 & flag7;
				object obj4 = ~obj3;
				if (obj4 == null)
				{
					num2 = num4;
				}
			}
			while (num3 < num);
		}
		else
		{
			result = 0;
		}
		return result;
	}

	public float GetFirstReachedTimeByDistance(float targetDistance)
	{
		//IL_0240: Expected F4, but got I4
		//IL_00de: Expected Obj, but got I
		//IL_00e6: Invalid comparison between Obj and F4
		//IL_010f: Invalid comparison between F4 and I4
		//IL_012d: Expected Obj, but got I4
		//IL_0163: Expected Obj, but got I
		//IL_016e: Invalid comparison between Obj and F4
		//IL_0227: Expected I4, but got F4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int num = frameDataList._size;
		int num2 = num - 1;
		bool flag = num2 < 1;
		int num3 = 0;
		if (!flag)
		{
			RaceSimulateFrameData raceSimulateFrameData3 = default;
			RaceSimulateFrameData raceSimulateFrameData4 = default;
			object obj5 = default;
			object obj6 = default;
			while (true)
			{
				int index = num - 2;
				RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				num--;
				RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num);
				int topHorseIndexByFrame = GetTopHorseIndexByFrame(num);
				RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
				RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[topHorseIndexByFrame];
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ X8_v11 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
				object obj = 0;
				bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)targetDistance);
				bool flag3 = !flag2;
				float num4 = (float)obj - targetDistance;
				bool flag4 = num4 == 0f;
				bool flag5 = !flag4;
				object obj2 = flag3 & flag5;
				if (obj2 == null)
				{
					RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray2[topHorseIndexByFrame];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ X8_v14 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
					object obj3 = 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)targetDistance))
					{
						float time = raceSimulateFrameData3.Time;
						float time2 = raceSimulateFrameData4.Time;
						object obj4 = obj5 - obj6;
						float num5 = targetDistance - (float)obj6;
						float num6 = time - time2;
						float num7 = num5 * num6;
						float num8 = num7 / (float)obj4;
						num3 = (int)(time2 + num8);
						break;
					}
				}
				bool flag6 = num < 2;
				num3 = 0;
				if (flag6)
				{
					break;
				}
				frameDataList = _frameDataList;
			}
		}
		return num3;
	}

	public float GetDistance(int horseIndex, float targetTime)
	{
		//IL_00d7: Expected Obj, but got I
		//IL_00e7: Expected Obj, but got I
		int frameDataIndex = GetFrameDataIndex(targetTime, 1);
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int index = frameDataIndex - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
		RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(frameDataIndex);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray2[horseIndex];
		RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray[horseIndex];
		float time = raceSimulateFrameData2.Time;
		float time2 = raceSimulateFrameData.Time;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ X9_v6 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ X8_v9 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
		object obj2 = 0;
		float num = time - time2;
		float num2 = targetTime - time2;
		object obj3 = obj - obj2;
		float num3 = num2 * (float)obj3;
		float num4 = num3 / num;
		return (float)obj2 + num4;
	}

	public float GetFirstReachedDistance(float targetTime)
	{
		//IL_0147: Expected F4, but got I4
		//IL_00b8: Invalid comparison between F4 and I4
		//IL_00d6: Expected Obj, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int num = frameDataList._size;
		int num2 = num - 1;
		if (num2 >= 1)
		{
			while (true)
			{
				int index = num - 2;
				RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				num--;
				RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num);
				int topHorseIndexByFrame = GetTopHorseIndexByFrame(num);
				float time = raceSimulateFrameData.Time;
				bool flag = time < targetTime;
				bool flag2 = !flag;
				float num3 = time - targetTime;
				bool flag3 = num3 == 0f;
				bool flag4 = !flag3;
				object obj = flag2 & flag4;
				if (obj == null)
				{
					float time2 = raceSimulateFrameData2.Time;
					if (time2 > targetTime)
					{
						return GetDistance(topHorseIndexByFrame, targetTime);
					}
				}
				if (num < 2)
				{
					break;
				}
				frameDataList = _frameDataList;
			}
		}
		return 0f;
	}

	public void CalcFrameDataCache(float targetTime)
	{
		float lastCalcFrameTime = _lastCalcFrameTime;
		int startIndex;
		if (lastCalcFrameTime > targetTime)
		{
			_lastLaneIndex = 1;
			_lastFrameIdx = 1;
			startIndex = 1;
		}
		else
		{
			startIndex = _lastFrameIdx;
		}
		_lastFrameIdx = (_lastLaneIndex = (_lastDistanceIndex = GetFrameDataIndex(targetTime, startIndex)));
		_lastCalcFrameTime = targetTime;
	}

	public RaceSimulateHorseFrameData GetHorseFrameDataFromCache(int horseIndex)
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastFrameIdx = _lastFrameIdx;
		int index = lastFrameIdx - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		return horseDataArray[horseIndex];
	}

	public float GetCurrentTimeDataFromCache()
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastFrameIdx = _lastFrameIdx;
		int index = lastFrameIdx - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		return raceSimulateFrameData.Time;
	}

	public float GetDistanceFormCache(int horseIndex)
	{
		//IL_00eb: Expected Obj, but got I
		//IL_00fb: Expected Obj, but got I
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastDistanceIndex = _lastDistanceIndex;
		int index = lastDistanceIndex - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
		int lastDistanceIndex2 = _lastDistanceIndex;
		RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(lastDistanceIndex2);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray2[horseIndex];
		RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray[horseIndex];
		float time = raceSimulateFrameData2.Time;
		float time2 = raceSimulateFrameData.Time;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ X9_v6 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ X8_v9 (StandaloneSimulator.RaceSimulateHorseFrameData)+10]");
		object obj2 = 0;
		float lastCalcFrameTime = _lastCalcFrameTime;
		float num = time - time2;
		object obj3 = obj - obj2;
		float num2 = lastCalcFrameTime - time2;
		float num3 = (float)obj3 * num2;
		float num4 = num3 / num;
		return (float)obj2 + num4;
	}

	public float GetLanePositionFromCache(int horseIndex)
	{
		//IL_00eb: Expected Obj, but got I
		//IL_00fb: Expected Obj, but got I
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastLaneIndex = _lastLaneIndex;
		int index = lastLaneIndex - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
		int lastLaneIndex2 = _lastLaneIndex;
		RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(lastLaneIndex2);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray2[horseIndex];
		RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray[horseIndex];
		float time = raceSimulateFrameData2.Time;
		float time2 = raceSimulateFrameData.Time;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ X9_v6 (StandaloneSimulator.RaceSimulateHorseFrameData)+14]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ X8_v9 (StandaloneSimulator.RaceSimulateHorseFrameData)+14]");
		object obj2 = 0;
		float lastCalcFrameTime = _lastCalcFrameTime;
		float num = time - time2;
		object obj3 = obj - obj2;
		float num2 = lastCalcFrameTime - time2;
		float num3 = (float)obj3 * num2;
		float num4 = num3 / num;
		return (float)obj2 + num4;
	}

	private int GetFrameDataIndex(float targetTime, int startIndex)
	{
		//IL_015d: Invalid comparison between F4 and I4
		//IL_020b: Expected Obj, but got I4
		//IL_00b0: Invalid comparison between F4 and I4
		//IL_00ce: Expected Obj, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		if (size <= startIndex || startIndex < 1)
		{
			goto IL_0154;
		}
		int num = startIndex;
		while (true)
		{
			int num2 = num - 1;
			RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(num2);
			List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
			RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num);
			float time = raceSimulateFrameData.Time;
			bool flag = time < targetTime;
			bool flag2 = !flag;
			float num3 = time - targetTime;
			bool flag3 = num3 == 0f;
			bool flag4 = !flag3;
			object obj = flag2 & flag4;
			if (obj == null)
			{
				float time2 = raceSimulateFrameData2.Time;
				if (time2 > targetTime)
				{
					break;
				}
				num2 = num + 1;
			}
			if (num2 < size && num2 >= 1)
			{
				frameDataList = _frameDataList;
				num = num2;
				continue;
			}
			goto IL_0154;
		}
		goto IL_0279;
		IL_0154:
		if (targetTime > 0f)
		{
			List<RaceSimulateFrameData> frameDataList3 = _frameDataList;
			int size2 = frameDataList3._size;
			int result = size2 - 1;
			bool flag5 = size2 < 0;
			bool flag6 = size2 == 0;
			int num4 = size2 ^ size2;
			int num5 = size2 & num4;
			bool flag7 = num5 < 0;
			bool flag8 = flag5 == flag7;
			bool flag9 = !flag6;
			object obj2 = flag8 & flag9;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				return result;
			}
			return 0;
		}
		num = 0;
		goto IL_0279;
		IL_0279:
		return num;
	}

	public void ResetDistanceIndex()
	{
		_lastLaneIndex = 1;
		_lastFrameIdx = 1;
	}

	public unsafe void CopyEventData(ref List<RaceSimulateEventData> copyTo)
	{
		IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
		List<RaceSimulateEventData> list = new List<RaceSimulateEventData>(simEvDataList);
		ref List<RaceSimulateEventData> reference = ref *(List<RaceSimulateEventData>*)list;
	}

	public List<RaceSimulateEventData> GetEventOriginal()
	{
		return _simEvDataList;
	}

	public void AddEvent(float curTime, float curDistance, SimulateEventType type, int[] _params)
	{
		//IL_0146: Expected I4, but got I8
		RaceSimulateEventData item = default;
		while (true)
		{
			<>c__DisplayClass46_0 CS$<>8__locals6 = new <>c__DisplayClass46_0();
			RaceSimulateEventData raceSimulateEventData = new RaceSimulateEventData();
			raceSimulateEventData..ctor();
			CS$<>8__locals6.simEvent = raceSimulateEventData;
			raceSimulateEventData.frameTime = curTime;
			DistanceData distanceData = new DistanceData(curDistance, 0f);
			raceSimulateEventData.distanceData = distanceData;
			RaceSimulateEventData simEvent = CS$<>8__locals6.simEvent;
			simEvent.type = type;
			int num = _params.Length;
			int[] param = new int[num];
			simEvent.param = param;
			RaceSimulateEventData simEvent2 = CS$<>8__locals6.simEvent;
			Array param2 = simEvent2.param;
			int length = _params.Length;
			Array.Copy(_params, param2, length);
			RaceSimulateEventData simEvent3 = CS$<>8__locals6.simEvent;
			simEvent3.activate_count = 1;
			List<RaceSimulateEventData> simEvDataList = _simEvDataList;
			Predicate<RaceSimulateEventData> match = (RaceSimulateEventData x) =>
			{
				RaceSimulateEventData simEvent5 = CS$<>8__locals6.simEvent;
				return x.IsSameType(simEvent5);
			};
			int num2 = simEvDataList.FindLastIndex(match);
			if ((int)(num2 & 0x80000000L) == 0)
			{
				List<RaceSimulateEventData> simEvDataList2 = _simEvDataList;
				RaceSimulateEventData raceSimulateEventData2 = simEvDataList2.get_Item(num2);
				RaceSimulateEventData simEvent4 = CS$<>8__locals6.simEvent;
				int activate_count = raceSimulateEventData2.activate_count;
				int activate_count2 = activate_count + 1;
				simEvent4.activate_count = activate_count2;
			}
			List<RaceSimulateEventData> simEvDataList3 = _simEvDataList;
			simEvDataList3.Add(item);
		}
	}

	public void UpdateLatestEvent(float curDistance, SimulateEventType type, bool isUpdateFinishDistance, int[] _params)
	{
		//IL_003c: Expected Obj, but got I4
		//IL_00f0: Expected Obj, but got I
		//IL_0168: Expected Obj, but got I
		<>c__DisplayClass47_0 CS$<>8__locals4 = new <>c__DisplayClass47_0();
		CS$<>8__locals4.type = type;
		int horseIdx = _params[0];
		object obj = type & (SimulateEventType)0xFF;
		CS$<>8__locals4.horseIdx = horseIdx;
		object obj2;
		if ((nint)obj == 3)
		{
			RaceSimulateEventData raceSimulateEventData = FindLatestSkillEvent(horseIdx, _params);
			obj2 = raceSimulateEventData;
		}
		else
		{
			IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
			Func<RaceSimulateEventData, bool> predicate = (RaceSimulateEventData x) =>
			{
				SimulateEventType type2 = x.type;
				SimulateEventType type3 = CS$<>8__locals4.type;
				if (type2 == type3)
				{
					int[] param = x.param;
					int num = param[0];
					int horseIdx2 = CS$<>8__locals4.horseIdx;
					int num2 = num - horseIdx2;
					return num2 == 0;
				}
				return false;
			};
			obj2 = Enumerable.LastOrDefault(simEvDataList, (Func<, >)(object)predicate);
		}
		if (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ X0_v8 (System.Object)+28]");
			Array destinationArray = (Array)0;
			int val = _params.Length;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ X22_v7 (System.Array)+18]");
			int val2 = 0;
			int length = Math.Min(val, val2);
			Array.Copy(_params, destinationArray, length);
			if (isUpdateFinishDistance)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ X0_v8 (System.Object)+18]");
				DistanceData distanceData = (DistanceData)0;
				distanceData.UpdateFinishDistance(curDistance);
			}
		}
	}

	private RaceSimulateEventData FindLatestSkillEvent(int horseIdx, int[] parameters)
	{
		<>c__DisplayClass48_0 CS$<>8__locals8 = new <>c__DisplayClass48_0();
		CS$<>8__locals8.horseIdx = horseIdx;
		int num = parameters.Length;
		int skillId = parameters[1];
		int num2 = num - 3;
		bool flag = num2 < 0;
		bool flag2 = num2 == 0;
		int num3 = num ^ 3;
		int num4 = num ^ num2;
		int num5 = num3 & num4;
		bool flag3 = num5 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		bool hasSkillDetailIndexInParams = flag4 & flag5;
		CS$<>8__locals8.skillId = skillId;
		CS$<>8__locals8.hasSkillDetailIndexInParams = hasSkillDetailIndexInParams;
		int skillDetailIndex = ((num >= 4) ? parameters[3] : 0);
		CS$<>8__locals8.skillDetailIndex = skillDetailIndex;
		IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
		Func<RaceSimulateEventData, bool> predicate = (RaceSimulateEventData x) =>
		{
			SimulateEventType type = x.type;
			if (type == (SimulateEventType)3)
			{
				int[] param = x.param;
				int num6 = param.Length;
				int num7 = param[0];
				int horseIdx2 = CS$<>8__locals8.horseIdx;
				if (num7 == horseIdx2)
				{
					int num8 = param[1];
					int skillId2 = CS$<>8__locals8.skillId;
					if (num8 == skillId2)
					{
						if (!CS$<>8__locals8.hasSkillDetailIndexInParams)
						{
							return true;
						}
						if (num6 >= 4)
						{
							int num9 = param[3];
							int skillDetailIndex2 = CS$<>8__locals8.skillDetailIndex;
							int num10 = num9 - skillDetailIndex2;
							return num10 == 0;
						}
					}
				}
			}
			return false;
		};
		return (RaceSimulateEventData)Enumerable.LastOrDefault(simEvDataList, (Func<, >)(object)predicate);
	}

	public List<RaceSimulateEventData> GetEventList(SimulateEventType type, int horseIdx)
	{
		<>c__DisplayClass49_0 CS$<>8__locals4 = new <>c__DisplayClass49_0();
		CS$<>8__locals4.type = type;
		CS$<>8__locals4.horseIdx = horseIdx;
		IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
		Func<RaceSimulateEventData, bool> predicate = (RaceSimulateEventData item) =>
		{
			SimulateEventType type2 = item.type;
			SimulateEventType type3 = CS$<>8__locals4.type;
			if (type2 == type3)
			{
				int[] param = item.param;
				int num = param[0];
				int horseIdx2 = CS$<>8__locals4.horseIdx;
				int num2 = num - horseIdx2;
				return num2 == 0;
			}
			return false;
		};
		IEnumerable<RaceSimulateEventData> source = Enumerable.Where(simEvDataList, (Func<, >)(object)predicate);
		return Enumerable.ToList(source);
	}

	private void Deserialize(byte[] bytes)
	{
		if (bytes != null)
		{
			int offset = default;
			int version = (<Header>k__BackingField = DeserializeHeader(bytes, ref offset)).Version;
			if (version >= 100000004 || version >= 20200406)
			{
				Deserialize_Ver20200303_OrNewer(bytes, 0, version);
			}
		}
	}

	public static RaceSimulateDataHeader DeserializeHeader(byte[] bytes)
	{
		int offset = default;
		return DeserializeHeader(bytes, ref offset);
	}

	public static RaceSimulateDataHeader DeserializeHeader(byte[] bytes, ref int offset)
	{
		int num = RaceUtil.BytesToInt32AddOffset(bytes, ref offset);
		byte[] array = new byte[num];
		int value = offset.m_value;
		Array.Copy(bytes, value, array, 0, num);
		int value2 = offset.m_value;
		int value3 = value2 + num;
		offset.m_value = value3;
		return new RaceSimulateDataHeader(array);
	}

	private void DeserializeVer100000004Newer(byte[] bytes, int offset, int version)
	{
		Deserialize_Ver20200303_OrNewer(bytes, offset, version);
	}

	private unsafe void Deserialize_Ver20200303_OrNewer(byte[] bytes, int offset, int version)
	{
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Expected Ref, but got Unknown
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Expected Ref, but got Unknown
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Expected Obj, but got Unknown
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected Obj, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected I4, but got Unknown
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected I4, but got Unknown
		int retOffset = default;
		RaceUtil.BytesToFloatAddOffset(bytes, ref *(float*)(this + 52), ref retOffset);
		ref int reference = ref *(int*)(this + 48);
		RaceUtil.BytesToInt32AddOffset(bytes, ref reference, ref retOffset);
		int charaSize = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		RaceSimulateDataHeader raceSimulateDataHeader = <Header>k__BackingField;
		int version2 = raceSimulateDataHeader.Version;
		int num;
		if (version2 > 100000003)
		{
			num = 0;
		}
		else
		{
			int num2 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
			num = num2;
		}
		int num3 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int num4 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int num5 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		List<RaceSimulateFrameData> frameDataList = new List<RaceSimulateFrameData>(num4);
		_frameDataList = frameDataList;
		if (num4 >= 1)
		{
			int num7 = default;
			int num6 = num7;
			int num8 = num4;
			retOffset = retOffset.m_value;
			bool flag;
			do
			{
				byte[] array = new byte[num5];
				Array.Copy(bytes, retOffset, array, 0, num5);
				int num9 = retOffset + num5;
				int horseNum = _horseNum;
				RaceSimulateFrameData raceSimulateFrameData = new RaceSimulateFrameData(array, version, horseNum, charaSize);
				raceSimulateFrameData..ctor(array, version, horseNum, charaSize);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				int version3 = frameDataList2._version;
				RaceSimulateFrameData[] items = frameDataList2._items;
				int version4 = version3 + 1;
				frameDataList2._version = version4;
				int size = frameDataList2._size;
				int num10 = items.Length;
				if (size < num10)
				{
					int size2 = size + 1;
					num6 = size << 3;
					int num11 = items + num6;
					frameDataList2._size = size2;
				}
				else
				{
					frameDataList2.AddWithResize(raceSimulateFrameData);
				}
				num8--;
				flag = num8 != 1;
				num7 = num6;
				retOffset = num9;
			}
			while (flag);
		}
		int num12 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int value = retOffset + num12;
		int horseNum2 = _horseNum;
		int[] array2 = new int[horseNum2];
		RaceSimulateDataHeader raceSimulateDataHeader2 = <Header>k__BackingField;
		int version5 = raceSimulateDataHeader2.Version;
		int value2 = reference.m_value;
		bool flag2 = version5 <= 100000003;
		retOffset.m_value = value;
		if (!flag2)
		{
			bool flag3 = value2 < 1;
			retOffset.m_value = value;
			if (!flag3)
			{
				object obj = array2 + 32;
				int num13 = 0;
				bool flag4;
				do
				{
					int num14 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
					value2 = reference.m_value;
					num13++;
					flag4 = num13 < value2;
					retOffset.m_value = retOffset.m_value;
				}
				while (flag4);
			}
		}
		RaceSimulateHorseResultData[] array3 = (_horseResultDataArray = new RaceSimulateHorseResultData[value2]);
		object obj2 = array2 + 32;
		int num15 = 0;
		RaceSimulateHorseResultData[] array4 = array3;
		retOffset = retOffset.m_value;
		while (true)
		{
			int num16 = array4.Length;
			if (num15 >= num16)
			{
				break;
			}
			RaceSimulateDataHeader raceSimulateDataHeader3 = <Header>k__BackingField;
			int version6 = raceSimulateDataHeader3.Version;
			int num17 = 100000003 + 1;
			int num18;
			Array byteArray;
			if (version6 < num17)
			{
				byte[] array5 = new byte[num];
				Array.Copy(bytes, retOffset, array5, 0, num);
				num18 = retOffset + num;
				byteArray = array5;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ X26_v11+v147 @ X28_v7 (System.Int32)*4]");
				int num19 = 0;
				byte[] array6 = new byte[num19];
				Array.Copy(bytes, retOffset, array6, 0, num19);
				num18 = retOffset + num19;
				byteArray = array6;
			}
			RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
			RaceSimulateHorseResultData raceSimulateHorseResultData = new RaceSimulateHorseResultData((byte[])byteArray, version);
			int num7 = num15 << 3;
			int num20 = horseResultDataArray + num7;
			RaceSimulateHorseResultData[] horseResultDataArray2 = _horseResultDataArray;
			num15++;
			array4 = horseResultDataArray2;
			retOffset = num18;
		}
		int num21 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int num22 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		List<RaceSimulateEventData> simEvDataList = new List<RaceSimulateEventData>(num22);
		_simEvDataList = simEvDataList;
		bool flag5 = num22 < 1;
		int num23 = num22;
		if (!flag5)
		{
			do
			{
				short num24 = RaceUtil.BytesToInt16AddOffset(bytes, ref retOffset);
				byte[] array7 = new byte[num24];
				Array.Copy(bytes, retOffset, array7, 0, num24);
				RaceSimulateEventData raceSimulateEventData = new RaceSimulateEventData();
				raceSimulateEventData.Deserialize(array7, version);
				List<RaceSimulateEventData> simEvDataList2 = _simEvDataList;
				simEvDataList2.Add(raceSimulateEventData);
				num23--;
			}
			while (num23 != 1);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public class RaceSimulateDataHeader
{
	public const int SIMULATE_DATA_VERSION_20200406 = 20200406;

	public const int SIMULATE_DATA_VERSION_20200708 = 20200708;

	public const int SIMULATE_DATA_VERSION_20201027 = 20201027;

	public const int SIMULATE_DATA_VERSION_100000000 = 100000000;

	public const int SIMULATE_DATA_VERSION_100000001 = 100000001;

	public const int SIMULATE_DATA_VERSION_100000002 = 100000002;

	public const int SIMULATE_DATA_VERSION_100000003 = 100000003;

	public const int SIMULATE_DATA_VERSION_100000004 = 100000004;

	public const int SIMULATE_DATA_VERSION_100000005 = 100000005;

	public const int SIMULATE_DATA_VERSION = 100000005;

	public int Version = 100000005;

	public RaceSimulateDataHeader(int version)
	{
		Version = version;
	}

	public RaceSimulateDataHeader(byte[] byteArray)
	{
		int version = BitConverter.ToInt32(byteArray, 0);
		Version = version;
	}

	public byte[] Serialize()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_005b: Expected Obj, but got I
		//IL_00a9: Expected Obj, but got I
		//IL_00be: Expected Obj, but got I
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected I4, but got Unknown
		byte[][] array = new byte[1][];
		int version = Version;
		byte[] bytes = BitConverter.GetBytes(version);
		array[0] = bytes;
		Func<, > func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_8 = (byte[] b) => b.Length);
		}
		int num = Enumerable.Sum<byte[]>((IEnumerable<byte[]>)array, func);
		byte[] array2 = new byte[num];
		int num2 = array.Length;
		if (num2 >= 1)
		{
			object obj = array + 32;
			int num3 = 0;
			int num4 = 0;
			int num5;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ X23_v7+v138 @ X22_v8 (System.Int32)*8]");
				Array sourceArray = (Array)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ X0_v20 (System.Array)+18]");
				int length = 0;
				Array.Copy(sourceArray, 0, array2, num4, length);
				num5 = array.Length;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ X23_v7+v138 @ X22_v8 (System.Int32)*8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ X9_v6+18]");
				object obj3 = 0;
				num3++;
				num4 += obj3;
			}
			while (num3 < num5);
		}
		return array2;
	}

	private void Deserialize(byte[] bytes)
	{
		int version = BitConverter.ToInt32(bytes, 0);
		Version = version;
	}
}

namespace StandaloneSimulator;

public enum SimulateEventType : byte
{
	Score = 0,
	ChallengeMatchPoint = 2,
	NOUSE_2 = 4,
	Skill = 6,
	CompeteTop = 8,
	CompeteFight = 10,
	ReleaseConservePower = 12,
	StaminaLimitBreakBuff = 14,
	CompeteBeforeSpurt = 16,
	StaminaKeep = 18,
	SecureLead = 20,
	Performance = 22,
	RunAtFullSpeed = 24,
	LastSpurt = 26,
	Temptation = 28,
	BadStart = 30
}

namespace StandaloneSimulator;

public enum SimulateEventStatus : byte
{
	None = 0,
	ValueMaxFirst = 2,
	ValueMax = 4
}

namespace StandaloneSimulator;

public enum SkillAbilityValueStatus : byte
{
	Default = 0,
	NotValueMax = 2,
	ValueMax = 4
}

namespace StandaloneSimulator;

public enum SkillAbilityTimeStatus : byte
{
	Default = 0,
	NotValueMax = 2,
	ValueMax = 4
}

using System;
using System.Collections.Generic;
using System.Text;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public class RaceSimulateEventData
{
	public const int COMMON_PARAM_INDEX_HORSE_INDEX = 0;

	public const int SKILL_PARAM_INDEX_SKILL_ID = 1;

	public const int SKILL_PARAM_INDEX_SKILL_DETAIL_INDEX = 3;

	public const int MIN_ACTIVATE_COUNT = 1;

	public const int DEFAULT_CONTINUOUS_FINISH_TIME = 0;

	public float frameTime;

	public DistanceData distanceData;

	public SimulateEventType type;

	public int[] param;

	public int activate_count;

	public int RaceAnalyzeSkillId;

	public List<SkillEffectCategory> RaceAnalyzeSkillCategoryList = new List<SkillEffectCategory>();

	public SkillRarity RaceAnalyzeSkillRarity = SkillRarity.Rarity1;

	public byte[] IntArray2Bytes(int[] array)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		int num = array.Length;
		int num2 = num << 2;
		byte[] array2 = new byte[num2];
		int num3 = array.Length;
		if (num3 >= 1)
		{
			object obj = array + 32;
			int num4 = 0;
			int num5 = 0;
			int num6;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ X23_v4+v60 @ X21_v5 (System.Int32)]");
				int value = 0;
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Copy(bytes, 0, array2, num5, 4);
				num6 = array.Length;
				num4++;
				num5 += 4;
			}
			while (num4 < num6);
		}
		return array2;
	}

	public unsafe void ToStr(StringBuilder buf)
	{
		//IL_00eb: Expected Ref, but got F4
		//IL_00f8: Expected Obj, but got Ref
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		float num = (float)this + 16f;
		string text = ((float*)num)->ToString();
		object obj = default;
		string text2 = ((Enum)(&obj)).ToString();
		string value = text + "," + text2 + ",";
		StringBuilder stringBuilder = buf.Append(value);
		int[] array = param;
		int num2 = 32;
		int num3 = 0;
		while (true)
		{
			int num4 = array.Length;
			if (num3 >= num4)
			{
				break;
			}
			int num5 = array + num2;
			num3++;
			int num6 = num2 + 4;
			string text3 = ((int*)num5)->ToString();
			string value2 = text3 + ",";
			StringBuilder stringBuilder2 = buf.Append(value2);
			array = param;
			num2 = num6;
		}
		string text4 = default;
		string value3 = text4;
		StringBuilder stringBuilder3 = buf.Append(value3);
	}

	public bool IsSameType(RaceSimulateEventData other)
	{
		//IL_00c0: Expected Obj, but got I
		//IL_00d0: Expected Obj, but got I
		//IL_00e0: Expected Obj, but got I
		<>c__DisplayClass16_0 obj = new <>c__DisplayClass16_0();
		obj.other = other;
		SimulateEventType simulateEventType = type;
		SimulateEventType simulateEventType2 = other.type;
		if (simulateEventType == simulateEventType2)
		{
			obj.paramIndexHorseIndex = 0;
			obj.skillParamIndexSkillId = 1;
			IntPtr method = default;
			Predicate<RaceSimulateEventData> predicate = new Predicate<RaceSimulateEventData>(obj, method);
			IntPtr intPtr = (IntPtr)((simulateEventType != (SimulateEventType)3) ? 0 : 0);
			method = intPtr;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X0_v8 (System.Predicate`1<StandaloneSimulator.RaceSimulateEventData>)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X0_v8 (System.Predicate`1<StandaloneSimulator.RaceSimulateEventData>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X0_v8 (System.Predicate`1<StandaloneSimulator.RaceSimulateEventData>)+28]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v132 @ X3_v3 (should have been resolved before IL gen)");
		}
		return false;
	}

	public void Deserialize(byte[] bytes, int version)
	{
		if (version < 100000005)
		{
			if (version == 100000004)
			{
				int num = _Deserialize_Ver20200406_OrNewer(bytes);
				int retOffset = num;
				byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
				int num2 = b & 0xFF;
				activate_count = num2;
			}
			else
			{
				int num3 = _Deserialize_Ver20200406_OrNewer(bytes);
			}
		}
		else
		{
			int num4 = _Deserialize_Ver100000005_OrNewer(bytes);
		}
	}

	private int _Deserialize_Ver100000005_OrNewer(byte[] bytes)
	{
		int num = _Deserialize_Ver20200406_OrNewer(bytes);
		int retOffset = default;
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		int num2 = b & 0xFF;
		activate_count = num2;
		float num3 = BitConverter.ToSingle(bytes, retOffset);
		int startIndex = retOffset + 4;
		float num4 = BitConverter.ToSingle(bytes, startIndex);
		int result = retOffset + 8;
		DistanceData distanceData = new DistanceData();
		distanceData.<startDistance>k__BackingField = num3;
		distanceData.<finishDistance>k__BackingField = num4;
		this.distanceData = distanceData;
		return result;
	}

	private int _Deserialize_Ver100000004_OrNewer(byte[] bytes)
	{
		int num = _Deserialize_Ver20200406_OrNewer(bytes);
		int retOffset = default;
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		int num2 = b & 0xFF;
		activate_count = num2;
		return retOffset;
	}

	private int _Deserialize_Ver20200406_OrNewer(byte[] bytes)
	{
		float num = BitConverter.ToSingle(bytes, 0);
		frameTime = num;
		int retOffset = default;
		SimulateEventType simulateEventType = (SimulateEventType)RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		type = simulateEventType;
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		int num2 = b & 0xFF;
		int[] array = (param = new int[num2]);
		int num3 = retOffset;
		int num4 = 0;
		bool flag2;
		do
		{
			int num5 = array.Length;
			if (num4 < num5)
			{
				int num6 = BitConverter.ToInt32(bytes, num3);
				array[num4] = num6;
				int[] array2 = param;
				num3 += 4;
				num4++;
				bool flag = array2 == null;
				flag2 = !flag;
				array = array2;
				continue;
			}
			return num3;
		}
		while (flag2);
		throw new NullReferenceException();
	}
}

using System;

namespace StandaloneSimulator;

public sealed class RaceSimulateFrameData
{
	public float Time;

	public RaceSimulateHorseFrameData[] HorseDataArray;

	public RaceSimulateFrameData(float curTime, RaceSimulateHorseFrameData[] frameDataArray)
	{
		Time = curTime;
		HorseDataArray = frameDataArray;
	}

	public RaceSimulateFrameData(byte[] byteArray, int version, int charaNum, int charaSize)
	{
		if (version >= 20200406)
		{
			Deserialize_Ver20200406_OrNewer(byteArray, version, charaNum, charaSize);
		}
	}

	public void Deserialize(byte[] bytes, int version, int charaNum, int charaSize)
	{
		if (version >= 20200406)
		{
			Deserialize_Ver20200406_OrNewer(bytes, version, charaNum, charaSize);
		}
	}

	private void Deserialize_Ver20200406_OrNewer(byte[] bytes, int version, int charaNum, int charaSize)
	{
		float time = BitConverter.ToSingle(bytes, 0);
		Time = time;
		int num = default;
		RaceSimulateHorseFrameData[] array = (HorseDataArray = new RaceSimulateHorseFrameData[num]);
		int num2 = 0;
		int num3 = 4;
		int num5 = default;
		while (true)
		{
			int num4 = array.Length;
			if (num2 < num4)
			{
				byte[] array2 = new byte[num5];
				Array.Copy(bytes, num3, array2, 0, num5);
				RaceSimulateHorseFrameData[] horseDataArray = HorseDataArray;
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = new RaceSimulateHorseFrameData();
				raceSimulateHorseFrameData.BlockFrontHorseIndex = -1;
				raceSimulateHorseFrameData.Deserialize(array2, version);
				horseDataArray[num2] = raceSimulateHorseFrameData;
				array = HorseDataArray;
				num3 += num5;
				num2++;
				continue;
			}
			break;
		}
	}
}

using System;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public sealed class RaceSimulateHorseFrameData
{
	public const int BLOCK_HORSEINDEX_NULL = -1;

	public float Distance;

	public float LanePosition;

	public float Speed;

	public float Hp;

	public sbyte TemptationMode;

	public sbyte BlockFrontHorseIndex = -1;

	private const float SpeedAccuracy = 100f;

	private const float LaneAccuracy = 10000f;

	public RaceSimulateHorseFrameData(byte[] byteArray, int version)
	{
		Deserialize(byteArray, version);
	}

	public static int CalcSize()
	{
		return 12;
	}

	public void Deserialize(byte[] bytes, int version)
	{
		int num = 20200406 + 621;
		if (version < num)
		{
			if (version >= 20200406)
			{
				Deserialize_Ver20200406_OrNewer(bytes);
			}
		}
		else
		{
			Deserialize_Ver20201027_OrNewer(bytes);
		}
	}

	private unsafe void Deserialize_Ver20201027_OrNewer(byte[] bytes)
	{
		//IL_0043: Expected Obj, but got I
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Ref, but got Unknown
		//IL_00e7: Expected F4, but got I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Ref, but got Unknown
		float distance = BitConverter.ToSingle(bytes, 0);
		Distance = distance;
		ushort num = BitConverter.ToUInt16(bytes, 4);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D345C]");
		object obj = 0;
		int num2 = num & 0xFFFF;
		float lanePosition = (float)num2 / (float)obj;
		LanePosition = lanePosition;
		ushort num3 = BitConverter.ToUInt16(bytes, 6);
		int num4 = num3 & 0xFFFF;
		float speed = (float)num4 / 1.1204035E+09f;
		Speed = speed;
		ushort num5 = BitConverter.ToUInt16(bytes, 8);
		int num6 = num5 & 0xFFFF;
		ref sbyte retVal = ref *(sbyte*)(this + 32);
		int retOffset = 10;
		Hp = num6;
		RaceUtil.BytesToSByteAddOffset(bytes, ref retVal, ref retOffset);
		RaceUtil.BytesToSByteAddOffset(bytes, ref *(sbyte*)(this + 33), ref retOffset);
	}

	private unsafe void Deserialize_Ver20200406_OrNewer(byte[] bytes)
	{
		//IL_0043: Expected Obj, but got I
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Ref, but got Unknown
		//IL_00e7: Expected F4, but got I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Ref, but got Unknown
		float distance = BitConverter.ToSingle(bytes, 0);
		Distance = distance;
		ushort num = BitConverter.ToUInt16(bytes, 4);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D345C]");
		object obj = 0;
		int num2 = num & 0xFFFF;
		float lanePosition = (float)num2 / (float)obj;
		LanePosition = lanePosition;
		ushort num3 = BitConverter.ToUInt16(bytes, 6);
		int num4 = num3 & 0xFFFF;
		float speed = (float)num4 / 1.1204035E+09f;
		Speed = speed;
		ushort num5 = BitConverter.ToUInt16(bytes, 8);
		int num6 = num5 & 0xFFFF;
		ref sbyte retVal = ref *(sbyte*)(this + 32);
		int retOffset = 10;
		Hp = num6;
		RaceUtil.BytesToSByteAddOffset(bytes, ref retVal, ref retOffset);
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		RaceUtil.BytesToSByteAddOffset(bytes, ref *(sbyte*)(this + 33), ref retOffset);
	}
}

using System;
using Cpp2ILInjected;

namespace StandaloneSimulator;

public sealed class RaceSimulateHorseResultData
{
	public int FinishOrder = -1;

	public float FinishTime;

	public float FinishTimeRaw;

	public float FinishDiffTime;

	public float RunUpTimeRaw;

	public float StartDelayTime;

	public byte GutsOrder;

	public byte WizOrder;

	public float LastSpurtStartDistance;

	public byte RunningStyle;

	public int Defeat;

	public NoActivateSkill[] NoActivateSkillArray;

	public RaceSimulateHorseResultData(float startDelayTime, int gutsOrder, int wizOrder, int finishOrder, float finishTimeScaled, float finishTimeRaw, float finishTimeDiffFromPrevHorse, float runUpTimeRaw, float lastSpurtStartDistance, RunningStyle runningStyle, DefeatType defeatType, NoActivateSkill[] noActivateSkillArray)
	{
		//IL_000f: Expected I4, but got I8
		RunUpTimeRaw = runUpTimeRaw;
		StartDelayTime = startDelayTime;
		GutsOrder = (byte)gutsOrder;
		WizOrder = (byte)wizOrder;
		FinishOrder = finishOrder;
		FinishTime = finishTimeScaled;
		FinishTimeRaw = finishTimeRaw;
		FinishDiffTime = finishTimeDiffFromPrevHorse;
		LastSpurtStartDistance = lastSpurtStartDistance;
		RunningStyle = (byte)runningStyle;
		Defeat = (int)defeatType;
		NoActivateSkillArray = noActivateSkillArray;
	}

	public RaceSimulateHorseResultData(byte[] byteArray, int version)
	{
		//IL_000f: Expected I4, but got I8
		Deserialize(byteArray, version);
	}

	public void GetResult(out int finishOrder, out float finishTime, out float finishTimeRaw, out float finishDiffTime)
	{
		int finishOrder2 = FinishOrder;
		finishOrder.m_value = finishOrder2;
		float finishTime2 = FinishTime;
		finishTime.m_value = finishTime2;
		float finishTimeRaw2 = FinishTimeRaw;
		finishTimeRaw.m_value = finishTimeRaw2;
		float finishDiffTime2 = FinishDiffTime;
		finishDiffTime.m_value = finishDiffTime2;
	}

	public void SetLastSpurtStartDistance(float lastSpurtStartDistance)
	{
		LastSpurtStartDistance = lastSpurtStartDistance;
	}

	public float GetLastSpurtStartDistance()
	{
		return LastSpurtStartDistance;
	}

	public void SetRunningStyle(RunningStyle runningStyle)
	{
		RunningStyle = (byte)runningStyle;
	}

	public RunningStyle GetRunningStyle()
	{
		return (RunningStyle)RunningStyle;
	}

	public void SetDefeat(DefeatType defeatType)
	{
		Defeat = (int)defeatType;
	}

	public DefeatType GetDefeat()
	{
		return (DefeatType)Defeat;
	}

	public float GetStartDelayTime()
	{
		return StartDelayTime;
	}

	public byte GetGutsOrder()
	{
		return GutsOrder;
	}

	public byte GetWizOrder()
	{
		return WizOrder;
	}

	private int CalcSize()
	{
		NoActivateSkill[] noActivateSkillArray = NoActivateSkillArray;
		int num = noActivateSkillArray.Length;
		int num2 = num << 2;
		int num3 = num + num2;
		return num3 + 39;
	}

	public void Deserialize(byte[] bytes, int version)
	{
		int num = 100000003 + 1;
		int offset = default;
		offset.m_value = 0;
		if (version < num)
		{
			if (version == 100000003)
			{
				Deserialize_Ver20200406_OrNewer(bytes, ref offset);
				float runUpTimeRaw = BitConverter.ToSingle(bytes, offset);
				RunUpTimeRaw = runUpTimeRaw;
			}
			else if (version >= 20200406)
			{
				Deserialize_Ver20200406_OrNewer(bytes, ref offset);
			}
		}
		else
		{
			Deserialize_Ver100000004_OrNewer(bytes, ref offset);
		}
	}

	private void Deserialize_Ver100000004_OrNewer(byte[] bytes, ref int offset)
	{
		//IL_00b2: Expected I, but got Obj
		Deserialize_Ver20200406_OrNewer(bytes, ref offset);
		int value = offset.m_value;
		float runUpTimeRaw = BitConverter.ToSingle(bytes, value);
		RunUpTimeRaw = runUpTimeRaw;
		int value2 = offset.m_value;
		int num = BitConverter.ToInt32(bytes, offset.m_value = value2 + 4);
		int value3 = offset.m_value;
		int value4 = value3 + 4;
		offset.m_value = value4;
		NoActivateSkill[] noActivateSkillArray = new NoActivateSkill[num];
		NoActivateSkillArray = noActivateSkillArray;
		if (num < 1)
		{
			return;
		}
		byte b = default;
		b.m_value = b.m_value;
		int num2 = 0;
		object obj = default;
		while (true)
		{
			int value5 = offset.m_value;
			int num3 = BitConverter.ToInt32(bytes, value5);
			int value6 = offset.m_value;
			int value7 = value6 + 4;
			offset.m_value = value7;
			b = 0;
			RaceUtil.BytesToByteAddOffset(bytes, ref b, ref offset);
			NoActivateSkill[] noActivateSkillArray2 = NoActivateSkillArray;
			NoActivateSkill noActivateSkill = new NoActivateSkill();
			noActivateSkill..ctor();
			noActivateSkill.<SkillId>k__BackingField = num3;
			noActivateSkill.<ReasonByte>k__BackingField = 0;
			nint num4 = (nint)noActivateSkillArray2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ X8_v13 (Il2CppClass<StandaloneSimulator.NoActivateSkill[]>)+40]");
			int num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
			if (obj == null)
			{
				break;
			}
			num2++;
			noActivateSkillArray2[num2] = noActivateSkill;
			bool flag = num != num2;
			b.m_value = 0;
			if (!flag)
			{
				return;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5CA8");
		throw new OutOfMemoryException();
	}

	private void Deserialize_Ver100000003_OrNewer(byte[] bytes, ref int offset)
	{
		Deserialize_Ver20200406_OrNewer(bytes, ref offset);
		int value = offset.m_value;
		float runUpTimeRaw = BitConverter.ToSingle(bytes, value);
		RunUpTimeRaw = runUpTimeRaw;
		int value2 = offset.m_value;
		int value3 = value2 + 4;
		offset.m_value = value3;
	}

	private unsafe void Deserialize_Ver20200406_OrNewer(byte[] bytes, ref int offset)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Ref, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Ref, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Ref, but got Unknown
		int value = offset.m_value;
		int finishOrder = BitConverter.ToInt32(bytes, value);
		FinishOrder = finishOrder;
		int value2 = offset.m_value;
		float finishTime = BitConverter.ToSingle(bytes, offset.m_value = value2 + 4);
		FinishTime = finishTime;
		int value3 = offset.m_value;
		float finishDiffTime = BitConverter.ToSingle(bytes, offset.m_value = value3 + 4);
		FinishDiffTime = finishDiffTime;
		int value4 = offset.m_value;
		float startDelayTime = BitConverter.ToSingle(bytes, offset.m_value = value4 + 4);
		StartDelayTime = startDelayTime;
		int value5 = offset.m_value;
		ref byte retVal = ref *(byte*)(this + 40);
		int value6 = value5 + 4;
		offset.m_value = value6;
		RaceUtil.BytesToByteAddOffset(bytes, ref retVal, ref offset);
		RaceUtil.BytesToByteAddOffset(bytes, ref *(byte*)(this + 41), ref offset);
		int value7 = offset.m_value;
		float lastSpurtStartDistance = BitConverter.ToSingle(bytes, value7);
		LastSpurtStartDistance = lastSpurtStartDistance;
		int value8 = offset.m_value;
		ref byte retVal2 = ref *(byte*)(this + 48);
		int value9 = value8 + 4;
		offset.m_value = value9;
		RaceUtil.BytesToByteAddOffset(bytes, ref retVal2, ref offset);
		int value10 = offset.m_value;
		int defeat = BitConverter.ToInt32(bytes, value10);
		Defeat = defeat;
		int value11 = offset.m_value;
		float finishTimeRaw = BitConverter.ToSingle(bytes, offset.m_value = value11 + 4);
		FinishTimeRaw = finishTimeRaw;
		int value12 = offset.m_value;
		int value13 = value12 + 4;
		offset.m_value = value13;
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface ISkillAbility
{
	[SpecialName]
	SkillAbilityType get_AbilityType();
}

using System;
using System.Collections.Generic;
using System.Linq;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public abstract class SkillAbilityValueLevelCalculator
{
	public static float ApplyLevelToValue(int level, SkillAbilityType type, float value, SkillAbilityValueLevelUsage valueLevelUsage)
	{
		float levelCoef = GetLevelCoef(level, type);
		double num;
		double num2;
		if (valueLevelUsage != SkillAbilityValueLevelUsage.Inverse)
		{
			bool flag = valueLevelUsage == SkillAbilityValueLevelUsage.Normal;
			num = levelCoef;
			if (!flag)
			{
				num2 = value;
				goto IL_008d;
			}
		}
		else
		{
			num = 1.0 / (double)levelCoef;
		}
		num2 = num * (double)value;
		goto IL_008d;
		IL_008d:
		return (float)num2;
	}

	private static float GetLevelCoef(int level, SkillAbilityType type)
	{
		//IL_0116: Expected Obj, but got I
		//IL_012b: Expected Obj, but got I
		<>c__DisplayClass1_0 CS$<>8__locals2 = new <>c__DisplayClass1_0();
		CS$<>8__locals2.level = level;
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterSkillLevelValue masterSkillLevelValue = instance.<masterSkillLevelValue>k__BackingField;
		List<SkillLevelValue> listWithAbilityTypeOrderByLevelAsc = masterSkillLevelValue.GetListWithAbilityTypeOrderByLevelAsc((int)type);
		bool flag = listWithAbilityTypeOrderByLevelAsc == null;
		double num = 1.0;
		if (!flag)
		{
			int size = listWithAbilityTypeOrderByLevelAsc._size;
			bool flag2 = size == 0;
			num = 1.0;
			if (!flag2)
			{
				Func<SkillLevelValue, bool> predicate = (SkillLevelValue a) =>
				{
					int level2 = a.Level;
					int level3 = CS$<>8__locals2.level;
					int num2 = level2 - level3;
					return num2 == 0;
				};
				object obj = Enumerable.FirstOrDefault((IEnumerable<SkillLevelValue>)listWithAbilityTypeOrderByLevelAsc, (Func<, >)(object)predicate);
				bool flag3 = obj == null;
				num = 1.0;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ X0_v16 (System.Object)+1C]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D2DAC]");
					object obj3 = 0;
					num = (double)obj2 * (double)obj3;
				}
			}
		}
		return (float)num;
	}

	private static float ApplyLevelCoefToValue(float coefFloat, float value, SkillAbilityValueLevelUsage valueLevelUsage)
	{
		double num;
		double num2;
		if (valueLevelUsage != SkillAbilityValueLevelUsage.Inverse)
		{
			bool flag = valueLevelUsage == SkillAbilityValueLevelUsage.Normal;
			num = coefFloat;
			if (!flag)
			{
				num2 = value;
				goto IL_007c;
			}
		}
		else
		{
			num = 1.0 / (double)coefFloat;
		}
		num2 = num * (double)value;
		goto IL_007c;
		IL_007c:
		return (float)num2;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface ISkillDetail
{
	[SpecialName]
	SkillData get_SkillMaster();

	[SpecialName]
	string get_SkillEffectName();

	[SpecialName]
	void set_SkillEffectName(string value);

	[SpecialName]
	string get_ActivateEffectName();

	[SpecialName]
	void set_ActivateEffectName(string value);

	[SpecialName]
	string get_MainCueName();

	[SpecialName]
	void set_MainCueName(string value);

	[SpecialName]
	string get_ActivateCueName();

	[SpecialName]
	void set_ActivateCueName(string value);

	[SpecialName]
	int get_SkillId();

	[SpecialName]
	int get_SkillLevel();

	[SpecialName]
	List<ISkillAbility> get_Abilities();

	[SpecialName]
	bool get_IsDebuff();

	[SpecialName]
	void set_IsDebuff(bool value);

	[SpecialName]
	SkillCategory get_Category();

	[SpecialName]
	void set_Category(SkillCategory value);

	[SpecialName]
	SkillIconCategory get_IconCategory();

	[SpecialName]
	void set_IconCategory(SkillIconCategory value);
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class SkillDetail : ISkillDetail
{
	public const int ABILITY_CAPACITY = 3;

	private int _skillId;

	private int <SkillLevel>k__BackingField;

	private bool _isDebuff;

	private SkillCategory <Category>k__BackingField;

	private SkillIconCategory <IconCategory>k__BackingField;

	private List<ISkillAbility> <Abilities>k__BackingField;

	private readonly SkillData <SkillMaster>k__BackingField;

	private string <ActivateEffectName>k__BackingField;

	private string <SkillEffectName>k__BackingField;

	private string <ActivateCueName>k__BackingField;

	private string <MainCueName>k__BackingField;

	[SpecialName]
	public int get_SkillId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0013: Expected I4, but got Obj
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_009a: Expected I4, but got Obj
		object obj = this + 16;
		int num = (int)obj;
		if (num == 0)
		{
			SkillData skillData = <SkillMaster>k__BackingField;
			object obj2 = skillData + 16;
			object obj3 = ((skillData != null) ? obj2 : obj);
			num = (_skillId = (int)obj3);
		}
		return num;
	}

	[SpecialName]
	public int get_SkillLevel()
	{
		return <SkillLevel>k__BackingField;
	}

	[SpecialName]
	private void set_SkillLevel(int value)
	{
		<SkillLevel>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsDebuff()
	{
		return _isDebuff;
	}

	[SpecialName]
	public void set_IsDebuff(bool value)
	{
		_isDebuff = value;
	}

	[SpecialName]
	public SkillCategory get_Category()
	{
		return <Category>k__BackingField;
	}

	[SpecialName]
	public void set_Category(SkillCategory value)
	{
		<Category>k__BackingField = value;
	}

	[SpecialName]
	public SkillIconCategory get_IconCategory()
	{
		return <IconCategory>k__BackingField;
	}

	[SpecialName]
	public void set_IconCategory(SkillIconCategory value)
	{
		<IconCategory>k__BackingField = value;
	}

	[SpecialName]
	public List<ISkillAbility> get_Abilities()
	{
		return <Abilities>k__BackingField;
	}

	[SpecialName]
	private void set_Abilities(List<ISkillAbility> value)
	{
		<Abilities>k__BackingField = value;
	}

	[SpecialName]
	public SkillData get_SkillMaster()
	{
		return <SkillMaster>k__BackingField;
	}

	[SpecialName]
	public string get_ActivateEffectName()
	{
		return <ActivateEffectName>k__BackingField;
	}

	[SpecialName]
	public void set_ActivateEffectName(string value)
	{
		<ActivateEffectName>k__BackingField = value;
	}

	[SpecialName]
	public string get_SkillEffectName()
	{
		return <SkillEffectName>k__BackingField;
	}

	[SpecialName]
	public void set_SkillEffectName(string value)
	{
		<SkillEffectName>k__BackingField = value;
	}

	[SpecialName]
	public string get_ActivateCueName()
	{
		return <ActivateCueName>k__BackingField;
	}

	[SpecialName]
	public void set_ActivateCueName(string value)
	{
		<ActivateCueName>k__BackingField = value;
	}

	[SpecialName]
	public string get_MainCueName()
	{
		return <MainCueName>k__BackingField;
	}

	[SpecialName]
	public void set_MainCueName(string value)
	{
		<MainCueName>k__BackingField = value;
	}

	public SkillDetail(SkillData masterSkill, int skillLevel)
	{
		<MainCueName>k__BackingField = (<ActivateCueName>k__BackingField = string.Empty);
		base..ctor();
		<SkillMaster>k__BackingField = masterSkill;
		<SkillLevel>k__BackingField = skillLevel;
		List<ISkillAbility> list = new List<ISkillAbility>(3);
		<Abilities>k__BackingField = list;
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class NoActivateSkill
{
	private readonly int <SkillId>k__BackingField;

	private readonly byte <ReasonByte>k__BackingField;

	[SpecialName]
	public int get_SkillId()
	{
		return <SkillId>k__BackingField;
	}

	[SpecialName]
	public void set_SkillId(int value)
	{
		<SkillId>k__BackingField = value;
	}

	[SpecialName]
	public NoActivateReason get_Reason()
	{
		return (NoActivateReason)<ReasonByte>k__BackingField;
	}

	[SpecialName]
	public byte get_ReasonByte()
	{
		return <ReasonByte>k__BackingField;
	}

	[SpecialName]
	public void set_ReasonByte(byte value)
	{
		<ReasonByte>k__BackingField = value;
	}

	public NoActivateSkill(int skillId, NoActivateReason reason)
	{
		<SkillId>k__BackingField = skillId;
		<ReasonByte>k__BackingField = (byte)reason;
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface ISkillParamModifier
{
	[SpecialName]
	float get_BaseValue();

	[SpecialName]
	int get_SkillId();

	[SpecialName]
	bool get_IsDebuff();

	float CalcApplyValue();

	float Apply(float value);

	bool Apply(bool value);

	float Apply(float value, float coef);

	bool Update(float deltaTime);

	void AddAbilityTime(float additionalAbilityTime);

	[SpecialName]
	bool get_IsAfterRunAtFullSpeed();

	[SpecialName]
	void set_IsAfterRunAtFullSpeed(bool value);
}

namespace StandaloneSimulator;

public interface ISkillTrigger
{
}

namespace StandaloneSimulator;

public class SkillTriggerBuildInfo
{
	public readonly SkillTriggerOperator op;

	public readonly int valueRh;

	public SkillTriggerBuildInfo(TriggerContext context)
	{
		op = context.Op;
		valueRh = context.ValueRh;
	}
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class SkillTriggerNull : ISkillTrigger
{
	public static SkillTriggerNull Instance;

	[SpecialName]
	public bool get_IsActivated()
	{
		return false;
	}

	public void Update(float deltaTime)
	{
	}

	static SkillTriggerNull()
	{
		SkillTriggerNull instance = new SkillTriggerNull();
		Instance = instance;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Gallop;

namespace StandaloneSimulator;

public class SkillTriggerCreatorSimulate
{
	private const char SEPARATOR_AND = '&';

	private const char SEPARATOR_OR = '@';

	private static bool Parse2Context(string text, out TriggerContext retContext)
	{
		//IL_0030: Expected VT, but got Obj
		retContext = default;
		string[] array = Regex.Split(text, "(==|!=|<=|>=|<|>)");
		Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(TriggerTextIndex));
		string[] names = Enum.GetNames(typeFromHandle);
		int num = array.Length;
		int num2 = names.Length;
		if (num == num2)
		{
			string s = array[2];
			if (int.TryParse(s, out var result))
			{
				string keyword = array[0];
				retContext.Keyword = keyword;
				string text2 = array[1];
				SkillTriggerOperator op = Str2Operator(text2);
				retContext.Op = op;
				retContext.ValueRh = result;
				return true;
			}
		}
		return false;
	}

	private static SkillTriggerOperator Str2Operator(string text)
	{
		SkillTriggerOperator result;
		if (text == "==")
		{
			result = default;
		}
		else
		{
			if (text == "!=")
			{
				return SkillTriggerOperator.NotEqual;
			}
			if (text == ">")
			{
				return SkillTriggerOperator.Greater;
			}
			if (text == ">=")
			{
				return SkillTriggerOperator.GreaterEqual;
			}
			if (text == "<")
			{
				return SkillTriggerOperator.Lesser;
			}
			if (text == "<=")
			{
				return SkillTriggerOperator.LesserEqual;
			}
			result = default;
		}
		return result;
	}

	public static List<SkillTriggerTag> CreateTriggerTagList(int skillId)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterSkillData masterSkillData = instance.<masterSkillData>k__BackingField;
		SkillData skillData = masterSkillData.Get(skillId);
		if (skillData != null)
		{
			string precondition = skillData.Precondition1;
			string condition = skillData.Condition1;
			string precondition2 = skillData.Precondition2;
			string condition2 = skillData.Condition2;
			string precondition3 = skillData.Precondition3;
			string condition3 = skillData.Condition3;
			List<SkillTriggerTag> first = CreateTriggerTagList(precondition);
			List<SkillTriggerTag> second = CreateTriggerTagList(precondition2);
			List<SkillTriggerTag> second2 = CreateTriggerTagList(precondition3);
			List<SkillTriggerTag> second3 = CreateTriggerTagList(condition);
			List<SkillTriggerTag> second4 = CreateTriggerTagList(condition2);
			List<SkillTriggerTag> second5 = CreateTriggerTagList(condition3);
			IEnumerable<SkillTriggerTag> first2 = Enumerable.Union((IEnumerable<SkillTriggerTag>)first, (IEnumerable<SkillTriggerTag>)second);
			IEnumerable<SkillTriggerTag> first3 = Enumerable.Union(first2, (IEnumerable<SkillTriggerTag>)second2);
			IEnumerable<SkillTriggerTag> first4 = Enumerable.Union(first3, (IEnumerable<SkillTriggerTag>)second3);
			IEnumerable<SkillTriggerTag> first5 = Enumerable.Union(first4, (IEnumerable<SkillTriggerTag>)second4);
			IEnumerable<SkillTriggerTag> source = Enumerable.Union(first5, (IEnumerable<SkillTriggerTag>)second5);
			return Enumerable.ToList(source);
		}
		return new List<SkillTriggerTag>();
	}

	private static List<SkillTriggerTag> CreateTriggerTagList(string text)
	{
		bool flag = string.IsNullOrEmpty(text);
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		if (!flag)
		{
			string[] array = text.Split('@', StringSplitOptions.None);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					string text2 = array[num2];
					List<SkillTriggerTag> list2 = CreateTriggerTagListForKeywordSet(text2);
					global::Enumerator<SkillTriggerTag> enumerator = list2.GetEnumerator();
					while (enumerator.MoveNext())
					{
						SkillTriggerTag current = enumerator._current;
						if (!list.Contains(current))
						{
							list.Add(current);
						}
					}
					enumerator.Dispose();
					num2++;
				}
				while (num2 != num);
			}
		}
		return list;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeywordSet(string text)
	{
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('&', StringSplitOptions.None);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					string text2 = array[num2];
					List<SkillTriggerTag> list2 = CreateTriggerTagListForKeyword(text2);
					global::Enumerator<SkillTriggerTag> enumerator = list2.GetEnumerator();
					while (enumerator.MoveNext())
					{
						SkillTriggerTag current = enumerator._current;
						if (current != SkillTriggerTag.Null && !list.Contains(current))
						{
							list.Add(current);
						}
					}
					enumerator.Dispose();
					num2++;
				}
				while (num2 != num);
			}
		}
		return list;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeyword(string text)
	{
		TriggerContext retContext = default;
		retContext.Keyword = null;
		retContext.Op = SkillTriggerOperator.Equal;
		if (Parse2Context(text, out retContext))
		{
			Dictionary<string, TriggerCreateFunc> static_ = global::SkillTriggerBase.static_8;
			string keyword = retContext.Keyword;
			if (static_.TryGetValue(keyword, out var value))
			{
				SkillTriggerBuildInfo skillTriggerBuildInfo = new SkillTriggerBuildInfo(retContext);
				Func<SkillTriggerBuildInfo, List<SkillTriggerTag>> funcGetTagList = value.FuncGetTagList;
				return funcGetTagList(skillTriggerBuildInfo);
			}
		}
		return new List<SkillTriggerTag>();
	}
}

namespace StandaloneSimulator;

public interface IRaceEventRecorder
{
	void AddSkillEvent(float curTime, float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	void UpdateSkillEvent(float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	void FinishSkillEvent(float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	void AddScoreEvent(int horseIndex, int rawScoreId, int addScore, float curTime, float curDistance);

	void AddChallengeMatchPointEvent(int horseIndex, int rawScoreId, int addScore, float curTime, float curDistance);

	void AddCompeteTopEvent(int horseIndex, float curTime, float curDistance);

	void UpdateCompeteTopEvent(int horseIndex, float curTime, float curDistance);

	void AddCompeteFightEvent(int horseIndex, float curTime, float curDistance);

	void UpdateCompeteFightEvent(int horseIndex, float curTime, float curDistance);

	void AddReleaseConservePowerEvent(int horseIndex, float curTime, float curDistance);

	void UpdateReleaseConservePowerEvent(int horseIndex, float curTime, float curDistance);

	void AddStaminaLimitBreakBuffEvent(int horseIndex, float curTime, float curDistance);

	void UpdateStaminaLimitBreakBuffEvent(int horseIndex, float curTime, float curDistance);

	void AddCompeteBeforeSpurtEvent(int horseIndex, float curTime, float curDistance);

	void UpdateCompeteBeforeSpurtEvent(int horseIndex, float curTime, float curDistance);

	void AddStaminaKeepEvent(int horseIndex, float curTime, float curDistance);

	void UpdateStaminaKeepEvent(int horseIndex, float curTime, float curDistance);

	void AddSecureLeadEvent(int horseIndex, float curTime, float curDistance);

	void UpdateSecureLeadEvent(int horseIndex, float curTime, float curDistance);

	void AddPerformanceEvent(int horseIndex, float curTime, float curDistance, int score, SimulateEventStatus eventStatus);

	void AddLastSpurtEvent(int horseIndex, float curTime, float curDistance);

	void AddTemptationEvent(int horseIndex, float curTime, float curDistance);

	void UpdateTemptationEvent(int horseIndex, float curTime, float curDistance);

	void AddBadStartEvent(int horseIndex, float curTime, float curDistance);

	void AddRunAtFullSpeedEvent(int horseIndex, float curTime, float curDistance);
}

namespace StandaloneSimulator;

public interface IRaceRandomGenerator
{
	int GetRandom(int min, int max);

	int GetRandom(int max);

	float GetRandom(float min, float max);

	float GetRandom(float max);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public interface IRaceTimeAccessor
{
	[SpecialName]
	float get_AccumulateTimeSinceStartWithRunUp();

	[SpecialName]
	float get_AccumulateTimeSinceStartWithoutRunUp();

	[SpecialName]
	int get_CurrentFrame();

	[SpecialName]
	float get_ElapsedTime();

	[SpecialName]
	float get_MainDeltaTimeScale();

	[SpecialName]
	float get_SkillCutInElapsedTime();
}

namespace StandaloneSimulator;

public abstract class RaceBorderTimeCalculator
{
	public static extern float CalcBorderTime(int courseDistance, float endAfterPhaseDistance, float baseSpeed, float lastSpurtSpeed);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class RacePhaseCalculator
{
	public const int PHASE_START_SECTION = 4;

	public const int PHASE_MIDDLE_SECTION = 12;

	public const int PHASE_END_SECTION = 4;

	public const int PHASE_LAST_SECTION = 4;

	private float <PhaseStartStartDistance>k__BackingField;

	private float <PhaseMiddleStartDistance>k__BackingField;

	private float <PhaseEndStartDistance>k__BackingField;

	private float <PhaseLastStartDistance>k__BackingField;

	private float _courseOnlyDistance;

	private float _runUpDistance;

	private bool _isInitialized;

	[SpecialName]
	public extern float get_PhaseStartStartDistance();

	[SpecialName]
	private extern void set_PhaseStartStartDistance(float value);

	[SpecialName]
	public extern float get_PhaseMiddleStartDistance();

	[SpecialName]
	private extern void set_PhaseMiddleStartDistance(float value);

	[SpecialName]
	public extern float get_PhaseEndStartDistance();

	[SpecialName]
	private extern void set_PhaseEndStartDistance(float value);

	[SpecialName]
	public extern float get_PhaseLastStartDistance();

	[SpecialName]
	private extern void set_PhaseLastStartDistance(float value);

	private extern float GetCourseDistanceWithRunUp();

	public extern void Init(float courseDistance, float runUpDistance, float sectionDistance);

	public extern HorsePhase GetPhaseByDistance(float distance);

	public extern void GetPhaseDistance(HorsePhase phase, out float startDis, out float endDis);

	public extern RacePhaseCalculator();
}

using System;

namespace StandaloneSimulator;

public class RaceRandom : IRaceRandomGenerator
{
	private Random _random;

	public extern RaceRandom();

	public extern RaceRandom(int seed);

	public extern int GetRandom(int min, int max);

	public extern int GetRandom(int max);

	public extern float GetRandom(float min, float max);

	public extern float GetRandom(float max);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class ChallengeMatchPointData
{
	private int <raw_point_id>k__BackingField;

	private int <num>k__BackingField;

	private int <point>k__BackingField;

	private int <point_bonus>k__BackingField;

	[SpecialName]
	public extern int get_raw_point_id();

	[SpecialName]
	public extern void set_raw_point_id(int value);

	[SpecialName]
	public extern int get_num();

	[SpecialName]
	public extern void set_num(int value);

	[SpecialName]
	public extern int get_point();

	[SpecialName]
	public extern void set_point(int value);

	[SpecialName]
	public extern int get_point_bonus();

	[SpecialName]
	public extern void set_point_bonus(int value);

	[SpecialName]
	public extern int get_RawPoint();

	[SpecialName]
	public extern bool get_HasBonus();

	public extern ChallengeMatchPointData(int raw_point_id);

	public extern ChallengeMatchPointData(int raw_point_id, int num, int point, int bonus);

	public extern void Add(int point);
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class ChallengeMatchHorsePoint
{
	private ChallengeMatchPointData[] <challenge_match_point_array>k__BackingField;

	[SpecialName]
	public extern ChallengeMatchPointData[] get_challenge_match_point_array();

	[SpecialName]
	public extern void set_challenge_match_point_array(ChallengeMatchPointData[] value);

	public extern ChallengeMatchHorsePoint();
}

using System.Runtime.CompilerServices;
using Gallop;

namespace StandaloneSimulator;

public class ScoreBonusData
{
	private int <score_bonus_id>k__BackingField;

	private int <bonus_score>k__BackingField;

	[SpecialName]
	public extern int get_score_bonus_id();

	[SpecialName]
	public extern void set_score_bonus_id(int value);

	[SpecialName]
	public extern int get_bonus_score();

	[SpecialName]
	public extern void set_bonus_score(int value);

	[SpecialName]
	public extern string get_BonusName();

	public extern ScoreBonusData(TeamStadiumBonusData response);

	public extern ScoreBonusData(ScoreBonusData from);

	public extern ScoreBonusData(int score_bonus_id, int bonus_score);
}

using System.Runtime.CompilerServices;
using Gallop;

namespace StandaloneSimulator;

public class ScoreData
{
	private int <raw_score_id>k__BackingField;

	private int <num>k__BackingField;

	private int <score>k__BackingField;

	private int <bonus_num>k__BackingField;

	private ScoreBonusData[] <bonus_array>k__BackingField;

	[SpecialName]
	public extern int get_raw_score_id();

	[SpecialName]
	public extern void set_raw_score_id(int value);

	[SpecialName]
	public extern int get_num();

	[SpecialName]
	public extern void set_num(int value);

	[SpecialName]
	public extern int get_score();

	[SpecialName]
	public extern void set_score(int value);

	[SpecialName]
	public extern int get_bonus_num();

	[SpecialName]
	public extern void set_bonus_num(int value);

	[SpecialName]
	public extern ScoreBonusData[] get_bonus_array();

	[SpecialName]
	public extern void set_bonus_array(ScoreBonusData[] value);

	public extern ScoreData(TeamStadiumScoreData score);

	private extern ScoreData(int raw_score_id, int num, int score, TeamStadiumBonusData[] bonus_array);

	public extern ScoreData(int raw_score_id);

	public extern ScoreData(int raw_score_id, int num, int score, ScoreBonusData[] bonus_array);

	public extern void Add(int score);

	public extern void AddArray(ScoreBonusData bonusData);

	public extern int ApplyBonus(int rawScore);

	private extern int SumAllBonus();
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class HorseScore
{
	private ScoreData[] <score_array>k__BackingField;

	[SpecialName]
	public extern ScoreData[] get_score_array();

	[SpecialName]
	public extern void set_score_array(ScoreData[] value);

	public extern HorseScore();
}

using System.Runtime.CompilerServices;

namespace StandaloneSimulator;

public class TeamResult
{
	private int <team_id>k__BackingField;

	private int <team_score_num>k__BackingField;

	private ScoreData[] <team_score_array>k__BackingField;

	private int <team_total_score>k__BackingField;

	[SpecialName]
	public extern int get_team_id();

	[SpecialName]
	public extern void set_team_id(int value);

	[SpecialName]
	public extern int get_team_score_num();

	[SpecialName]
	public extern void set_team_score_num(int value);

	[SpecialName]
	public extern ScoreData[] get_team_score_array();

	[SpecialName]
	public extern void set_team_score_array(ScoreData[] value);

	[SpecialName]
	public extern int get_team_total_score();

	[SpecialName]
	public extern void set_team_total_score(int value);

	public extern TeamResult();
}

using System.Collections.Generic;
using System.Text;
using Gallop;

namespace StandaloneSimulator;

public abstract class RaceUtil
{
	private const float BASHIN_INT2FLOAT_ACCURACY = 10000f;

	public const int DISTANCE_TYPE_LONG_THRESHOLD = 2401;

	public const int DISTANCE_TYPE_MIDDLE_THRESHOLD = 1801;

	public const int DISTANCE_TYPE_MILE_THRESHOLD = 1401;

	public const float DIFFTIME_TO_LENGTH = 15f;

	public const float FINISHTIME_INT2FLOAT_ACCURACY = 0.0001f;

	private const int FINISHTIME_ACCURACY = 10;

	public const float SUPPORT_CARD_BONUS_INT2FLOAT_ACCURACY = 0.0001f;

	public const int FINISH_ORDER_NULL = -1;

	public const float FINISH_TIME_NULL = -1f;

	public const float FINISH_DIFF_TIME_NULL = 0f;

	public const int CUR_ORDER_DEFAULT = 0;

	public const float MAX_SPEED = 30f;

	public const float LANE_MOVE_SPEED_MAX = 0.6f;

	public const float LANE_MOVE_SPEED_MIN = 0f;

	private const float DECL_PERSEC_OVERRUN = 4f;

	public static extern float Distance2BashinFloat(float distance);

	public static extern int BashinFloat2Int(float bashin);

	public static extern CourseDistanceType CalcDistanceType(int distance);

	public static extern HorseLength GetHorseLength(float diffDistance);

	public static extern float DiffTime2Distance(float diffTime);

	public static extern HorseLength GetHorseLengthByDiffTime(float diffTime);

	public static extern float FinishTimeInt2Float(int value);

	public static extern int FinishTimeFloat2Int(float value);

	public static extern int HorseIndex2FrameOrder(int horseIndex);

	public static extern int FrameOrder2HorseIndex(int frameOrder);

	public static extern bool IsFinalCorner(float remainDistance, int cornerNo);

	public static extern bool GetCornerDistance(CourseParam courseParam, out float startDistance, out float endDistance);

	public static extern bool GetSlopeDistance(CourseParam courseParam, out float startDistance, out float endDistance);

	public static extern float CalcWorldPosXFromLane(float laneDistance);

	public static extern Rotation GetCourseRotationCategory(Rotation rotation);

	public static extern float SupportCardBonusInt2Float(int value);

	public static extern bool GetStraightParam(int[] courseParamValues, bool isExistLastStraightEvent, out bool isStart, out StraightFrontType frontType, out bool isLast);

	public static extern float CalcMaxSpeedBlock(AroundHorse blockHorse);

	public static extern float CalcDeclPerSec(HorsePhase phase, float hp, bool isFinished, bool isPaseDown, RaceParamDefine paramDefine);

	public static extern LaneType CalcLane(float laneDistance);

	public static extern float CalcLaneMoveSpeedBeforeFirstMoveLanePoint(IHorseRaceInfo horse, float speed);

	public static extern float CalcMoveLaneAccelPerSec(RaceParamDefine paramDefine);

	public static extern SkillCategory GetSkillCategory(SkillAbilityType abilityType);

	public static extern bool IsSkillTargetOwnHorse(SkillTargetType skillTargetType);

	public static extern SkillIconCategory GetSkillIconCategory(SkillAbilityType abilityType);

	public static extern bool IsSkillDemerit(SkillAbilityType abilityType, float abilityValue);

	private static extern bool IsSkillModifierDemerit(SkillModifierParam skillModifierParamType, float value);

	public static extern bool IsDebuff(SkillModifierParam skillModifierParamType, float value);

	public static extern bool IsDebuff(SkillAbilityType abilityType, float abilityValue);

	public static extern float GetBlockAllContinueTime(float blockFrontTime, float blockSideTime);

	public static extern int GetIntThresholdByPer(int total, int per);

	public static extern int Distance2Furlong(float distance);

	public static extern bool IsBasisDistance(int distance);

	public static extern bool UpdateTimer(ref float timeRemain, float deltaTime);

	public static extern List<> CalcCornerList(CourseParam[] courseParamArray, int courseDistance);

	public static extern List<> CalcSlopeList(CourseParam[] slopeEventArray);

	public static extern List<> CalcStraightList(CourseParam[] straightEventArray, bool isExistLastStraightEvent);

	public static extern float BashinServerVal2ClientVal(float bashin);

	public static extern void Int64ToBytesAddOffset(long val, ref byte[] retBytes, ref int retOffset);

	public static extern void BytesToInt16AddOffset(byte[] bytes, ref short retVal, ref int retOffset);

	public static extern short BytesToInt16AddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToUInt16AddOffset(byte[] bytes, ref ushort retVal, ref int retOffset);

	public static extern ushort BytesToUInt16AddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToInt32AddOffset(byte[] bytes, ref int retVal, ref int retOffset);

	public static extern int BytesToInt32AddOffset(byte[] bytes, ref int retOffset);

	public static extern int BytesToInt64AddOffsetCastInt32(byte[] bytes, ref int retOffset);

	public static extern void BytesToUInt32AddOffset(byte[] bytes, ref uint retVal, ref int retOffset);

	public static extern void BytesToInt64AddOffsetCastInt32(byte[] bytes, ref int retVal, ref int retOffset);

	public static extern void BytesToUInt64AddOffsetCastInt32(byte[] bytes, ref uint retVal, ref int retOffset);

	public static extern void BytesToInt64AddOffset(byte[] bytes, ref long retVal, ref int retOffset);

	public static extern void BytesToFloatAddOffset(byte[] bytes, ref float retVal, ref int retOffset);

	public static extern float BytesToFloatAddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToByteAddOffset(byte[] bytes, ref byte retVal, ref int retOffset);

	public static extern byte BytesToByteAddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToSByteAddOffset(byte[] bytes, ref sbyte retVal, ref int retOffset);

	public static extern sbyte BytesToSByteAddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToInt32ArrayAddOffset(byte[] bytes, ref int[] retVals, ref int retOffset);

	public static extern void BytesToStringAddOffset(byte[] bytes, ref string retVal, ref int retOffset, Encoding encode);

	public static extern void Int32ToBytesAddOffset(int val, ref byte[] retBytes, ref int retOffset);

	public static extern void UInt32ToBytesAddOffset(uint val, ref byte[] retBytes, ref int retOffset);

	public static extern void UInt16ToBytesAddOffset(ushort val, ref byte[] retBytes, ref int retOffset);

	public static extern void FloatToBytesAddOffset(float val, ref byte[] retBytes, ref int retOffset);

	public static extern void Int32ArrayToBytesAddOffset(int[] vals, ref byte[] retBytes, ref int retOffset);

	public static extern void StringToBytesAddOffset(string val, ref byte[] retBytes, ref int retOffset, Encoding encode);

	public static extern void ByteToBytesAddOffset(byte val, ref byte[] retBytes, ref int retOffset);

	public static extern void BytesToBytesAddOffset(byte[] valFrom, ref byte[] retBytes, ref int retOffset);
}

using System.Numerics;

namespace StandaloneSimulator;

public abstract class RaceUtilMath
{
	public static readonly Vector2 VECTOR2_ZERO;

	public static readonly Vector3 VECTOR3_ZERO;

	public static readonly Vector4 VECTOR4_ZERO;

	public static readonly Vector2 VECTOR2_ONE;

	public static readonly Vector2 VECTOR2_HALF;

	public static readonly Vector3 VECTOR3_ONE;

	public static readonly Vector4 VECTOR4_ONE;

	public static readonly Vector2 VECTOR2_UP;

	public static readonly Vector3 VECTOR3_UP;

	public static readonly Vector3 VECTOR3_DOWN;

	public static readonly Vector3 VECTOR3_FORWARD;

	public static readonly Vector3 VECTOR3_RIGHT;

	public static readonly Vector3 VECTOR3_BACK;

	public static readonly Quaternion QUATERNION_IDENTITY;

	public const float EPSILON = 1E-06f;

	private const float MasterFloatAccuracy = 10000f;

	private const float MasterInt2FloatAccuracy = 0.0001f;

	public static extern T Clamp<T>(T value, T min, T max);

	public static extern T Max<T>(T value, T min);

	public static extern bool Approximately(float a, float b);

	public static extern int FloorToInt(float val);

	public static extern int MasterFloat2Int(float value);

	public static extern float MasterInt2Float(int value);

	static extern RaceUtilMath();
}

