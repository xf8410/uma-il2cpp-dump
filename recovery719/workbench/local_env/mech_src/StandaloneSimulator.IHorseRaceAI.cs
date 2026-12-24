public interface IHorseRaceAI
{
	void Init(IHorseRaceInfo owner, IHorseRaceInfo[] horses, System.Action onTemptationStart, IHorsePaseMakerCalculator paseMakerCalculator);

	void Release();

	void Update(float elapsedTime);

	void UpdateAroundHorsesParam(float deltaTime);

	void UpdateAfterGoalTime(float deltaTime);

	void LotTemptation();

	[SpecialName]
	AroundHorse[] get_VisibleHorses();

	[SpecialName]
	int get_VisibleHorseCount();

	[SpecialName]
	AroundHorse[] get_NearHorses();

	[SpecialName]
	int get_NearHorseCount();

	[SpecialName]
	bool get_IsSurrounded();

	AroundHorse[] GetAroundHorses();

	[SpecialName]
	int get_CongestionCount();

	[SpecialName]
	bool get_IsCongestion();

	bool IsBlockFront();

	bool IsBlockSide();

	AroundHorse GetBlockHorse();

	AroundHorse GetBlockHorseIn();

	AroundHorse GetBlockHorseOut();

	[SpecialName]
	float get_InLaneSpace();

	[SpecialName]
	float get_OutLaneSpace();

	[SpecialName]
	bool get_IsEnableInMove();

	[SpecialName]
	bool get_IsEnableOutMove();

	float GetBaseTargetSpeed();

	float GetBaseTargetSpeedWithoutRandom(HorsePhase phase);

	void CalcBaseTargetSpeed();

	float GetTargetSpeed();

	float GetTargetLane();

	bool CheckLaneSpace(float laneGapRange);

	bool IsOverTake();

	bool IsOverTakeOrCoolDown();

	List<AroundHorse> GetOverTakeHorse();

	[SpecialName]
	bool get_IsTemptation();

	[SpecialName]
	TemptationMode get_TemptationMode();

	[SpecialName]
	int get_TemptationCount();

	[SpecialName]
	bool get_IsTemptationStartEnable();

	[SpecialName]
	bool get_IsDownSlopeAccelMode();

	[SpecialName]
	bool get_IsLastSpurt();

	[SpecialName]
	float get_LastSpurtStartDistance();

	[SpecialName]
	LastSpurtCalcResult get_LastSpurtCalcResult();

	[SpecialName]
	float get_FirstCalcLastSpurtTargetSpeed();

	[SpecialName]
	float get_LastSpurtTargetSpeed();

	[SpecialName]
	bool get_IsReqCalcLastSpurt();

	[SpecialName]
	void set_IsReqCalcLastSpurt(bool value);

	[SpecialName]
	bool get_IsCalcLastSpurt();

	[SpecialName]
	bool get_IsRunAtFullSpeed();

	[SpecialName]
	float get_ExtraTargetSpeed();

	[SpecialName]
	void set_ExtraTargetSpeed(float value);

	[SpecialName]
	float get_ExtraTotalSpeed();

	[SpecialName]
	void set_ExtraTotalSpeed(float value);

	[SpecialName]
	float get_SlopeUpSpeed();

	[SpecialName]
	void set_SlopeUpSpeed(float value);

	[SpecialName]
	PositionKeepMode get_PositionKeepMode();

	[SpecialName]
	bool get_IsPositionKeepSection();

	[SpecialName]
	bool get_IsPositionKeep();

	[SpecialName]
	float get_PositionKeepBaseTargetSpeedMultiply();

	[SpecialName]
	bool get_IsForceCheckNextLaneOneTime();

	[SpecialName]
	void set_IsForceCheckNextLaneOneTime(bool value);

	[SpecialName]
	bool get_IsOverRunSpeedDownMode();

	[SpecialName]
	bool get_IsForceInMoveEnable();

	void UpdateActivateStatusConservePower();

	void IncreaseConservePower(IncreaseConservePowerMode mode);

	void DecreaseConservePower(DecreaseConservePowerMode mode);

	void DecreaseConservePower(List<DecreaseConservePowerMode> modeList);

	[SpecialName]
	float get_ConservePowerAddAccel();

	void UpdateActivateStatusStaminaLimitBreakBuff();

	[SpecialName]
	float get_StaminaLimitBreakBuffAddTargetSpeed();

	void UpdateActivateStatusWizLimitBreakBuff();

	float GetWizLimitBreakBuffValue();

	[SpecialName]
	IHorseWizLimitBreakBuffCalculator get_WizLimitBreakBuffCalculator();

	void UpdateCompeteBeforeSpurtCalculator(float deltaTime);

	[SpecialName]
	float get_CompeteBeforeSpurtAddSpeed();

	float GetCompeteBeforeSpurtConsumeStamina();

	void UpdateSecureLeadCalculator(float deltaTime);

	[SpecialName]
	float get_SecureLeadAddSpeed();

	float GetSecureLeadConsumeStamina();
}

