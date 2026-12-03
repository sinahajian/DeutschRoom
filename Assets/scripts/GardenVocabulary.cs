using UnityEngine;

// Decorative vocabulary only: never a pickup, fixed course target or device.
public sealed class GardenVocabulary : KitchenInteractable
{
    public void Configure(string name) => SetDisplayName(name);
    public override string GetAction(PlayerInteraction player) => "Anhören";
    public override void Interact(PlayerInteraction player) => player.Identify(this);
}
