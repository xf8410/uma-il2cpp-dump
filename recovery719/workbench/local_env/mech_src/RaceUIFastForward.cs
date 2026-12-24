public class RaceUIFastForward
{
	public static readonly FastForwardMode[] SELECTABLE_FASTFORWARD_MODE;

	static RaceUIFastForward()
	{
		SELECTABLE_FASTFORWARD_MODE = new FastForwardMode[3]
		{
			FastForwardMode.Null,
			FastForwardMode.FastForward1,
			FastForwardMode.FastForward2
		};
	}
}

