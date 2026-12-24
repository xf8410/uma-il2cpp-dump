public class TeamStadiumRaceResultHorseScore : MonoBehaviour
{
	private const float FINISH_ORDER_MOVE_TIME = 0.5f;

	private const Ease FINISH_ORDER_EASE = default(Ease);

	private const float FINISH_DIFF_POS_X = 200f;

	private const float FINISH_DIFF_MOVE_TIME = 0.3f;

	private const Ease FINISH_DIFF_EASE = default(Ease);

	private const float FINISH_DIFF_DELAY_TIME = 0.2f;

	private TextCommon _finishOrderScoreValueText;

	private bool _hasFinishOrderScore;

	private RectTransform _finishDiffScoreRoot;

	private CanvasGroup _finishDiffScoreCanvasGroup;

	private TextCommon _finishDiffScoreNameText;

	private TextCommon _finishDiffScoreValueText;

	private bool _hasFinishDiffScore;

	private Tweener _finishOrderScoreTweener;

	private Sequence _finishDiffScoreSequence;

	public extern void SetFinishOrderScore(int score);

	public extern void SetFinishDiffScore(int rawScoreId, int score);

	public extern void Show();

	public extern void Pause(bool isPause);

	public extern TeamStadiumRaceResultHorseScore();

	private extern float <Show>b__17_0();

	private extern void <Show>b__17_1(float a);
}

