using Godot;
using System.Collections.Generic;

public partial class InteractionDetector : Area2D
{
	private readonly List<Interactable> _nearbyInteractables = new();

	private Interactable _currentInteractable;

	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
		AreaExited += OnAreaExited;
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is Interactable interactable)
		{
			_nearbyInteractables.Add(interactable);

			UpdateCurrentInteractable();
		}
	}

	private void OnAreaExited(Area2D area)
	{
		if (area is Interactable interactable)
		{
			_nearbyInteractables.Remove(interactable);

			UpdateCurrentInteractable();
		}
	}

	public override void _Process(double delta)
	{
		UpdateCurrentInteractable();

		if (_currentInteractable != null &&
			Input.IsActionJustPressed("interact"))
		{
			_currentInteractable.TryInteract();
		}
	}

	private void UpdateCurrentInteractable()
	{
		Interactable closest = null;
		float closestDistance = float.MaxValue;

		foreach (Interactable interactable in _nearbyInteractables)
		{
			float distance = GlobalPosition.DistanceSquaredTo(
				interactable.GlobalPosition
			);

			if (distance < closestDistance)
			{
				closestDistance = distance;
				closest = interactable;
			}
		}

		if (_currentInteractable == closest)
		{
			return;
		}

		if (_currentInteractable != null)
		{
			_currentInteractable.HidePrompt();
		}

		_currentInteractable = closest;

		if (_currentInteractable != null)
		{
			_currentInteractable.ShowPrompt();
		}
	}
}
