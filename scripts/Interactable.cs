using Godot;

public abstract partial class Interactable : Area2D
{
	[Export]
	public string InteractionText { get; set; } = "[E] Tương tác";

	private Label _interactionLabel;

	public override void _Ready()
	{
		_interactionLabel = GetNode<Label>("InteractionLabel");

		_interactionLabel.Text = InteractionText;
		_interactionLabel.Visible = false;
	}

	public void ShowPrompt()
	{
		_interactionLabel.Visible = true;
	}

	public void HidePrompt()
	{
		_interactionLabel.Visible = false;
	}

	public void TryInteract()
	{
		Interact();
	}

	protected abstract void Interact();
}
