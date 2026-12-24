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
		nint num = 0;
		nint num2 = 0;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			Func<CourseParam, bool> func2 = (CourseParam e) =>
			{
				CourseParamType paramType = e._paramType;
				return paramType == CourseParamType.Corner;
			};
			nint num3 = 0;
			<>c.static_10 = func2;
			func = (Func<, >)(object)func2;
		}
		IEnumerable<CourseParam> source2 = Enumerable.Where(source, func);
		object obj = Enumerable.ToArray(source2);
		<CourseEventCorner>k__BackingField = (CourseParam[])obj;
		IEnumerable<CourseParam> source3 = (IEnumerable<CourseParam>)<CourseEventList>k__BackingField;
		Func<, > func3 = <>c.static_18;
		if (func3 == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			Func<CourseParam, bool> func4 = (CourseParam e) =>
			{
				//IL_0020: Expected Obj, but got I4
				CourseParamType paramType = e._paramType;
				object obj4 = paramType - 2;
				return obj4 == null;
			};
			nint num4 = 0;
			<>c.static_18 = func4;
			func3 = (Func<, >)(object)func4;
		}
		IEnumerable<CourseParam> source4 = Enumerable.Where(source3, func3);
		object obj2 = Enumerable.ToArray(source4);
		<CourseEventStraight>k__BackingField = (CourseParam[])obj2;
		IEnumerable<CourseParam> source5 = (IEnumerable<CourseParam>)<CourseEventList>k__BackingField;
		Func<, > func5 = <>c.static_20;
		if (func5 == null)
		{
			object CS$<>8__locals2 = <>c.<>9;
			Func<CourseParam, bool> func6 = (CourseParam e) =>
			{
				//IL_0020: Expected Obj, but got I4
				CourseParamType paramType = e._paramType;
				object obj4 = paramType - 11;
				return obj4 == null;
			};
			nint num5 = 0;
			<>c.static_20 = func6;
			func5 = (Func<, >)(object)func6;
		}
		IEnumerable<CourseParam> source6 = Enumerable.Where(source5, func5);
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
			int[] values = courseParam._values;
			int num3 = values.Length;
			if (num3 >= 3)
			{
				int num4 = values[2];
				if (num4 == 1)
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
		//IL_000f: Expected VT, but got I4
		//IL_0094: Expected F4, but got I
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
		//IL_00f3: Expected VT, but got Obj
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

