public class SkillManagerReplay : SkillManager
{
	public SkillManagerReplay(IHorseRaceInfo owner)
		: base(owner)
	{
	}

	protected override ISkillView CreateSkillView()
	{
		if (RaceQualitySettings.get_IsUseSkillView())
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			RaceType raceType = raceInfo.<RaceType>k__BackingField;
			if (raceType != (RaceType)3 && !RaceUtil.IsSkipToResult() && !RaceUtil.IsNeedGoalCapture() && !RaceUtil.IsCommercial())
			{
				IHorseRaceInfo ownerInfo = _ownerInfo;
				return new SkillView();
			}
		}
		return new SkillViewNull();
	}

	public override void UpdateFirstGroup(float deltaTime)
	{
	}

	public override void UpdateSecondGroup(float deltaTime)
	{
		ISkillView skillView = _skillView;
		skillView.Update(deltaTime);
	}
}

