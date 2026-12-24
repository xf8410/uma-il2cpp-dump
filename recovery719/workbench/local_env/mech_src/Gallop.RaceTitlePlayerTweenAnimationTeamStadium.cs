public class RaceTitlePlayerTweenAnimationTeamStadium : RaceTitlePlayerTweenAnimation
{
	private const string LABEL_COLOR_BLUE = "in_blue";

	private const string LABEL_COLOR_GREEN = "in_green";

	private const string LABEL_COLOR_RED = "in_red";

	public extern RaceTitlePlayerTweenAnimationTeamStadium(GameObject parent, Race raceMaster);

	protected override extern void PlayLabelDerived();

	private extern void SetCourseSetTextOutline(ClassType type);

	private extern void PlayTeamStadiumColorLabel(ClassType type);

	private extern void GetColorLabel(ClassType type, out string label, out Color textOutlineColor);

	private extern void PlayTeamStadiumClassLabel(ClassType type);
}

