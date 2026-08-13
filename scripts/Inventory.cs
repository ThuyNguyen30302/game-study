using Godot;

public partial class Inventory : Interactable
{
	protected override void Interact()
	{
		GD.Print("Bạn đã mở rương!");
	}
}
