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
		//IL_0916: Invalid comparison between I4 and F4
		//IL_0942: Expected I4, but got F4
		//IL_0615: Invalid comparison between F4 and I4
		//IL_06d6: Invalid comparison between F4 and I4
		//IL_06f4: Expected Obj, but got I4
		//IL_0765: Invalid comparison between F4 and I4
		//IL_0783: Expected Obj, but got I4
		//IL_0675: Expected I4, but got F4
		//IL_0da4: Invalid comparison between F4 and I4
		//IL_0b2e: Invalid comparison between F4 and I4
		//IL_0b4c: Expected Obj, but got I4
		//IL_0883: Expected F4, but got I4
		IHorseRaceAI ownerAI = _ownerAI;
		List<float> overtakeLaneCandidate4;
		float[] items3;
		int size7;
		int num12;
		float num13;
		if (ownerAI.IsOverTakeOrCoolDown())
		{
			List<float> overtakeLaneCandidate = _overtakeLaneCandidate;
			int version = overtakeLaneCandidate._version;
			int version2 = version + 1;
			overtakeLaneCandidate._size = 0;
			overtakeLaneCandidate._version = version2;
			IHorseRaceAI ownerAI2 = _ownerAI;
			List<AroundHorse> overTakeHorse = ownerAI2.GetOverTakeHorse();
			int size = overTakeHorse._size;
			int num2;
			if (size >= 1)
			{
				float num = -0.05555556f;
				num2 = 2139095039;
				int num3 = 0;
				float num4 = default;
				int size6;
				do
				{
					AroundHorse aroundHorse = overTakeHorse.get_Item(num3);
					IHorseRaceInfo horseRaceInfo = aroundHorse.info;
					float distance = horseRaceInfo.GetDistance();
					if ((float)num2 > num4)
					{
						IHorseRaceInfo info = aroundHorse.info;
						float distance2 = info.GetDistance();
						num2 = (int)num4;
					}
					IHorseRaceInfo horseRaceInfo2 = horseRaceInfo;
					do
					{
						horseRaceInfo2 = CalcInHorse(horseRaceInfo2, 1f / 9f);
					}
					while (horseRaceInfo2 != null);
					float laneDistance = horseRaceInfo2.GetLaneDistance();
					IHorseRaceInfo horseRaceInfo3;
					bool flag2;
					do
					{
						horseRaceInfo3 = CalcOutHorse(horseRaceInfo, 1f / 9f);
						bool flag = horseRaceInfo3 == null;
						flag2 = !flag;
						horseRaceInfo = horseRaceInfo3;
					}
					while (flag2);
					float laneDistance2 = horseRaceInfo3.GetLaneDistance();
					IHorseRaceInfo ownerHorse = _ownerHorse;
					float num5 = 1f / 9f + num;
					float laneDistanceMin = ownerHorse.get_LaneDistanceMin();
					bool flag3 = num5 < 1f / 9f;
					num4 = 1f / 9f;
					if (!flag3)
					{
						IHorseRaceAI ownerAI3 = _ownerAI;
						AroundHorse[] visibleHorses = ownerAI3.get_VisibleHorses();
						num4 = get_OwnerDistance();
						float distance3 = horseRaceInfo2.GetDistance();
						float distanceMax = num4 + 0.5f;
						float laneDistanceMin2 = num5 + -0.04444445f;
						float laneDistanceMax = num5 + 0.04444445f;
						bool flag4 = CheckHorseExist(visibleHorses, num4, distanceMax, laneDistanceMin2, laneDistanceMax);
						bool flag5 = !flag4;
						bool flag6 = !flag5;
						num = -0.05555556f;
						if (!flag6)
						{
							List<float> overtakeLaneCandidate2 = _overtakeLaneCandidate;
							int version3 = overtakeLaneCandidate2._version;
							float[] items = overtakeLaneCandidate2._items;
							int version4 = version3 + 1;
							overtakeLaneCandidate2._version = version4;
							int size2 = overtakeLaneCandidate2._size;
							int num6 = items.Length;
							if (size2 < num6)
							{
								int size3 = size2 + 1;
								overtakeLaneCandidate2._size = size3;
								items[size2] = num5;
								num = -0.05555556f;
							}
							else
							{
								overtakeLaneCandidate2.AddWithResize(num5);
								num4 = num5;
								num = -0.05555556f;
							}
						}
					}
					IHorseRaceInfo ownerHorse2 = _ownerHorse;
					float num7 = 1f / 9f + 0.05555556f;
					float laneDistanceMax2 = ownerHorse2.get_LaneDistanceMax();
					bool flag7 = num7 < num4;
					bool flag8 = !flag7;
					float num8 = num7 - num4;
					bool flag9 = num8 == 0f;
					bool flag10 = !flag9;
					object obj = flag8 & flag10;
					if (obj == null)
					{
						IHorseRaceAI ownerAI4 = _ownerAI;
						AroundHorse[] visibleHorses2 = ownerAI4.get_VisibleHorses();
						num4 = get_OwnerDistance();
						float distance4 = horseRaceInfo.GetDistance();
						float distanceMax2 = num4 + 0.5f;
						float laneDistanceMin3 = num7 + -0.04444445f;
						float laneDistanceMax3 = num7 + 0.04444445f;
						if (!CheckHorseExist(visibleHorses2, num4, distanceMax2, laneDistanceMin3, laneDistanceMax3))
						{
							List<float> overtakeLaneCandidate3 = _overtakeLaneCandidate;
							int version5 = overtakeLaneCandidate3._version;
							float[] items2 = overtakeLaneCandidate3._items;
							int version6 = version5 + 1;
							overtakeLaneCandidate3._version = version6;
							int size4 = overtakeLaneCandidate3._size;
							int num9 = items2.Length;
							if (size4 < num9)
							{
								int size5 = size4 + 1;
								overtakeLaneCandidate3._size = size5;
								items2[size4] = num7;
							}
							else
							{
								overtakeLaneCandidate3.AddWithResize(num7);
								num4 = num7;
							}
						}
					}
					size6 = overTakeHorse._size;
					num3++;
				}
				while (num3 < size6);
			}
			else
			{
				num2 = 2139095039;
			}
			HorsePhase ownerPhase = get_OwnerPhase();
			if (ownerPhase <= HorsePhase.MiddleRun)
			{
				IHorseRaceAI ownerAI5 = _ownerAI;
				if (ownerAI5.get_IsEnableInMove())
				{
					float ownerLane = get_OwnerLane();
					if (ownerLane > 1f / 18f)
					{
						IHorseRaceAI ownerAI6 = _ownerAI;
						AroundHorse[] visibleHorses3 = ownerAI6.get_VisibleHorses();
						float ownerDistance = get_OwnerDistance();
						float ownerLane2 = get_OwnerLane();
						float ownerLane3 = get_OwnerLane();
						float num10 = ownerLane2 + -0.04444445f;
						float num11 = ownerLane3 + 0.04444445f;
						float distanceMax3 = (float)num2 + 3f;
						float laneDistanceMin4 = num10 + -1f / 18f;
						float laneDistanceMax4 = num11 + -1f / 18f;
						if (CheckHorseExist(visibleHorses3, ownerDistance, distanceMax3, laneDistanceMin4, laneDistanceMax4))
						{
							goto IL_0564;
						}
						overtakeLaneCandidate4 = _overtakeLaneCandidate;
						float ownerLane4 = get_OwnerLane();
						int version7 = overtakeLaneCandidate4._version;
						items3 = overtakeLaneCandidate4._items;
						int version8 = version7 + 1;
						overtakeLaneCandidate4._version = version8;
						size7 = overtakeLaneCandidate4._size;
						num12 = items3.Length;
						num13 = ownerLane4 + -1f / 18f;
						goto IL_0df3;
					}
				}
			}
			IHorseRaceAI ownerAI7 = _ownerAI;
			AroundHorse[] visibleHorses4 = ownerAI7.get_VisibleHorses();
			float ownerDistance2 = get_OwnerDistance();
			float ownerLane5 = get_OwnerLane();
			float ownerLane6 = get_OwnerLane();
			float distanceMax4 = (float)num2 + 3f;
			float laneDistanceMin5 = ownerLane5 + -0.04444445f;
			float laneDistanceMax5 = ownerLane6 + 0.04444445f;
			if (CheckHorseExist(visibleHorses4, ownerDistance2, distanceMax4, laneDistanceMin5, laneDistanceMax5))
			{
				goto IL_0564;
			}
			overtakeLaneCandidate4 = _overtakeLaneCandidate;
			num13 = get_OwnerLane();
			int version9 = overtakeLaneCandidate4._version;
			items3 = overtakeLaneCandidate4._items;
			int version10 = version9 + 1;
			overtakeLaneCandidate4._version = version10;
			size7 = overtakeLaneCandidate4._size;
			num12 = items3.Length;
			goto IL_0df3;
		}
		return get_OwnerLane();
		IL_0df3:
		if (size7 < num12)
		{
			int size8 = size7 + 1;
			overtakeLaneCandidate4._size = size8;
			items3[size7] = num13;
		}
		else
		{
			overtakeLaneCandidate4.AddWithResize(num13);
		}
		goto IL_0564;
		IL_0564:
		float ownerLane7 = get_OwnerLane();
		List<float> overtakeLaneCandidate5 = _overtakeLaneCandidate;
		int num14 = 2139095039;
		float num15 = ownerLane7;
		int num16 = 0;
		while (true)
		{
			int size9 = overtakeLaneCandidate5._size;
			if (num16 >= size9)
			{
				break;
			}
			float num17 = overtakeLaneCandidate5.get_Item(num16);
			float num18 = ownerLane7 - num17;
			float num19 = CalcLaneGapCoefByPhase(num18);
			float num20 = CalcLaneGapCoefBySkill(num18);
			float num21 = num18 * num19;
			float value = num21 * num20;
			float num22 = System.Math.Abs(value);
			if (num22 < (float)num14)
			{
				bool flag11 = CheckEnableMoveLane(num17);
				bool flag12 = !flag11;
				if (!flag12)
				{
					num14 = (int)num22;
				}
				if (!flag12)
				{
					num15 = num17;
				}
			}
			overtakeLaneCandidate5 = _overtakeLaneCandidate;
			num16++;
		}
		IHorseTargetLaneCalculator ownerLaneCalc = _ownerLaneCalc;
		if (ownerLaneCalc.get_IsUseExtraMove())
		{
			float ownerLane8 = get_OwnerLane();
			bool flag13 = ownerLane8 < num15;
			bool flag14 = !flag13;
			float num23 = ownerLane8 - num15;
			bool flag15 = num23 == 0f;
			bool flag16 = !flag15;
			object obj2 = flag14 & flag16;
			if (obj2 == null)
			{
				IHorseTargetLaneCalculator ownerLaneCalc2 = _ownerLaneCalc;
				float extraMoveLane = ownerLaneCalc2.get_ExtraMoveLane();
				if (num15 < ownerLane8)
				{
					IHorseTargetLaneCalculator ownerLaneCalc3 = _ownerLaneCalc;
					float extraMoveLane2 = ownerLaneCalc3.get_ExtraMoveLane();
					if (CheckEnableMoveLane(ownerLane8))
					{
						IHorseTargetLaneCalculator ownerLaneCalc4 = _ownerLaneCalc;
						return ownerLaneCalc4.get_ExtraMoveLane();
					}
				}
			}
		}
		else
		{
			IHorseTargetLaneCalculator ownerLaneCalc5 = _ownerLaneCalc;
			if (ownerLaneCalc5.IsTargetLaneFixed())
			{
				float ownerLane9 = get_OwnerLane();
				bool flag17 = ownerLane9 < num15;
				bool flag18 = !flag17;
				float num24 = ownerLane9 - num15;
				bool flag19 = num24 == 0f;
				bool flag20 = !flag19;
				object obj3 = flag18 & flag20;
				if (obj3 == null)
				{
					IHorseRaceInfo ownerHorse3 = _ownerHorse;
					float num25 = ownerHorse3.ApplyModifier(SkillModifierParam.TargetLane, 0f);
					if (num15 < 0f)
					{
						if (CheckEnableMoveLane(0f))
						{
							return 0f;
						}
						return num15;
					}
				}
			}
		}
		return num15;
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
		//IL_0491: Expected Obj, but got I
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
		//IL_04ed: Expected Obj, but got I
		//IL_0549: Expected Obj, but got I
		//IL_02b0: Expected I, but got Obj
		//IL_02c0: Expected Obj, but got I
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		//IL_0358: Expected I, but got Obj
		//IL_0368: Expected Obj, but got I
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		//IL_0619: Expected Obj, but got I
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Expected Obj, but got Unknown
		//IL_02ed: Expected Obj, but got I
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Expected Obj, but got Unknown
		//IL_0395: Expected Obj, but got I
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected Obj, but got Unknown
		//IL_05a5: Expected Obj, but got I
		//IL_05d7: Expected Obj, but got I
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Expected Obj, but got Unknown
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected Obj, but got Unknown
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Expected Obj, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected Obj, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected Obj, but got Unknown
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Expected Obj, but got Unknown
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Expected Obj, but got Unknown
		float laneDistanceMin = Gallop.RaceInfo.get_LaneDistanceMin();
		if (laneDistanceMin > lane)
		{
			goto IL_044e;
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
		goto IL_04b3;
		IL_044e:
		return false;
		IL_0281:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num2 = 22;
		goto IL_056b;
		IL_056b:
		IHorseRaceAI ownerAI;
		object obj7;
		nint num4;
		if (ownerAI.get_IsEnableOutMove())
		{
			IHorseRaceAI ownerAI2 = _ownerAI;
			nint num3 = (nint)ownerAI2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v18 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj5 = 0;
			if (obj5 == null)
			{
				goto IL_03e4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v18 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj6 = 0;
			obj7 = obj6 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ X10_v9-8]");
				object obj8 = 0;
				bool flag = obj8 == typeof(IHorseRaceAI);
				num4 = num3;
				if (flag)
				{
					break;
				}
				obj5--;
				obj7 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_03e4;
			}
			goto IL_03fc;
		}
		goto IL_044e;
		IL_0601:
		object obj10 = default;
		object obj9 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v610 @ X0_v12+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v162 @ X8_v10 (should have been resolved before IL gen)");
		object obj13 = default;
		object obj12 = obj13 & 1;
		if (obj12 != null)
		{
			goto IL_0440;
		}
		goto IL_044e;
		IL_00a8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 131;
		goto IL_04b3;
		IL_04b3:
		float laneDistanceMax = ownerHorse.get_LaneDistanceMax();
		if (laneDistanceMin < lane)
		{
			goto IL_044e;
		}
		float ownerLane = get_OwnerLane();
		float num5 = lane - ownerLane;
		IHorseRaceAI ownerAI3;
		if (num5 < 0f)
		{
			ownerAI3 = _ownerAI;
			nint num6 = (nint)ownerAI3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ X8_v20 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj14 = 0;
			if (obj14 == null)
			{
				goto IL_01a6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ X8_v20 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj15 = 0;
			object obj16 = obj15 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X10_v29-8]");
				object obj17 = 0;
				if (obj17 == typeof(IHorseRaceAI))
				{
					break;
				}
				obj14--;
				obj16 += 16;
				if ((nint)obj14 != 1)
				{
					continue;
				}
				goto IL_01a6;
			}
			goto IL_050f;
		}
		if (!(num5 > 0f))
		{
			goto IL_0440;
		}
		ownerAI = _ownerAI;
		nint num7 = (nint)ownerAI;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ X8_v15 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj18 = 0;
		if (obj18 == null)
		{
			goto IL_0281;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ X8_v15 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj19 = 0;
		object obj20 = obj19 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v461 @ X10_v19-8]");
			object obj21 = 0;
			if (obj21 == typeof(IHorseRaceAI))
			{
				break;
			}
			obj18--;
			obj20 += 16;
			if ((nint)obj18 != 1)
			{
				continue;
			}
			goto IL_0281;
		}
		goto IL_056b;
		IL_03e4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 28;
		goto IL_0601;
		IL_03fc:
		object obj22 = obj7;
		object obj23 = obj22 + 28;
		object obj24 = obj23 << 4;
		object obj25 = num4 + obj24;
		obj10 = obj25 + 312;
		goto IL_0601;
		IL_01a6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 21;
		goto IL_050f;
		IL_050f:
		if (ownerAI3.get_IsEnableInMove())
		{
			IHorseRaceAI ownerAI2 = _ownerAI;
			num4 = (nint)ownerAI2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v602 @ X8_v12 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
			object obj26 = 0;
			if (obj26 == null)
			{
				goto IL_03e4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v602 @ X8_v12 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
			object obj27 = 0;
			obj7 = obj27 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v579 @ X10_v9-8]");
				object obj28 = 0;
				if (obj28 == typeof(IHorseRaceAI))
				{
					break;
				}
				obj26--;
				obj7 += 16;
				if ((nint)obj26 != 1)
				{
					continue;
				}
				goto IL_03e4;
			}
			goto IL_03fc;
		}
		goto IL_044e;
		IL_0440:
		return true;
	}

	private static bool CheckHorseExist(AroundHorse[] horses, float distanceMin, float distanceMax, float laneDistanceMin, float laneDistanceMax)
	{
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
					IHorseRaceInfo info = aroundHorse.info;
					float distance = info.GetDistance();
					float laneDistance = info.GetLaneDistance();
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
		//IL_007a: Invalid comparison between F4 and I4
		//IL_00c5: Invalid comparison between F4 and I4
		IHorseRaceInfo result;
		if (horse != null)
		{
			float laneDistance = horse.GetLaneDistance();
			AroundHorse[] aroundHorses = horse.GetAroundHorses();
			int num = aroundHorses.Length;
			if (num >= 1)
			{
				float num2 = laneGap;
				int num3 = 0;
				result = null;
				int num4;
				do
				{
					AroundHorse aroundHorse = aroundHorses[num3];
					float distanceGap = aroundHorse.distanceGap;
					if (!(distanceGap < 0f) && !((double)distanceGap > 3.0))
					{
						float laneGap2 = aroundHorse.laneGap;
						if (laneGap2 < 0f)
						{
							float laneGapAbs = aroundHorse.laneGapAbs;
							if (laneGapAbs < laneGap)
							{
								IHorseRaceInfo info = aroundHorse.info;
								float laneDistance2 = info.GetLaneDistance();
								if (num2 > laneGapAbs)
								{
									IHorseRaceInfo info2 = aroundHorse.info;
									float laneDistance3 = info2.GetLaneDistance();
									result = aroundHorse.info;
									num2 = laneGapAbs;
								}
							}
						}
					}
					num4 = aroundHorses.Length;
					num3++;
				}
				while (num3 < num4);
				goto IL_020d;
			}
		}
		result = null;
		goto IL_020d;
		IL_020d:
		return result;
	}

	private static IHorseRaceInfo CalcOutHorse(IHorseRaceInfo horse, float laneGap)
	{
		//IL_007a: Invalid comparison between F4 and I4
		//IL_00c5: Invalid comparison between F4 and I4
		IHorseRaceInfo result;
		if (horse != null)
		{
			float laneDistance = horse.GetLaneDistance();
			AroundHorse[] aroundHorses = horse.GetAroundHorses();
			int num = aroundHorses.Length;
			if (num >= 1)
			{
				float num2 = laneGap;
				int num3 = 0;
				result = null;
				int num4;
				do
				{
					AroundHorse aroundHorse = aroundHorses[num3];
					float distanceGap = aroundHorse.distanceGap;
					if (!(distanceGap < 0f) && !((double)distanceGap > 3.0))
					{
						float laneGap2 = aroundHorse.laneGap;
						if (laneGap2 > 0f)
						{
							float laneGapAbs = aroundHorse.laneGapAbs;
							if (laneGapAbs < laneGap)
							{
								IHorseRaceInfo info = aroundHorse.info;
								float laneDistance2 = info.GetLaneDistance();
								if (num2 < laneGapAbs)
								{
									IHorseRaceInfo info2 = aroundHorse.info;
									float laneDistance3 = info2.GetLaneDistance();
									result = aroundHorse.info;
									num2 = laneGapAbs;
								}
							}
						}
					}
					num4 = aroundHorses.Length;
					num3++;
				}
				while (num3 < num4);
				goto IL_020d;
			}
		}
		result = null;
		goto IL_020d;
		IL_020d:
		return result;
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

