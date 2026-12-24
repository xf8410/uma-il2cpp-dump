public class RaceTitlePlayerTweenAnimationUltimate : RaceTitlePlayerTweenAnimation
{
	private const int DEFAULT_DIFFICULTY = 1;

	private const string LABEL_CLASS_EX = "classEX";

	public extern RaceTitlePlayerTweenAnimationUltimate(GameObject parent, Race raceMaster);

	private extern int GetDifficulty();

	protected override extern void PlayLabelDerived();

	private extern void PlayUltimateRaceClassLabel(int difficulty);
}

