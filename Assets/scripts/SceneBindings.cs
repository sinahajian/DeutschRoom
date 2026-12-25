using System;
using UnityEngine;

// Every scene object that runtime code finds by name or path, in one place. The editor
// builders create these names; Tools/Lessons/validate_bindings.py checks each entry
// against Assets/Scenes/SampleScene.unity, so a renamed object fails validation instead
// of breaking a lesson at runtime.
public static class SceneBindings
{
    // Rooms and generated roots.
    public const string KitchenFloor = "Floor";
    public const string HomeExpansion = "HomeExpansion";
    public const string FloorSuffix = "_Floor";
    public const string TableTop = "TableTop";
    public const string WindowGarden = "WindowGarden";
    public const string LivingHallFurnishings = "LivingHallFurnishings";
    public const string KitchenDoor = "Hinge_die_Tuer";
    public static readonly string[] PantryJars = { "Contents_Rice", "Contents_Pasta", "Contents_Coffee" };

    // Lesson device owners (LessonDeviceRegistry).
    public const string KitchenTap = "Faucet_Interactive";
    public const string HallLightSwitch = "FinalFurnishings/Hall_LightSwitch/LightSwitchMechanism";
    public const string Cupboard = "Schrank_Cabinet/Hinge_der_Unterschrank_Left";
    public const string CutleryDrawer = "Schrank_Cabinet/Schublade_Drawer";
    public const string Fridge = "Kitchen_Stage2/Hinge_der_Kuehlschrank";
    public const string WasherDoor = "HouseAccessories/Bath_Washer/WasherDoorHinge";
    public const string DetergentDrawer = "HouseAccessories/Bath_Washer/DetergentDrawer";
    public const string ShoeCabinet = "LivingHallFurnishings/Hall_ShoeCabinet/ShoeCabinetHinge";
    public const string Hood = "Dunstabzug_Hood";
    public const string BasinTap = "BathroomFurnishings/Bath_BasinTap/TapLever";
    public const string BasinTapRoot = "BathroomFurnishings/Bath_BasinTap";
    // Lesson water stream below the basin spout, in the tap root's local space.
    public static readonly Vector3 BasinFlowFrom = new Vector3(0, .28f, -.29f), BasinFlowTo = new Vector3(0, .04f, -.29f);
    public const string Shower = "Bath_Shower";
    public const string ShowerEnclosure = "Bath_Enclosure";
    public const string NightLamp = "Bedroom1_NightLamp";
    public const string DeskLamp = "Bedroom2_DeskLamp";
    public const string LampBase = "LampBase"; // child of each lamp root
    public const string FlushButton = "BathroomFurnishings/Bath_Cistern/FlushButton";
    public const string Toilet = "Bath_Toilet";
    public const string ToiletLid = "BathroomFurnishings/Bath_Toilet/ToiletLid";

    // Corridor area behind the hallway switch, used by "hall" scenario steps for the floor
    // marker, map help and completion. Height is ignored.
    public static readonly Bounds HallZone = new Bounds(new Vector3(2.8f, 0, -9.9f), new Vector3(1.2f, 0, 1f));
    public static bool InHallZone(Vector3 position) =>
        position.x >= HallZone.min.x && position.x <= HallZone.max.x &&
        position.z >= HallZone.min.z && position.z <= HallZone.max.z;

    // Optional binding: null when the object is absent (or inactive).
    public static GameObject Find(string nameOrPath) => GameObject.Find(nameOrPath);

    // Required binding: a clear error naming the object and what needed it.
    public static GameObject Require(string nameOrPath, string purpose)
    {
        GameObject found = GameObject.Find(nameOrPath);
        if (found == null) throw new InvalidOperationException("Missing scene object '" + nameOrPath + "' required for " + purpose + ".");
        return found;
    }
}
