using Terraria;

namespace PaintWheel.Common.Painting;

/// <summary>
/// The paint under the cursor in an inventory slot, so the eyedropper keybind can pick a colour out of
/// the inventory as well as off a tile.
/// <para/>
/// Recorded from <c>ModPlayer.HoverSlot</c>, which vanilla calls from <c>ItemSlot.OverrideHover</c> for
/// every slot the mouse passes over, before it handles that slot's clicks - and equally while the
/// cursor is already carrying an item, which is the case worth having.
/// <para/>
/// The eyedropper's other parts: its key is registered in <see cref="Systems.KeybindSystem"/>; the
/// recording and the pick itself are in <see cref="Players.PaintKeybindPlayer"/>; the dot beside the
/// cursor is drawn by <see cref="UI.PaintWheelUISystem"/>; the "press this key" line on the paint's
/// tooltip is <see cref="GlobalItems.PaintTooltipGlobalItem"/>.
/// </summary>
public static class PaintHover
{
	// Hovering is recorded while the inventory draws, which is after triggers are read, so the record
	// is always a frame behind by the time it is used.
	private const double Grace = 2;

	private static int type;
	private static double seen;

	/// <summary>
	/// The paint or coating under the cursor, or 0 when there is none.
	/// <para/>
	/// Aged by <c>Main.timeForVisualEffects</c>, not <c>GameUpdateCount</c>: with auto-pause on, opening
	/// the inventory in single player stops the world update that counts the latter, while the inventory
	/// still draws - so a slot left behind would keep its dot beside the cursor until the game resumed.
	/// The visual clock still ticks while paused. It wraps back to 0 once an hour, so a record from
	/// before the wrap counts as stale rather than as hovered for the hour after it.
	/// </summary>
	public static int Type
	{
		get {
			double age = Main.timeForVisualEffects - seen;
			return type > 0 && age >= 0 && age <= Grace ? type : 0;
		}
	}

	public static void Record(Item item)
	{
		if (item is null || item.IsAir || (item.paint <= 0 && item.paintCoating <= 0))
			return;

		type = item.type;
		seen = Main.timeForVisualEffects;
	}

	public static void Reset()
	{
		type = 0;
		seen = 0;
	}
}
