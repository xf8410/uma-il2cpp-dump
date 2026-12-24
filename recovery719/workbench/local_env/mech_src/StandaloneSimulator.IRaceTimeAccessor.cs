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

