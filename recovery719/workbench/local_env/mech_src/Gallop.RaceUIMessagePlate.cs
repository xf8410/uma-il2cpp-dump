public class RaceUIMessagePlate : IRaceUIMessagePlate
{
	private const int MESSAGE_INFO_NUM = 4;

	private readonly MessagePlateCtrl[] _plateArray;

	private RectTransform[] _plateObjectArray;

	private readonly GameObject _plateObjectTemplate;

	private readonly GameObject _plateObjectParent;

	private readonly List<PlayDesc> _waitPlateList;

	private readonly List<MessagePlateCtrl> _playingPlateList;

	private readonly Queue<MessagePlateCtrl> _unusedPlateQueue;

	private bool _isVisible;

	private bool _isPause;

	public extern RaceUIMessagePlate(GameObject plateObjectTemplate, GameObject plateObjectParent);

	public extern void Init(RaceLoaderManager raceLoader, RaceType raceType);

	private extern void CreatePlateObjects();

	public extern void Update(float elapsedTime);

	public extern void RequestShowMessagePlate(ref PlayDesc desc);

	public extern void HideMessagePlateImmediately();

	public extern void SetVisible(bool isVisible);

	public extern bool IsVisible();

	public extern void Pause();

	public extern void Resume();

	public extern void SetSpeed(float speed);

	public static extern bool IsPlateSkill(MessagePlateType type);

	public static extern bool IsPlatePerformance(MessagePlateType type);

	private extern bool TryAddPlate(ref PlayDesc desc);

	public static extern MessagePlateType GetMessagePlateType(SkillRarity rarity, SkillPlateType plateType, bool isEnemy);
}

