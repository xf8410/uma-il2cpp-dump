public abstract class HorsePostNumberCalculator
{
	private const int POST_NUMBER_ERROR = 1;

	private static readonly int[][] POST_NUMBER_ASSIGN_TABLE;

	public static extern int GetPostNumber(int horseIndex, int horseNum);

	public static extern int GetPostNumberMax(int horseNum);

	public static extern TrackSuitColor GetPostNumberColor(int horseIndex, int horseNum);

	public static extern TrackSuitColor GetPostNumberColor(int postNumber);

	static extern HorsePostNumberCalculator();
}

