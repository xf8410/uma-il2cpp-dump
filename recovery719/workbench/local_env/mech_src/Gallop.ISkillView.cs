public interface ISkillView
{
	void Update(float deltaTime);

	void InitSkillEffect(ISkillEffectPool effectPool);

	void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags);

	void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime);

	void ClearDelayPlayEffect();

	void StopEffect();

	void PauseEffect();

	void ResumeEffect();

	void SetEffectSpeed(float speed);

	void UpdateEffectVisible(bool isVisible);

	void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible);

	void InitSkillSE();

	void PlaySkillSE(string activateCueName, string mainCueName);

	void StopSE();
}

