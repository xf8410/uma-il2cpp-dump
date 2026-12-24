public class RaceUIFastForward : MonoBehaviour
{
	private GameObject _fastForwardBtnObject;

	private ImageCommon _fastForwardBtnImage;

	private ImageCommon _fastForwardIcon;

	private TextCommon _fastForwardText;

	private bool _isEnableFastForwardBtn;

	private ButtonCommon _fastForwardButtonCommon;

	private ColorBlock _fastForwardButtonColorBlock;

	private FlashPlayer _fastForwardButtonFlash;

	private Sprite _fastForwardIconSpriteOn;

	private Sprite _fastForwardIconSpriteOff;

	private Sprite _commonMiniButtonSpriteOn;

	private Sprite _commonMiniButtonSpriteOff;

	private extern void Awake();

	public extern void SetupUI(Sprite commonMiniButtonSpriteOn, Sprite commonMiniButtonSpriteOff);

	public extern void SetVisible(bool isEnabled);

	public extern bool IsVisible();

	public extern void Pause();

	public extern void Resume();

	private extern void CreateFastForwardButtonFlash();

	private extern void SetVisibleFastForwardButtonFlash(bool isVisible);

	private extern void UpdateVisibleFastForwardButtonFlash();

	private extern Sprite GetFastForwardIcon(bool isOn);

	private extern Sprite GetCommonMiniButtonSprite(bool isOn);

	private static extern FastForwardMode GetNextFastForwardMode();

	private extern void OnPushFastForward();

	private extern void RefreshFastForwardText();

	public extern RaceUIFastForward();
}

