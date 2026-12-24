public class MiniMapBar : MonoBehaviour
{
	private RectTransform _rectTransform;

	private Transform _directionImage;

	private TextCommon _distanceText;

	private int <Distance>k__BackingField;

	private const float PositionY = -48f;

	private Vector2 _position;

	private StringBuilder _strBuf;

	[SpecialName]
	public extern int get_Distance();

	[SpecialName]
	private extern void set_Distance(int value);

	private static extern int Digit(int num);

	public extern void SetDist(int num);

	public extern void SetCourseRotation(bool isLeft);

	public extern void UpdateBarPos(float pos);

	public extern MiniMapBar();
}

