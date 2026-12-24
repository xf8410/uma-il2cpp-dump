public interface IHorseOrderChangeCounter
{
	[SpecialName]
	int get_ChangeCountPhaseStart();

	[SpecialName]
	int get_ChangeCountPhaseMiddle();

	[SpecialName]
	int get_ChangeCountPhaseEndAfter();

	[SpecialName]
	int get_ChangeCountCorner();

	[SpecialName]
	int get_ChangeCountCornerPhaseEndAfter();

	[SpecialName]
	int get_ChangeCountLastSpurt();

	[SpecialName]
	int get_ChangeCountDistance1();

	[SpecialName]
	int get_ChangeCountFinalCornerAfter();

	[SpecialName]
	int get_ChangeCountLaterHalf();

	[SpecialName]
	bool get_IsOrderChangePerFrame();

	void Update(float deltaTime);
}

