public static class GermanLessonSpeech
{
    public const string ReleaseBeforeNext = "Lege zuerst den Gegenstand ab. Danach kannst du den nächsten nehmen.";
    public const string WrongPickup = "Das ist noch nicht der gesuchte Gegenstand. Versuch es noch einmal.";
    public static string IntroComplete(int count) => "Geschafft! Du hast alle " + count + " Aufgaben geschafft. Du kannst jetzt frei weiterüben.";
    public const string IntroWelcome = "Willkommen! Starte den Lernpfad und entdecke die Gegenstände.";
    public const string ReviewHint = "Die Karte zeigt dir jetzt das gesuchte Ziel.";
    public const string ReleaseOptional = "Du kannst den getragenen Gegenstand jetzt ablegen.";
    public const string IdentifyHelp = "Feste Gegenstände bleiben an ihrem Platz. Schau das Ziel an und tippe auf Anhören oder drücke F.";
    public const string PickupHelp = "Gehe zum Gegenstand und schau ihn an. Tippe auf Aufheben oder drücke E.";
    public const string PickupHelpTouch = "Gehe zum Gegenstand und schau ihn an. Tippe auf Aufheben.";
    public const string PickupHelpKeyboard = "Gehe zum Gegenstand und schau ihn an. Drücke E zum Aufheben.";
    public const string IdentifyHelpTouch = "Feste Gegenstände bleiben an ihrem Platz. Schau das Ziel an und tippe auf Anhören.";
    public const string IdentifyHelpKeyboard = "Feste Gegenstände bleiben an ihrem Platz. Schau das Ziel an und drücke F.";
    public static string PickupGuidance(bool touch) => touch ? PickupHelpTouch : PickupHelpKeyboard;
    public static string IdentifyGuidance(bool touch) => touch ? IdentifyHelpTouch : IdentifyHelpKeyboard;
    public static bool StillRelevant(string line, bool holding, bool placing, bool touch)
    {
        if(line==ReleaseBeforeNext || line==ReleaseOptional)return holding && !placing;
        if(line==PickupHelpTouch || line==IdentifyHelpTouch)return touch;
        if(line==PickupHelpKeyboard || line==IdentifyHelpKeyboard)return !touch;
        return true;
    }
    // English keys are localized offline; these messages never name the answer.
    public static string FeedbackEnglish(string german) => german switch
    {
        WrongPickup => "That is not the requested object yet. Try again.",
        ReleaseBeforeNext => "Put down the object you are carrying before picking up another one.",
        ReleaseOptional => "You can put down the object you are carrying now.",
        "Lege zuerst den Gegenstand ab." => "Put down the object you are carrying before picking up another one.",
        "Komm näher an den Gegenstand heran." => "Move closer to the object, then try again.",
        "Schau auf einen Gegenstand in deiner Nähe." => "Aim at a nearby object, then try again.",
        "Schau auf eine Oberfläche in deiner Nähe." => "Aim at a nearby surface to put the object down.",
        "Wähle eine waagerechte Oberfläche zum Ablegen." => "Aim at a horizontal surface to put the object down.",
        "Warte, bis die Bewegung beendet ist." => "Wait for the movement to finish, then try again.",
        "Diese Fläche ist für diese Übung nicht geeignet. Lies die Aufgabe noch einmal." => "This surface is not available for this exercise. Read the task again.",
        "Die Ablagefläche hat sich bewegt. Versuche es noch einmal." => "The supporting surface moved or became unavailable. Try placing the object again.",
        "Dieser Gegenstand bleibt als Bezugspunkt auf dem Tisch." => "This object stays on the table as a reference for this exercise.",
        "Diese Aktion ist in der aktuellen Aufgabe nicht verfügbar." => "This action is not available in the current task. Read the task again.",
        "Abgelegt." => "Object placed.",
        _ => null
    };
    public static string Stage(int number) => "Aufgabe " + number + ".";
    public static string Accusative(string name) => name.StartsWith("der ", System.StringComparison.Ordinal) ? "den " + name.Substring(4) : name;
}
