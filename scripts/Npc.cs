using Godot;

public partial class Npc : Interactable
{
	protected override void Interact()
	{
		GD.Print("Bạn đang nói chuyện với NPC!");
	}
}
