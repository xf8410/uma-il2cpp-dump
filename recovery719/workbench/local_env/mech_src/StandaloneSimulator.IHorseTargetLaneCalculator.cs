public interface IHorseTargetLaneCalculator
{
	[SpecialName]
	float get_TargetLane();

	[SpecialName]
	bool get_IsForceCheckNextLaneOneTime();

	[SpecialName]
	void set_IsForceCheckNextLaneOneTime(bool value);

	[SpecialName]
	bool get_IsUseExtraMove();

	[SpecialName]
	float get_ExtraMoveLane();

	void Update(float deltaTime);

	bool IsTargetLaneFixed();
}

