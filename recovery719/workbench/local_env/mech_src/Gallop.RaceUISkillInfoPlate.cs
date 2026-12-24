public class RaceUISkillInfoPlate : MonoBehaviour
{
	private const float PLATE_DISP_SEC = 1f;

	private const float POS_OFFSET = 5f;

	private ImageCommon <IconImage>k__BackingField;

	private float _dispSec;

	private bool <IsUsing>k__BackingField;

	private RectTransform _rect;

	private int _posIndex;

	[SpecialName]
	public extern ImageCommon get_IconImage();

	[SpecialName]
	private extern void set_IconImage(ImageCommon value);

	[SpecialName]
	public extern bool get_IsUsing();

	[SpecialName]
	private extern void set_IsUsing(bool value);

	public extern void Setup(int posIndex);

	public extern void Play(bool isDebuff, SkillCategory category, SkillIconCategory iconCategory);

	private static extern Sprite GetSkillIconSprite(bool isDebuff, SkillIconCategory iconCategory);

	public static extern void ReleaseSkillIconNameTable();

	public static extern void InitializeSkillIconNameTable();

	public extern void AlterLateUpdate(float deltaTime);

	public extern void Stop();

	public extern RaceUISkillInfoPlate();
}

