public interface IRaceParameter
{
	[SpecialName]
	int get_RawSpeed();

	[SpecialName]
	int get_RawStamina();

	[SpecialName]
	int get_RawPow();

	[SpecialName]
	int get_RawGuts();

	[SpecialName]
	int get_RawWiz();

	[SpecialName]
	float get_BaseSpeed();

	[SpecialName]
	float get_BaseStamina();

	[SpecialName]
	float get_BasePow();

	[SpecialName]
	float get_BaseGuts();

	[SpecialName]
	float get_BaseWiz();

	[SpecialName]
	Motivation get_Motivation();

	[SpecialName]
	float get_MotivationCoef();
}

