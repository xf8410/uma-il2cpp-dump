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
	public float get_PhaseStartStartDistance()
	{
		return <PhaseStartStartDistance>k__BackingField;
	}

	[SpecialName]
	private void set_PhaseStartStartDistance(float value)
	{
		<PhaseStartStartDistance>k__BackingField = value;
	}

	[SpecialName]
	public float get_PhaseMiddleStartDistance()
	{
		return <PhaseMiddleStartDistance>k__BackingField;
	}

	[SpecialName]
	private void set_PhaseMiddleStartDistance(float value)
	{
		<PhaseMiddleStartDistance>k__BackingField = value;
	}

	[SpecialName]
	public float get_PhaseEndStartDistance()
	{
		return <PhaseEndStartDistance>k__BackingField;
	}

	[SpecialName]
	private void set_PhaseEndStartDistance(float value)
	{
		<PhaseEndStartDistance>k__BackingField = value;
	}

	[SpecialName]
	public float get_PhaseLastStartDistance()
	{
		return <PhaseLastStartDistance>k__BackingField;
	}

	[SpecialName]
	private void set_PhaseLastStartDistance(float value)
	{
		<PhaseLastStartDistance>k__BackingField = value;
	}

	private float GetCourseDistanceWithRunUp()
	{
		float courseOnlyDistance = _courseOnlyDistance;
		float runUpDistance = _runUpDistance;
		return courseOnlyDistance + runUpDistance;
	}

	public void Init(float courseDistance, float runUpDistance, float sectionDistance)
	{
		float num = sectionDistance * 20f;
		_courseOnlyDistance = courseDistance;
		_runUpDistance = runUpDistance;
		<PhaseStartStartDistance>k__BackingField = runUpDistance;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction DUP not yet implemented.\"");
		float num2 = num + runUpDistance;
		<PhaseLastStartDistance>k__BackingField = num2;
		_isInitialized = true;
		object obj = default;
		double num3 = 33554440.0625 * (double)obj;
		object obj2 = default;
		double num4 = num3 + (double)obj2;
		<PhaseMiddleStartDistance>k__BackingField = (float)num4;
	}

	public HorsePhase GetPhaseByDistance(float distance)
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_016d: Expected I4, but got I8
		//IL_010c: Invalid comparison between F4 and I4
		//IL_012a: Expected Obj, but got I4
		float runUpDistance = _runUpDistance;
		if (runUpDistance > 0f)
		{
			float num = <PhaseStartStartDistance>k__BackingField;
			if (num > distance)
			{
				return (HorsePhase)(-1);
			}
		}
		float num2 = <PhaseMiddleStartDistance>k__BackingField;
		if (!(num2 > distance))
		{
			float num3 = <PhaseEndStartDistance>k__BackingField;
			if (!(num3 > distance))
			{
				float num4 = <PhaseLastStartDistance>k__BackingField;
				if (!(num4 > distance))
				{
					float courseOnlyDistance = _courseOnlyDistance;
					float num5 = runUpDistance + courseOnlyDistance;
					bool flag = num5 < distance;
					bool flag2 = !flag;
					float num6 = num5 - distance;
					bool flag3 = num6 == 0f;
					bool flag4 = !flag3;
					object obj = flag2 & flag4;
					object obj2 = ~obj;
					if (obj2 == null)
					{
						return HorsePhase.Last;
					}
					return HorsePhase.Finished;
				}
				return HorsePhase.End;
			}
			return HorsePhase.MiddleRun;
		}
		return HorsePhase.Start;
	}

	public void GetPhaseDistance(HorsePhase phase, out float startDis, out float endDis)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0079: Expected Obj, but got I4
		//IL_00a6: Expected Obj, but got I
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected I4, but got Unknown
		object obj = phase + 1;
		bool flag = (nint)obj < 5;
		bool flag2 = !flag;
		object obj2 = obj - 5;
		bool flag3 = obj2 == null;
		startDis.m_value = 0f;
		endDis.m_value = 0f;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37445632 + 1510;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ X9_v2 (System.Int32)+v0 @ X8_v1]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 138766156 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v20 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
	}
}

