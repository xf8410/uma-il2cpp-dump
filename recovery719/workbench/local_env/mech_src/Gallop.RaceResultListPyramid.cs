public class RaceResultListPyramid : MonoBehaviour
{
	private const float GRADE_HEIGHT = 54f;

	private const float TEXT_HOPPING_LENGTH = 60f;

	private const float TEXT_HOPPING_DURATION = 0.3f;

	private RawImageCommon _pyramidBaseImage;

	private RawImageCommon _pyramidValidImage;

	private RectTransform _maskParent;

	private RectTransform _mask;

	private TextCommon[] _gradeNameArray;

	private GradientCommon[] _gradeNameGradientArray;

	private TextCommon[] _fanNumArray;

	private RectTransform _upRectTransform;

	private RectTransform _keepRectTransform;

	private RectTransform _currentRectTransform;

	private TweenAnimationTimelineComponent _classUpEffect;

	private RectTransform _classUpEffectLightRectTransform;

	[SpecialName]
	public extern TweenAnimationTimelineComponent get_ClassUpEffect();

	public static extern void RegisterDL(DownloadPathRegister register);

	public extern void Setup(CharaGradeType gradeType, ResourceHash hash);

	private extern void SetupPyramidObject(CharaGradeType gradeType, ResourceHash hash);

	public extern void SetupCurrent(CharaGradeType currentGradeType, ResourceHash hash);

	private extern void RebuildLayoutTextParent();

	public extern Sequence PlayAnimation(CharaGradeType beforeGradeType, CharaGradeType afterGradeType);

	private extern float GetTargetY(CharaGradeType gradeType);

	private extern void SetMaskHeight(float height);

	private extern float GetTargetHeight(CharaGradeType gradeType);

	public extern RaceResultListPyramid();

	internal static extern void <PlayAnimation>g__PlayClassUpSe|22_0();

	private extern void <PlayAnimation>b__22_1();

	private extern void <PlayAnimation>b__22_2();

	private extern void <PlayAnimation>b__22_3();
}

