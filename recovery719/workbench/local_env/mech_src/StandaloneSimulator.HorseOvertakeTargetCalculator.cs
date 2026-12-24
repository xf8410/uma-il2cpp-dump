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
		//IL_0482: Expected I, but got Obj
		//IL_049c: Expected I, but got Obj
		//IL_01a3: Expected Obj, but got I
		//IL_01ba: Expected Obj, but got I
		//IL_01f7: Expected I, but got Obj
		//IL_01ff: Expected Obj, but got I
		//IL_020f: Expected Obj, but got I
		//IL_0505: Expected Obj, but got I
		//IL_023c: Expected Obj, but got I
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_04d1: Expected Obj, but got I
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected Obj, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Expected Obj, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_02fe: Expected Obj, but got I
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected Obj, but got Unknown
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected Obj, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected Obj, but got Unknown
		//IL_036f: Expected Obj, but got I
		//IL_0410: Expected Obj, but got I
		//IL_0420: Expected Obj, but got I
		//IL_0430: Expected Obj, but got I
		IHorseRaceAI ownerAI = _ownerAI;
		int num = 0;
		nint num2;
		nint num3;
		nint num4;
		nint num5;
		nint num6;
		nint num7;
		while (true)
		{
			int visibleHorseCount = ownerAI.get_VisibleHorseCount();
			bool flag = num >= visibleHorseCount;
			num2 = 0;
			num3 = 0;
			num4 = (nint)typeof(Predicate<AroundHorse>);
			num5 = 0;
			num6 = 0;
			num7 = (nint)typeof(IHorseRaceAI);
			if (flag)
			{
				break;
			}
			IHorseRaceAI ownerAI2 = _ownerAI;
			AroundHorse[] visibleHorses = ownerAI2.get_VisibleHorses();
			AroundHorse aroundHorse = visibleHorses[num];
			if (CheckOvertakeTarget(aroundHorse))
			{
				List<AroundHorse> list = <OverTakeHorseList>k__BackingField;
				if (!list.Contains(aroundHorse))
				{
					List<AroundHorse> list2 = <OverTakeHorseList>k__BackingField;
					int version = list2._version;
					AroundHorse[] items = list2._items;
					int version2 = version + 1;
					list2._version = version2;
					int size = list2._size;
					int num8 = items.Length;
					if (size < num8)
					{
						int size2 = size + 1;
						list2._size = size2;
						items[size] = aroundHorse;
					}
					else
					{
						list2.AddWithResize(aroundHorse);
					}
				}
			}
			ownerAI = _ownerAI;
			num++;
		}
		object obj = num4;
		List<AroundHorse> list3 = <OverTakeHorseList>k__BackingField;
		object obj2 = null;
		object obj3 = num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @5D0DB54");
		int num9 = (int)num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @5980440");
		IHorseRaceAI ownerAI3 = _ownerAI;
		nint num10 = (nint)ownerAI3;
		object obj4 = num7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ X8_v4 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj5 = 0;
		if (obj5 == null)
		{
			goto IL_028b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ X8_v4 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj6 = 0;
		object obj7 = obj6 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v456 @ X10_v10-8]");
			object obj8 = 0;
			if (obj8 == obj4)
			{
				break;
			}
			obj5--;
			obj7 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_028b;
		}
		object obj9 = obj7;
		object obj10 = obj9 + 16;
		object obj11 = obj10 << 4;
		object obj12 = num10 + obj11;
		object obj13 = obj12 + 312;
		goto IL_04ed;
		IL_028b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num9 = 16;
		goto IL_04ed;
		IL_04ed:
		object obj14 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v481 @ X0_v7+8]");
		object obj15 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v235 @ X8_v6 (should have been resolved before IL gen)");
		object obj16 = default;
		if (obj16 == null)
		{
			return;
		}
		List<AroundHorse> list4 = <OverTakeHorseList>k__BackingField;
		object obj17 = num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @597F07C");
		object obj19 = default;
		object obj18 = obj19 & 1;
		if (obj18 == null)
		{
			List<AroundHorse> list5 = <OverTakeHorseList>k__BackingField;
			int version3 = list5._version;
			AroundHorse[] items2 = list5._items;
			object obj20 = num5;
			int version4 = version3 + 1;
			list5._version = version4;
			int size3 = list5._size;
			int num11 = items2.Length;
			if (size3 < num11)
			{
				int size4 = size3 + 1;
				list5._size = size4;
				items2[size3] = (AroundHorse)obj16;
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ X9_v5+20]");
			object obj21 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ X8_v9+C0]");
			object obj22 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v573 @ X8_v10+70]");
			object obj23 = 0;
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

