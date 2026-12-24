public class RaceLoaderCourseAudience
{
	private Dictionary<, > AUDIENCE_RATE_DIC;

	private Mono.ValueTuple<, > AUDIENCE_RATE_G2;

	static RaceLoaderCourseAudience()
	{
		//IL_001d: Expected VT, but got I
		//IL_0045: Expected VT, but got I
		//IL_006d: Expected VT, but got I
		//IL_0095: Expected VT, but got I
		//IL_00bd: Expected VT, but got I
		//IL_00e5: Expected VT, but got I
		//IL_0115: Expected VT, but got I
		//IL_0145: Expected VT, but got I
		//IL_0181: Expected I4, but got F4
		Dictionary<Audience, (float, float)> dictionary = new Dictionary<Audience, (float, float)>();
		(float, float) tuple = (0f, 0f);
		dictionary.Add(Audience.None, ((float, float))0);
		(float, float) tuple2 = (0.2f, 0.1f);
		dictionary.Add(Audience.EntryRestriction, ((float, float))0);
		(float, float) tuple3 = (0.1f, 0.1f);
		dictionary.Add(Audience.EntryRestrictionHard, ((float, float))0);
		(float, float) tuple4 = (0.1f, 0.1f);
		dictionary.Add(Audience.VeryFew, ((float, float))0);
		(float, float) tuple5 = (0.2f, 0.1f);
		dictionary.Add(Audience.Few, ((float, float))0);
		(float, float) tuple6 = (0.4f, 0.2f);
		dictionary.Add(Audience.Normal, ((float, float))0);
		(float, float) tuple7 = (1f, 1f);
		dictionary.Add(Audience.SoldOut, ((float, float))0);
		(float, float) tuple8 = (1f, 1f);
		dictionary.Add(Audience.BCRace, ((float, float))0);
		RaceLoaderCourseAudience.static_0 = dictionary;
		(float, float) tuple9 = default;
		tuple9.Item1 = 0f;
		int static_ = (int)(0.6f, 0.3f).Item1;
		RaceLoaderCourseAudience.static_8 = static_;
	}
}

