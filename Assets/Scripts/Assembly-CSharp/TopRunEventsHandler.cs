using System;
using System.Runtime.CompilerServices;
using TopRun;

public class TopRunEventsHandler
{
	private static TopRunEventsHandler _instance;

	public static TopRunEventsHandler instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TopRunEventsHandler();
				TopRunRoot.manager.tournamentChanged += instance.TriggerOnTopRunChanged;
			}
			return _instance;
		}
	}

	[method: MethodImpl(32)]
	public event EventHandler<TournamentChangedEventArgs> OnTopRunChangedEvent;

	private TopRunEventsHandler()
	{
	}

	public virtual void TriggerOnTopRunChanged(object o, TournamentChangedEventArgs eventArg = null)
	{
		if (eventArg == null)
		{
			TournamentChangedEventArgs tournamentChangedEventArgs = new TournamentChangedEventArgs();
			tournamentChangedEventArgs.tournamentWasUpdated = true;
			eventArg = tournamentChangedEventArgs;
		}
		if (this.OnTopRunChangedEvent != null)
		{
			this.OnTopRunChangedEvent(this, eventArg);
		}
	}
}
