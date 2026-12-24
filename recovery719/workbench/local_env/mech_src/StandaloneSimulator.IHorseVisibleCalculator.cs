public interface IHorseVisibleCalculator
{
	[SpecialName]
	AroundHorse[] get_VisibleHorses();

	[SpecialName]
	int get_VisibleHorseCount();

	void CheckVisible(float visibleDistanceMax, AroundHorse horse);

	void Clear();
}

