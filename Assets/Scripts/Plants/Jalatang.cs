public class Jalatang : Tanglekelp
{
	private bool deathStarted;

	public override void Die(int reason = 0)
	{
		if (deathStarted) return;
		deathStarted = true;
		if (board != null)
			board.boardAction.CreateFireLine(thePlantRow, 1800, fromType: thePlantType);
		base.Die(reason);
	}
}
