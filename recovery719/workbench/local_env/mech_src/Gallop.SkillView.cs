public class SkillView : ISkillView
{
	private const float SKILL_EFFECT_LIFETIME = 2f;

	private readonly IHorseRaceInfo _ownerInfo;

	private SkillEffectPlayer _effectPlayerActivate;

	private SkillEffectPlayer _effectPlayerSkill;

	private SkillSEPlayer _sePlayerActivate;

	private SkillSEPlayer _sePlayerMain;

	public SkillView(IHorseRaceInfo owner)
	{
		_ownerInfo = owner;
	}

	public void Update(float deltaTime)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Update(deltaTime);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Update(deltaTime);
		SkillSEPlayer sePlayerActivate = _sePlayerActivate;
		sePlayerActivate.UpdateDelayPlay(deltaTime);
		float nextPlayInterval = sePlayerActivate._nextPlayInterval;
		float val = nextPlayInterval - deltaTime;
		float nextPlayInterval2 = System.Math.Max(val, 0f);
		sePlayerActivate._nextPlayInterval = nextPlayInterval2;
		SkillSEPlayer sePlayerMain = _sePlayerMain;
		sePlayerMain.UpdateDelayPlay(deltaTime);
		float nextPlayInterval3 = sePlayerMain._nextPlayInterval;
		float val2 = nextPlayInterval3 - deltaTime;
		float nextPlayInterval4 = System.Math.Max(val2, 0f);
		sePlayerMain._nextPlayInterval = nextPlayInterval4;
	}

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
		SkillEffectPlayer effectPlayerActivate = new SkillEffectPlayer(effectPool);
		_effectPlayerActivate = effectPlayerActivate;
		SkillEffectPlayer skillEffectPlayer = new SkillEffectPlayer(effectPool);
		skillEffectPlayer..ctor(effectPool);
		_effectPlayerSkill = skillEffectPlayer;
	}

	public void InitSkillSE()
	{
		IHorseRaceInfo ownerInfo = _ownerInfo;
		SkillSEPlayer skillSEPlayer = new SkillSEPlayer();
		skillSEPlayer._ownerInfo = ownerInfo;
		_sePlayerActivate = skillSEPlayer;
		IHorseRaceInfo ownerInfo2 = _ownerInfo;
		SkillSEPlayer skillSEPlayer2 = new SkillSEPlayer();
		skillSEPlayer2..ctor();
		skillSEPlayer2._ownerInfo = ownerInfo2;
		_sePlayerMain = skillSEPlayer2;
	}

	public void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags)
	{
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		IHorseRaceInfo ownerInfo = _ownerInfo;
		IRaceView raceView = instance.<RaceView>k__BackingField;
		int horseIndex = ownerInfo.get_HorseIndex();
		RaceModelController modelController = raceView.GetModelController(horseIndex);
		if (!string.IsNullOrEmpty(activateEffectName))
		{
			SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
			effectPlayerActivate.PlaySkillEffect(activateEffectName, modelController, 0f, -1f);
		}
		if (string.IsNullOrEmpty(effectName))
		{
			return;
		}
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		int horseNumber = instance2.GetHorseNumber();
		if (horseNumber < 1)
		{
			return;
		}
		int num = 0;
		do
		{
			int num2 = targetFlags >> num;
			if ((num2 & 1) != 0)
			{
				RaceManager instance3 = MonoSingleton<RaceManager>.get_Instance();
				IHorseRaceInfo horseInfo = instance3.GetHorseInfo(num);
				RaceModelController modelController2 = raceView.GetModelController(num);
				SkillManager skillManager = horseInfo.get_SkillManager();
				skillManager.PlaySkillEffect(effectName, 0.5f, modelController2, 2f);
			}
			num++;
		}
		while (num != horseNumber);
	}

	public void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime)
	{
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.PlaySkillEffect(effectName, model, delayTime, lifeTime);
	}

	public void ClearDelayPlayEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.ClearDelayPlay();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.ClearDelayPlay();
	}

	public void StopEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Stop();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Stop();
	}

	public void PauseEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Pause();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Pause();
	}

	public void ResumeEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Resume();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Resume();
	}

	public void SetEffectSpeed(float speed)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.SetSpeed(speed);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.SetSpeed(speed);
	}

	public void UpdateEffectVisible(bool isVisible)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.UpdateVisible(isVisible);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.UpdateVisible(isVisible);
	}

	public void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.SetInterlockOwnerUpdateInvisible(isInterlockOwnerUpdateInvisible);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.SetInterlockOwnerUpdateInvisible(isInterlockOwnerUpdateInvisible);
	}

	public void PlaySkillSE(string activateCueName, string mainCueName)
	{
		if (!string.IsNullOrEmpty(activateCueName))
		{
			SkillSEPlayer sePlayerActivate = _sePlayerActivate;
			sePlayerActivate.Play(activateCueName, 0f, null, SEPriority.MessagePlate);
		}
		if (!string.IsNullOrEmpty(mainCueName))
		{
			SkillSEPlayer sePlayerMain = _sePlayerMain;
			SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
			sePlayerMain.Play(mainCueName, 0.5f, effectPlayerSkill, SEPriority.Skill);
		}
	}

	public void StopSE()
	{
		SkillSEPlayer sePlayerActivate = _sePlayerActivate;
		sePlayerActivate.OnStop();
		sePlayerActivate._effectPlayer = null;
		SkillSEPlayer sePlayerMain = _sePlayerMain;
		sePlayerMain.OnStop();
		sePlayerMain._effectPlayer = null;
	}
}

