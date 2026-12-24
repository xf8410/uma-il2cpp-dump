public class EventHandlerHorse1 : EventHandler<>
{
	public EventHandlerHorse1(RaceManager raceManager)
	{
		((EventHandler<RaceEventCallbackHorse1>)(object)this)..ctor(raceManager);
	}

	protected void CallbackExec(IHorseRaceInfo horse1, int param)
	{
		//IL_006f: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1)+10]");
		List<RaceEventCallbackHorse1> list = (List<RaceEventCallbackHorse1>)0;
		int num = 0;
		while (true)
		{
			int size = list._size;
			if (num < size)
			{
				RaceEventCallbackHorse1 raceEventCallbackHorse = list.get_Item(num);
				raceEventCallbackHorse(horse1, param);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1)+10]");
				list = (List<RaceEventCallbackHorse1>)0;
				num++;
				continue;
			}
			break;
		}
	}
}

