public class TeamStadiumRaceResultTeamScore : MonoBehaviour
{
	private const float SCORE_COUNTUP_DELAY = 0.2f;

	private const string PLN_SCORE_NAME = "PLN_dum_bonus00";

	private const string PLN_SCORE_NAME_SUB = "PLN_dum_bonus01";

	private const FontSize SUB_BONUS_TEXT_SIZE = default(FontSize);

	private TextCommon _scoreValue;

	private CountupModifier _scoreValueCountUp;

	private FlashPlayer _flashPlayer;

	private int _score;

	private SubBonus _subBonus;

	private bool _isLarge;

	private Tweener _scoreValueCountUpSequence;

	public extern void Initialize();

	public extern void SetTeamScore(GameObject flashPrefab, int rawScoreId, int rawScore);

	public extern void SetSubBonusScore(GameObject flashPrefab, SubBonus subBonus, int score);

	public extern void SetSubBonusRate(GameObject flashPrefab, SubBonus subBonus, float rate);

	private extern void SetupTeamScoreNameTexture(int scoreNameId);

	private extern void SetupSubBonusNameTexture(SubBonus subBonus);

	private static extern Sprite GetSubBonusNameSprite(int subBonusIndex);

	private extern void SetupScoreText(int score);

	private extern void SetupRateText(float rate, bool isDecimalPoint2);

	public extern void Show();

	public extern void Pause(bool isPause);

	public extern TeamStadiumRaceResultTeamScore();

	private extern void <Show>b__21_0();
}

