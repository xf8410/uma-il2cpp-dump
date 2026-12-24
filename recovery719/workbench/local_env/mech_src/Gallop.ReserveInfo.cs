public class ReserveInfo
{
	private RaceJikkyoBaseElementCache JikkyoBase;

	private List<> DisplayInfoList;

	private object _displayInfoBuffer;

	private int _displayInfoBufferIndex;

	private const int DISPLAY_MAX = default(int);

	public int CurHorseIndex;

	public int PickupHorseIndex;

	public extern void Initialize();

	public extern void Setup(RaceJikkyoBaseElementCache jikkyoBase);

	public extern void Add(JikkyoType type, Tension tension, string text, string voice, List<> calledTagList);

	public extern ReserveInfo();
}

internal class ReserveInfo
{
	public bool IsEnable;

	public ScreenShotPlace Place;

	public string ForceName;

	private Action<, > EndCallback;

	public int DelayFrame;

	public bool IsPhotoShotRequested;

	public extern ReserveInfo();
}

