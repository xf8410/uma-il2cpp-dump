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

