public class ChallengeMatchRaceResultHorsePoint : MonoBehaviour
{
	private const float FINISH_ORDER_DELAY_TIME = 0.1f;

	private const float FINISH_ORDER_MOVE_TIME = 0.5f;

	private const Ease FINISH_ORDER_EASE = default(Ease);

	private const float TOTALPOINT_FADEIN_DELAY_TIME = 0.36f;

	private const float TOTALPOINT_FADEIN_TIME = 0.16f;

	private const float TOTALPOINT_COUNTUP_DELAY_TIME = 0.46f;

	private TextCommon _finishOrderPointValueText;

	private CanvasGroup _finishOrderPointValueCanvasGroup;

	private Sequence _finishOrderPointSequence;

	private RaceUIChallengeMatchPoint _totalPointUI;

	private RectTransform _totalPointUIRect;

	private CanvasGroup _totalPointUICanvasGroup;

	private int _totalPoint;

	private Sequence _totalPointSequence;

	public extern void Setup(int finishOrderPoint, int totalPoint);

	private extern void SetupChallengeMatchPointUI();

	public extern void Show();

	public extern void Pause(bool isPause);

	public extern void Hide();

	private extern Vector2 CalcTotalPointUIAnchorPos(int point);

	public extern ChallengeMatchRaceResultHorsePoint();

	private extern Vector2 <Show>b__16_0();

	private extern void <Show>b__16_1(Vector2 p);

	private extern float <Show>b__16_2();

	private extern void <Show>b__16_3(float a);

	private extern float <Show>b__16_4();

	private extern void <Show>b__16_5(float a);

	private extern void <Show>b__16_6();
}

