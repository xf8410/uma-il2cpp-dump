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
					goto IL_00ae;
				}
			}
			value = 1;
			goto IL_00ae;
		}
		return 1f;
		IL_00ae:
		return RaceUtilMath.MasterInt2Float(value);
	}
}

