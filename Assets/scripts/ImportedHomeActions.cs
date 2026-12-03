using UnityEngine;

// Authored on the home bathroom root, so Start also runs when Startup loads the
// home asynchronously. Actions are available during ordinary exploration too.
[DefaultExecutionOrder(100)]
public sealed class ImportedHomeActions : MonoBehaviour
{
    private void Start() => LessonDeviceRegistry.Create();
}
