public class StoryRaceUI
{
	public static readonly string[] STOP_IGNORE_CUE_NAME_CONTAINS_ARRAY;

	static StoryRaceUI()
	{
		string[] array = new string[2];
		int num = array.Length;
		if (num != 0)
		{
			bool flag = num == 1;
			array[0] = "bg";
			if (!flag)
			{
				array[1] = "se";
				STOP_IGNORE_CUE_NAME_CONTAINS_ARRAY = array;
				return;
			}
		}
		throw array;
	}
}

