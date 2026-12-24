public class EventHandlerHorse1Values : EventHandler<>
{
	public EventHandlerHorse1Values(RaceManager raceManager)
	{
		((EventHandler<RaceEventCallbackHorse1Values>)(object)this)..ctor(raceManager);
	}

	protected void CallbackExec(IHorseRaceInfo horse1, int param, int[] values)
	{
		//IL_0074: Expected Obj, but got I
		//IL_0050: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1Values)+10]");
		List<RaceEventCallbackHorse1Values> list = (List<RaceEventCallbackHorse1Values>)0;
		int num = 0;
		while (true)
		{
			int size = list._size;
			if (num < size)
			{
				RaceEventCallbackHorse1Values raceEventCallbackHorse1Values = list.get_Item(num);
				raceEventCallbackHorse1Values(horse1, param, values);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (StandaloneSimulator.EventHandlerHorse1Values)+10]");
				list = (List<RaceEventCallbackHorse1Values>)0;
				num++;
				continue;
			}
			break;
		}
	}
}

