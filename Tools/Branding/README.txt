DeutschRoom application icon

Artwork: Assets/Art/Branding/DeutschRoom-icon.png
The original asset GUID must remain stable.

The build callback configures the actual target before every build. Shared
Unity defaults and desktop/iPhone/iPad slots are also stored in PlayerSettings.
Android uses legacy/round artwork and generated Adaptive background/foreground.
Targets with layered or non-square slots receive deterministic packaging
variants; no parallax animation is implied. The main image is not overwritten.

WebGL postprocessing copies a 256px PNG, writes a valid PNG-based ICO and updates
the exported index.html. Existing page content is retained; repeated processing
does not accumulate favicon tags. A custom export without an HTML head fails
with an actionable message instead of silently reporting success.

No ordinary Player Settings icon setup is needed by the user. To apply slots
before building, optionally run Tools > DeutschRoom > Apply Application Icon.
Publishing-platform store listing artwork, screenshots, banners and branding on
a separately managed web host remain outside this Unity build callback.

Generated derivatives are cached under Assets/Art/Branding/Generated and
regenerated when the original PNG hash changes. Preserve their .meta files
once Unity creates them. Change the derivative revision if the rendering
algorithm is intentionally changed.

Validation:
  dotnet run --project Tools/Branding/Checks/Checks.csproj \
    -p:BaseIntermediateOutputPath=/tmp/deutschroom-icon-routing/obj/ \
    -p:OutputPath=/tmp/deutschroom-icon-routing/bin/ \
    -p:UseSharedCompilation=false

The managed harness executes the actual production pre/post-build callback for
Windows/macOS/Linux, iOS, Android, layered TV and a non-hardcoded target. It
checks target routing, layer counts, preserved artwork references, idempotent
WebGL HTML updates, ICO directory/payload and invalid-host reporting. Native
Editor icon APIs and image import/derivation are boundary stubs. Compile the
production Editor files against Unity separately. These checks do not certify
native installer appearance, platform SDKs or store review requirements.
