using System.Drawing;
using System.Numerics;

using Dalamud.Interface;

using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Addon;
using KamiToolKit.Classes;
using KamiToolKit.Extensions;
using KamiToolKit.NodeParts;
using KamiToolKit.Nodes;

namespace KamiToolKitDemo.Custom;

/*
 * ui/uld/Talk_hr1.tex
 * - speaker box: part 0; 0,0; 288x36
 * - cursor: part 1; 288,0; 16x24
 * - circler: part 2; 306,0; 16x24
 * ui/uld/Talk_Basic_hr1.tex
 * - 0,0 (part ID 1); 0,144 (part ID 2); 0,288 (part ID 3) for basic
 * ui/uld/Talk_Other_hr1.tex
 * - 6 part IDs for other
 * - 544x144 dimensions
 */

public class TalkboxAddon : NativeAddon {
	private SimpleComponentNode mainContainerNode = null!;
	protected override unsafe void OnSetup(AtkUnitBase* addon) {
		AttachNode(mainContainerNode = new SimpleComponentNode {
			Position = ContentStartPosition,
			Size = ContentSize,
		});
		var talkBg = new ImageNode {
			// This size doesn't have to match the part size, they will be stretched to fit
			Size = new Vector2(544.0f, 144.0f),

			// Mode 2 will stretch the parts to fit our current size
			WrapMode = WrapMode.Stretch,

			// Clear image flags, by default autofit is set which will stretch the entire texture over our node, this is not what we want here
			ImageNodeFlags = 0,

			// Set a default part id, this will be the part that shows first
			PartId = 0,
		};
		// Allocate a part
		talkBg.AddPart(new Part {
			TexturePath = "ui/uld/Talk_Basic_hr1.tex",
			TextureCoordinates = new Vector2(0.0f, 0.0f),
			Size = new Vector2(544.0f, 144.0f),
			Id = 0,
		});
		AttachNode(talkBg);
		var cursorClicky = new ImageNode {
			Size = new Vector2(16.0f, 24.0f),
			Position = new Vector2(400.0f, 80.0f),
			WrapMode = WrapMode.Stretch,
			ImageNodeFlags = 0,
			PartId = 1
		};
		cursorClicky.AddPart(new Part {
			TexturePath = "ui/uld/Talk_Basic_hr1.tex",
			TextureCoordinates = new Vector2(288.0f, 0.0f),
			Size = new Vector2(16.0f, 24.0f),
			Id = 1
		});
		AttachNode(cursorClicky);
		
		var speakerBg = new NineGridNode {
			Size = new Vector2(288.0f, 36.0f),
			Position = new Vector2(18.0f, 0.0f),
			TopOffset = 0.0f,
			LeftOffset = 50.0f,
			RightOffset = 1.0f,
			BottomOffset = 0.0f,
		};
		speakerBg.AddPart(new Part {
			TexturePath = "ui/uld/Talk_hr1.tex",
			TextureCoordinates = new Vector2(0.0f, 0.0f),
			Size = new Vector2(288.0f, 36.0f),
			Id = 0
		});
		AttachNode(speakerBg);
		
		var textNode = new TextNode {
			Size = new Vector2(556.0f, 90.0f),
			Position = new Vector2(62.0f, 42.0f),
			TextColor = KnownColor.Black.Vector(),
			
			// Various font types are available, some fonts only have glyphs for numbers
			FontType = FontType.Axis,
			
			// For this example, we have a big textblock that we want to multiline and wordwrap
			TextFlags = TextFlags.WordWrap | TextFlags.MultiLine,
			
			// Default fontsize is 12, we want this to be a little bigger
			FontSize = 14,
			
			// Vertical spacing between lines not including character height, only needed because we are multiline
			LineSpacing = 18,
			
			// It's important to set the string last, as it will use the above parameters to set the style
			String = "Woahhhhh what if there was a rabbit in my computer how fucked up would that be woahhhhhhh"
		};
		AttachNode(textNode);
		var speakerNode = new TextNode {
			Size = new Vector2(300.0f, 36.0f),
			Position = new Vector2(60.0f, 2.0f),
			TextColor = KnownColor.White.Vector(),
			
			// Various font types are available, some fonts only have glyphs for numbers
			FontType = FontType.Axis,
			
			// Default fontsize is 12, we want this to be a little bigger
			FontSize = 18,
			
			// Vertical spacing between lines not including character height, only needed because we are multiline
			LineSpacing = 18,
			
			// It's important to set the string last, as it will use the above parameters to set the style
			String = "bunugy"
		};
		AttachNode(speakerNode);
		
	}
}
