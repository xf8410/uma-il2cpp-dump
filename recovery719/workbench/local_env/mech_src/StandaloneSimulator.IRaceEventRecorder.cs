public interface IRaceEventRecorder
{
	void AddSkillEvent(float curTime, float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	void UpdateSkillEvent(float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	void FinishSkillEvent(float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	void AddScoreEvent(int horseIndex, int rawScoreId, int addScore, float curTime, float curDistance);

	void AddChallengeMatchPointEvent(int horseIndex, int rawScoreId, int addScore, float curTime, float curDistance);

	void AddCompeteTopEvent(int horseIndex, float curTime, float curDistance);

	void UpdateCompeteTopEvent(int horseIndex, float curTime, float curDistance);

	void AddCompeteFightEvent(int horseIndex, float curTime, float curDistance);

	void UpdateCompeteFightEvent(int horseIndex, float curTime, float curDistance);

	void AddReleaseConservePowerEvent(int horseIndex, float curTime, float curDistance);

	void UpdateReleaseConservePowerEvent(int horseIndex, float curTime, float curDistance);

	void AddStaminaLimitBreakBuffEvent(int horseIndex, float curTime, float curDistance);

	void UpdateStaminaLimitBreakBuffEvent(int horseIndex, float curTime, float curDistance);

	void AddCompeteBeforeSpurtEvent(int horseIndex, float curTime, float curDistance);

	void UpdateCompeteBeforeSpurtEvent(int horseIndex, float curTime, float curDistance);

	void AddStaminaKeepEvent(int horseIndex, float curTime, float curDistance);

	void UpdateStaminaKeepEvent(int horseIndex, float curTime, float curDistance);

	void AddSecureLeadEvent(int horseIndex, float curTime, float curDistance);

	void UpdateSecureLeadEvent(int horseIndex, float curTime, float curDistance);

	void AddPerformanceEvent(int horseIndex, float curTime, float curDistance, int score, SimulateEventStatus eventStatus);

	void AddLastSpurtEvent(int horseIndex, float curTime, float curDistance);

	void AddTemptationEvent(int horseIndex, float curTime, float curDistance);

	void UpdateTemptationEvent(int horseIndex, float curTime, float curDistance);

	void AddBadStartEvent(int horseIndex, float curTime, float curDistance);

	void AddRunAtFullSpeedEvent(int horseIndex, float curTime, float curDistance);
}

