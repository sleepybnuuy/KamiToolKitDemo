using System.Numerics;
using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using KamiToolKit;
using KamiToolKit.Overlay;

using KamiToolKitDemo.Demos;
using KamiToolKitDemo.Custom;

namespace KamiToolKitDemo;

public sealed class KamiToolKitDemo : IDalamudPlugin {
    private OverlayController overlayController;
    public KamiToolKitDemo(IDalamudPluginInterface pluginInterface) {
        pluginInterface.Create<Services>();

        // Native Controller is required for injecting KamiToolKit elements into the native UI
        // It provides tracking and safety features that ensure the stability of the game when manipulating native elements
        KamiToolKitLibrary.Initialize(pluginInterface);

        Services.AddonWidgetDemo = new AddonWidgetDemo {
            InternalName = "AddonWidgetDemo",
            Title = "Widget Demo",
            Size = new Vector2(750.0f, 750.0f),
        };
        this.overlayController = new OverlayController();
        Services.CommandManager.AddHandler("/widget", new CommandInfo(OnCommand) {
            HelpMessage = "Open Widget Window",
        });
        Services.CommandManager.AddHandler("/overlay", new CommandInfo(OnCommand));
    }

    private void OnCommand(string command, string arguments) {
        switch (command) {
            case "/widget":
                OpenWidgetDemo();
                break;
            case "/overlay":
                OpenOverlayDemo();
                break;
        }
    }

    public void Dispose() {
        // Disposing our Addon will close it and remove it from the game
        Services.AddonWidgetDemo.Dispose();
        this.overlayController.Dispose();
        Services.OverlayDemo.Dispose();
        // Disposing KamiToolKitLibrary will attempt to clean up any nodes or addons that we might have missed
        KamiToolKitLibrary.Dispose();
    }
    
    private void OpenWidgetDemo()
        => Services.AddonWidgetDemo.Open();

    private void OpenOverlayDemo() {
        if (Services.OverlayDemo != null!) this.overlayController.RemoveNode(Services.OverlayDemo);
        Services.OverlayDemo = new TalkOverlay(
            TalkBackground.Basic,
            TalkCursor.Pin,
            "Cool Bunny",
            "I am One Cool Bunny..."
        ) {
            Size = new Vector2(544.0f, 144.0f),
            Scale = new Vector2(1.25f),
            EnableMoving = true,
            IsVisible = true
        };

        this.overlayController.AddNode(Services.OverlayDemo);
    }
}

// A simple static class for storing any dalamud services that we might want, and for storing any objects that we'll need
public class Services {
    [PluginService] public static ICommandManager CommandManager { get; set; } = null!;
	[PluginService] public static IDalamudPluginInterface PluginInterface { get; set; } = null!;
	[PluginService] public static IDataManager DataManager { get; set; } = null!;

    public static AddonWidgetDemo AddonWidgetDemo { get; set; } = null!;
    public static TalkOverlay OverlayDemo { get; set; } = null!;
}
