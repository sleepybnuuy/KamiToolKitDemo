using System;
using System.Drawing;
using System.Numerics;
using Dalamud.Interface;
using FFXIVClientStructs.FFXIV.Client.Graphics.Scene;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit;
using KamiToolKit.Addon;
using KamiToolKit.Nodes;
using KamiToolKit.Classes;
using KamiToolKit.NodeParts;

namespace KamiToolKitDemo.Custom;

public enum TalkBackground {
	// Talk_Basic_hr1
    Basic = 0,
    Thought = 1,
    Echo = 2,
	// Talk_Other_hr1
    Computer = 3,
    Yell = 4,
    Parchment = 5,
    Dragonspeak = 6,
    Linkpearl = 7,
    Narration = 8
}

public enum TalkCursor {
	// Talk_hr1
	None = 0,
	Pin = 1,
	Loop = 2
}

public class AddonTextBox : NativeAddon {
	public TalkBackground BgChoice;
	public TalkCursor CursorChoice;
	public string Speaker;
	public string Dialog;

	public AddonTextBox(
		TalkBackground bgChoice,
		TalkCursor cursorChoice,
		string speaker,
		string dialog
	) : base() {
		this.BgChoice = bgChoice;
		this.CursorChoice = cursorChoice;
		this.Speaker = speaker;
		this.Dialog = dialog;
	}

	protected override unsafe void OnSetup(AtkUnitBase* addon) {
		// configure background window
        WindowNode.Alpha = 0f;
        WindowNode.ShowHeader = false;
		WindowNode.HeaderCollisionNode.Size = new Vector2(544.0f, 144.0f);
		WindowNode.CollisionNode.Size = new Vector2(544.0f, 144.0f); // makes draggable across entire content region
		WindowNode.Scale = new Vector2(1.25f);
		WindowNode.ShowCloseButton = false; // so user doesnt accidentally click an invis. close button
		WindowOptions.RespectCloseAll = false; // TODO: subvert ESC closing the talkbox window

		// TODO: make static? how do we update on the fly with new info from imgui
		this.DrawImages();
		this.DrawText();
    }

	private unsafe void DrawImages() {
		// background bubble
		var talkBg = new ImageNode {
			// This size doesn't have to match the part size, they will be stretched to fit
			Size = new Vector2(544.0f, 144.0f),
			// Mode 2 will stretch the parts to fit our current size
			WrapMode = WrapMode.Stretch,
			Scale = new Vector2(1.25f),
			// Clear image flags, by default autofit is set which will stretch the entire texture over our node, this is not what we want here
			ImageNodeFlags = 0,
			// Set a default part id, this will be the part that shows first
			PartId = 0,
		};
		talkBg.AddPart(new Part {
			TexturePath = (int)this.BgChoice <= 2 ? "ui/uld/Talk_Basic_hr1.tex" : "ui/uld/Talk_Other_hr1.tex",
			TextureCoordinates = this.CoordinatesForBg(),
			Size = new Vector2(544.0f, 144.0f),
			Id = 0,
		});

		// speaker header fade
		var speakerBg = new NineGridNode {
			Size = new Vector2(288.0f, 36.0f),
			Position = new Vector2(18.0f, 0.0f),
			Scale = new Vector2(1.25f),
			TopOffset = 0.0f,
			LeftOffset = 50.0f,
			RightOffset = 1.0f,
			BottomOffset = 0.0f
		};
		speakerBg.AddPart(new Part {
			TexturePath = "ui/uld/Talk_hr1.tex",
			TextureCoordinates = new Vector2(0.0f, 0.0f),
			Size = new Vector2(288.0f, 36.0f),
			Id = 0
		});

		AttachNode(talkBg);
		AttachNode(speakerBg);
		
		// cursor
		if (this.CursorChoice != TalkCursor.None) {
			var cursorClicky = new ImageNode {
				Size = new Vector2(18.0f, 24.0f),
				Position = new Vector2(614.0f, 104.0f),
				WrapMode = WrapMode.Tile,
				ImageNodeFlags = 0,
				PartId = 0
			};
			cursorClicky.AddPart(new Part {
				TexturePath = "ui/uld/Talk_hr1.tex",
				TextureCoordinates = this.CoordinatesForCursor(),
				Size = new Vector2(16.0f, 24.0f),
				Id = 1
			});
			AttachNode(cursorClicky);
		}
	}

	private void DrawText() {
		var talkText = new TextNode {
			Size = new Vector2(556.0f, 90.0f),
			Position = new Vector2(62.0f, 42.0f),
			TextColor = this.TextColorForBg(),
			// Various font types are available, some fonts only have glyphs for numbers
			FontType = FontType.Axis,
			// For this example, we have a big textblock that we want to multiline and wordwrap
			TextFlags = TextFlags.WordWrap | TextFlags.MultiLine | TextFlags.OverflowHidden,
			// Default fontsize is 12, we want this to be a little bigger
			FontSize = 14,
			// Vertical spacing between lines not including character height, only needed because we are multiline
			LineSpacing = 18,
			// It's important to set the string last, as it will use the above parameters to set the style
			String = this.Dialog
		};
		var speakerText = new TextNode {
			Size = new Vector2(300.0f, 36.0f),
			Position = new Vector2(60.0f, 2.0f),
			TextColor = KnownColor.White.Vector(),
			FontType = FontType.Axis,
			FontSize = 18,
			AlignmentType = AlignmentType.Left,
			TextFlags = TextFlags.Edge | TextFlags.Ellipsis,
			String = this.Speaker
		};

		AttachNode(talkText);
		AttachNode(speakerText);
	}

	private Vector4 TextColorForBg() => this.BgChoice is not (TalkBackground.Echo or TalkBackground.Computer or TalkBackground.Narration) ? KnownColor.Black.Vector() : KnownColor.White.Vector();

	private Vector2 CoordinatesForBg() => this.BgChoice switch {
		TalkBackground.Basic => new Vector2(0, 144*0),
		TalkBackground.Thought => new Vector2(0, 144*1),
		TalkBackground.Echo => new Vector2(0, 144*2),
		TalkBackground.Computer => new Vector2(0, 144*0),
		TalkBackground.Yell => new Vector2(0, 144*1),
		TalkBackground.Parchment => new Vector2(0, 144*2),
		TalkBackground.Dragonspeak => new Vector2(0, 144*3),
		TalkBackground.Linkpearl => new Vector2(0, 144*4),
		TalkBackground.Narration => new Vector2(0, 144*5),
		_ => new Vector2()
	};

	private Vector2 CoordinatesForCursor() => this.CursorChoice switch {
		TalkCursor.Pin => new Vector2(288, 0),
		TalkCursor.Loop => new Vector2(306, 0),
		_ => new Vector2()
	};
}
