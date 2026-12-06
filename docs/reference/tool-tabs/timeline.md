---
title: "Timeline"
description: "Explains the role of the Timeline tab and its main operations."
sidebar_position: 1
---

# Timeline

Use this tab to **arrange and edit the elements in a scene along the time axis**.
You can add, move, split, and group elements on each layer. The tab also lets you control the playback position and manage the frame cache and markers.

## Tab characteristics

- **Open by default**: Yes
- **Allow multiple instances**: No

## How to open

Open it from the menu bar via **View → Tools → Timeline**.

![Timeline with a playhead and elements on two layers](_images/timeline.png)

## Layout

- **Timeline scale (top)**: The time-axis ruler. Shows the playback position, scene start/end bars, markers, and the frame cache.
- **Toolbar (above the layer headers)**: Buttons for the **Razor Tool**, **Slip Tool**, **Roll Tool**, and **Slide Tool** on the left, and for **Ripple Edit** and **Snap** on the right. See [Editing modes](#editing-modes).
- **Layer headers (left)**: Toggle each layer's lock / video mute / audio mute / solo state, and change its color and name.
- **Timeline panel (center)**: The work area where elements are laid out across time and layers.

You can drag the splitters between the columns to change their widths.

## Working with elements

### Placing, moving, and resizing

- Drag an element's body to move it across layers or along the time axis.
- Hover near the left or right edge of an element to resize it (drag the edge to change the start time or duration).
- Hold **`Alt`** while dragging an element's body to drop a **duplicate** at the new position; the original stays in place.
- If an element is so small that only the resize handles are visible, hold **`Ctrl`** while dragging to move it without resizing.
- While dragging, the edges snap to other elements, the scene start/end, the playhead, the timeline origin, and markers. When none of them is near, they snap to the lines of the **BPM Grid** that show at the current zoom. Hold **`Alt`** during a drag to ignore snapping. Toggle snapping with the **Snap** button above the layer headers or from the empty-area right-click menu (**Snap**).
- While you drag an edge, or slip, roll, or slide an element, its filmstrip and waveform keep their scale and show the frames and sound at the new position instead of stretching.

### Selection

- Click an element to select it; `Ctrl` (or `Cmd` on macOS) + click to add to or remove from the selection.
- Clicking one of several selected elements selects it alone when you release the button, while dragging it moves the whole selection. A press becomes a drag only after the pointer moves 3 pixels, so a click does not nudge an element.
- `Shift` + click selects every element in the span from the element you last clicked to the one you click, on the layers between them. `Ctrl + Shift` + click (`Cmd + Shift` on macOS) adds that span to the selection.
- `Ctrl` (`Cmd`) + drag on an empty area to select with a rectangular marquee. `Shift` + drag adds the elements in the marquee to the current selection.
- `Ctrl + A` (`Cmd + A`) selects every element, and `Ctrl + Shift + A` (`Cmd + Shift + A`) clears the selection.

When **Move the playhead with a click on the timeline** is turned off in the [Editor settings](../../settings/editor.md#move-the-playhead-with-a-click-on-the-timeline), a click on the timeline leaves the playhead where it is, and a plain drag on an empty area selects elements. The playhead then moves from the ruler, or by dragging its line, where the cursor shows that it can be taken.

#### Selecting several elements at once {/* #select-multiple */}

The **Select Multiple** submenu, in the right-click menu of an element or of an empty area, selects elements by where they are. It measures from the point you right-clicked: its time, and the layer of the element or of the empty area.

- **Select All** / **Deselect All**: the same as `Ctrl + A` / `Ctrl + Shift + A` (`Cmd` on macOS).
- **Elements in the Same Group**: the elements grouped with the element you right-clicked, or, from an empty area, with the selected elements. It is unavailable when none of them is in a group.
- **Elements on the Same Layer**: every element on the layer.
- **Elements at This Position (All Layers)**: the elements on any layer that span the time.
- **Preceding Elements** / **Following Elements**: the elements on the layer that start at or before the time, or that end after it.
- **Preceding Elements on All Layers** / **Following Elements on All Layers**: the same on every layer.
- **Invert Selection**: selects the elements that are not selected, and deselects the rest.

Each command replaces the selection, and it includes locked elements. Commands that edit the selection then leave a locked element alone as usual.

### Keyboard shortcuts

| Action | Windows / Linux | macOS |
|------|------|------|
| Copy | `Ctrl + C` | `Cmd + C` |
| Cut | `Ctrl + X` | `Cmd + X` |
| Paste | `Ctrl + V` | `Cmd + V` |
| Duplicate selected elements | `Ctrl + D` | `Cmd + D` |
| Select all / deselect all | `Ctrl + A` / `Ctrl + Shift + A` | `Cmd + A` / `Cmd + Shift + A` |
| Zoom in / out around the playhead | `Ctrl + =` / `Ctrl + -` | `Cmd + =` / `Cmd + -` |
| Reset zoom | `Ctrl + 0` | `Cmd + 0` |
| Fit the whole scene / the selected elements to the view | `F` / `Shift + F` | `F` / `Shift + F` |
| Delete selected elements | `Delete` or `Ctrl + Delete` | `Back` or `Cmd + Back` |
| Split by current frame | `Ctrl + K` | `Cmd + K` |
| Toggle group / ungroup | `Ctrl + G` | `Cmd + G` |
| Rename element | `F2` | `Enter` |
| Snap scene start time to current frame | `[` | `[` |
| Snap scene end time to current frame | `]` | `]` |
| Switch to Razor Tool | `C` | `C` |
| Switch to Slip Tool | `S` | `S` |
| Switch to Roll Tool | `R` | `R` |
| Switch to Slide Tool | `D` | `D` |
| Exit the current tool mode | `V` or `Esc` | `V` or `Esc` |
| Toggle Ripple Edit | `B` | `B` |
| Close gap after the selected element | `;` | `;` |
| Close all gaps | `Shift + Alt + ;` | `Shift + Alt + ;` |
| Go to next gap | `Shift + ;` | `Shift + ;` |
| Go to previous gap | `Alt + ;` | `Alt + ;` |
| Add / remove marker | `M` | `M` |
| Nudge element 1 frame left / right | `,` / `.` | `,` / `.` |
| Nudge element 10 frames left / right | `Shift + ,` / `Shift + .` | `Shift + ,` / `Shift + .` |
| Nudge element 1 second left / right | `Alt + ,` / `Alt + .` | `Alt + ,` / `Alt + .` |

You can also rename an element by double-clicking its body. Double-clicking a shared boundary or a transition performs a transition operation instead. The former **Exclude** command has been merged into **Delete**.

### Playback and playhead navigation

| Action | Windows / Linux | macOS |
|------|------|------|
| Play / pause | `Space` | `Space` |
| Step one frame back / forward | `←` / `→` | `←` / `→` |
| Jump to start / end | `Home` / `End` | `Cmd + ←` / `Cmd + →` |
| Shuttle backward / stop / forward | `J` / `K` / `L` | `J` / `K` / `L` |
| Shuttle backward / forward (fine) | `Shift + J` / `Shift + L` | `Shift + J` / `Shift + L` |
| Toggle loop playback | `/` | `/` |
| Previous / next marker | `Ctrl + ←` / `Ctrl + →` | `Alt + ←` / `Alt + →` |
| Previous / next keyframe (selected element) | `Ctrl + Shift + ←` / `Ctrl + Shift + →` | `Cmd + Shift + ←` / `Cmd + Shift + →` |

Press **`J`** / **`L`** to shuttle backward / forward — press again to go faster — and **`K`** to stop; add **`Shift`** for finer speed steps. Toggle looped playback with **`/`**.

Press **`G`**, or click the current time on the preview, to type an exact position for the playhead (**Goto timecode**), then press `Enter`. It accepts a timecode (`hh:mm:ss:ff`, also with `;` before the frames), a time (`hh:mm:ss.fff` or `mm:ss.fff`), an absolute frame (`#120` or `120f`, or just `120` while times show as frame numbers), a relative offset (`+5s`, `-10f`, `+2m`), or a marker-name prefix (`@intro`). At 29.97 and 59.94 fps a timecode counts its frames in drop-frame. Times show in the [time display format](../../settings/editor.md#time-display-format).

### Command palette

Press **`Ctrl + Shift + P`** (`Cmd + Shift + P` on macOS) to open a searchable command palette that lists the available editor and tool-tab commands, so you can find and run an action — and see its shortcut — without hunting through the menus.

Commands can ask for text or a selection inside the palette. For example, open a recent project, change the theme, or rename the selected element. Rename, split at the current frame, and save as a template can run for the selected element even when the Timeline tab is closed. With the tab closed, saving as a template takes the selection the editor keeps, with each element's group.

### Element right-click menu

- Toggle **Enable Element**
- Toggle **Lock** (a locked element cannot be moved, trimmed, split, or deleted)
- **Editing Mode** submenu: the same tool modes and **Ripple Edit** as in the [empty-area menu](#right-click-menu-on-empty-area)
- **Split** / **Split by Current Frame**
- **Auto Split by Silence…** (for elements with audio; opens the [Auto Split by Silence](./silence-split.md) tab)
- **Estimate BPM…** (for elements with audio): estimates the tempo and the first beat from up to the first 60 seconds of the element's audio, and applies them to the **BPM Grid** when you confirm
- **Detect Cuts…** (for elements with video): opens a tab that finds the shot changes in the element, then splits the element or adds markers at them
- **Cut** / **Copy** / **Duplicate** / **Delete**
- **Rename…**
- **Change to Original Length** (restore media elements and the like to their original duration)
- **Add Marker** (a marker on the element moves with it)
- **Select Multiple** submenu (see [Selecting several elements at once](#select-multiple))
- **Group Selected Elements** / **Ungroup Selected Elements**
- **Change Color…**
- Toggle **Disable Thumbnails**
- **Track Matte** submenu (see [Track mattes](#track-mattes))
- **Transition** submenu: **Start Transition** / **End Transition**
- **Save as Template…** (see [Saving elements as a template](#saving-clips-as-a-template))
- **Send to Agent** (passes the element, or the selected elements, to the Agent tab's message box)
- **Animation** submenu: **Show All** and each property that has keyframes, to open or close its inline lane, then **Finish Editing** / **Bring to the Top** (see [Inline animation editing](#inline-animation-editing))

## Element transitions {/* #clip-transitions */}

Right-click an element and choose **Transition → Start Transition** or **End Transition** to open the [Transition](./transition.md) tab. If that edge has no transition, this adds a cross dissolve. Double-click a shared boundary between adjacent elements on the same layer to add a cross dissolve, or double-click an existing transition ramp to edit it. Drag a ramp's handle to adjust its duration.

## Track mattes

A track matte uses another layer's alpha or luminance to decide which parts of an element show. For example, a hidden text element can cut lettering out of a video, and an animated source updates with each frame.

1. Right-click the element to mask and open **Track Matte**.
2. Choose a mode: **Alpha**, **Luma**, **Inverted Alpha**, or **Inverted Luma**. **None** (the default) turns the matte off.
3. Under **Source Layer**, choose **Layer Above** (the default), **Layer Below**, or a specific layer. Choosing a source while the mode is **None** switches the mode to **Alpha**. Choosing **None** as the source turns the matte off.
4. To keep the source from drawing, right-click the source element and turn off **Track Matte → Show in output**.

How the source is chosen:

- **Layer Above** and **Layer Below** use the nearest layer in that direction that has an element at the current frame. They skip empty layers, so the source changes as elements begin and end.
- A specific layer stays selected when you reorder layers.

When there is no source element at a frame, **Alpha** and **Luma** show nothing and the inverted modes show the whole element.

A matte source ignores **Solo** and **Show in Output**, but a layer with **Video** (video mute) on supplies nothing. **Show in Output** affects the picture only, so a hidden element's audio still plays. The masked element keeps its blend mode against the layers below it.

An element with a matte shows its source on the timeline: **↑** for the layer above, **↓** for the layer below, or an arrow and a layer number such as **↑ 3** for a specific layer. All of these settings are recorded in the undo history and are unavailable on a locked element.

## Saving elements as a template {/* #saving-clips-as-a-template */}

**Save as Template…** saves the elements **Copy** would take, which are the selection plus every group it touches. A single element saves on its own. Several elements save as one template, which the [Files](./file-browser.md) tab identifies as **Multiple Elements**.

Add it with **Add from Template**, from the Library, or by dropping the template file. Beutl recreates every element with new IDs and keeps their relative start times, layers, names, lengths, and groups as one undo step. If the requested place is taken, the elements go to the nearest free place together; a locked requested layer refuses the template. Elements that overlap on one layer stay overlapped. A matte that names its source layer moves with the set, so it keeps the same source.

**Add from Template** groups the templates into submenus by the folder they are in under the `templates` folder, such as the folder a [package](../../get-started/packages.md) installed, which shows the package's name. Templates saved directly in `templates` follow the submenus, and when every template is in one folder the menu stays flat. The **Apply Template** and **Add from Template** menus of the property editors group templates the same way. The command palette lists every template in one list, with its folder beside it.

## Editing modes

Choose a tool mode with its button above the layer headers, from the **Editing Mode** submenu in the empty-area right-click menu, or with one of the keyboard shortcuts above. Only one tool mode can be active at a time. While a mode is active, its button is lit and the timeline shows a border in the same color; click the button again, or press `V` or `Esc`, to return to the normal selection tool. Point at a button to see its name, its current key, and what it does.

- **Razor Tool** (`C`): Click an element to split it at that position.
- **Slip Tool** (`S`): Drag an element to shift its source-media window (in/out points) without moving the element on the timeline.
- **Roll Tool** (`R`): Drag an element edge to move the boundary with its neighbor while preserving the total length.
- **Slide Tool** (`D`): Drag an element to move it while the neighboring elements compensate, preserving the total length.

### Ripple Edit

**Ripple Edit** (`B`) is an on/off setting, not a tool mode. Turn it on or off with its button above the layer headers, from the **Editing Mode** submenu, or with `B`. It stays enabled until you turn it off, and Beutl remembers its state between sessions. When enabled, the following operations shift later elements on the same layer to close (or open) the resulting space:

- **Delete** / **Cut**
- Trimming an element's edge

Locked layers stay in place. A locked element acts as an anchor, so the ripple does not propagate past it.

## Closing and navigating gaps

Empty spaces between elements on the same layer are treated as **gaps**. Use the **Gaps** submenu in the empty-area right-click menu or the keyboard shortcuts below:

- **Close Gap**: closes one gap. The menu command uses the gap at the right-click position; the shortcut (`;`) uses the gap after the selected element. The elements move by exactly the gap's width. If an element would then overlap a locked element, nothing moves and Beutl shows **There are no gaps to close**.
- **Close All Gaps** (`Shift + Alt + ;`): closes every gap on every layer. Locked layers are skipped. A locked element stops the shift: nothing moves across it, the gaps after it close towards it, and a gap stays open if closing it would overlap a locked element.
- **Go to Next Gap** (`Shift + ;`) / **Go to Previous Gap** (`Alt + ;`): moves the playback position to the next or previous gap from the current frame.

## Locking, muting, and soloing

### Locking elements

Use **Lock** in an element's right-click menu to lock or unlock it. A locked element appears semi-transparent with a lock icon and cannot be moved, trimmed, split, renamed, or deleted. It also acts as an anchor for ripple and gap operations.

### Layer toggles

Each layer header includes four toggle buttons:

- **Lock**: locks every element on the layer. Locked layers are also excluded from ripple and gap operations.
- **Video** (video mute): the layer is skipped when compositing video; its audio still plays.
- **Audio** (audio mute): the layer is skipped when compositing audio; its video is still shown.
- **Solo**: when at least one layer is soloed, layers that are not soloed are neither shown nor heard. You can solo multiple layers at the same time.

## Element warnings {/* #element-warnings */}

An element that needs your attention shows an icon before its name. Point at the element to read what the icon is about.

- An outlined warning sign means that part of the element could not be loaded, so the element is read-only. See [Recovering damaged elements](../../get-started/edit-element.md#recovering-damaged-elements).
- A document with an error mark means that the element holds data this build of Beutl cannot show, such as an object from an extension that is not installed, data that failed to load, or Beutl 1.x content that was not migrated. The tooltip lists each kind with how many there are. Open the [Undisplayable data](./undisplayable-data.md) tab to see each item; its **Locate** button selects the element and scrolls the timeline to it.
- A filled warning sign means that an object which takes in elements from the layers below it, such as **Group**, **Decorator**, **Time Controller**, **2D Drawable**, **3D Scene**, or **Sound Group**, has nothing to take in. It has no children of its own, and no element of the kind it needs (visual, 3D, or audio) overlaps it in time on the layers its [portal](../library/portal/portal-object.md) covers. The tooltip says what the object needs: place such an element on a layer below so that the two overlap, and add or enable a portal before the object, with a **Count** that reaches that layer. When the timeline is zoomed out so far that the element is drawn as a narrow block, a small mark on its top edge shows this warning.

## Working in the timeline panel

### Mouse wheel

- Wheel scrolls along the time axis.
- `Ctrl` (`Cmd`) + wheel zooms in and out.
- `Shift` + wheel scrolls vertically.
- A pinch on a trackpad, or on a precision touchpad on Windows, zooms in and out too, over the tracks or the ruler.

Zooming with the wheel or a pinch keeps the time under the pointer in place.

### Fitting the view {/* #fit-the-view */}

**Fit All** (`F`) zooms and scrolls so the whole scene, from its start to its end, fills the width of the timeline. **Fit Selection** (`Shift + F`) does the same for the selected elements, from the first start to the last end, and also scrolls to the topmost selected layer when it is out of view; it is unavailable while nothing is selected. Both are at the top of the **Zoom** submenu in the empty-area right-click menu, and in the command palette.

### Right-click menu on empty area

- **Editing Mode** submenu: toggle **Razor Tool** / **Slip Tool** / **Roll Tool** / **Slide Tool** / **Ripple Edit**
- **Add Element** / **Add from Template** (pick from items registered in the library)
- **Add Adjustment Layer** (adds a [Backdrop](../library/drawables/sources/backdrop.md)-based element; filter effects you add to it apply to the layers below it)
- **Paste** (elements, files, or images on the clipboard). When nothing can be pasted, for example onto a locked layer or before the project is saved, the timeline says why.
- **Set Start Time** / **Set End Time** (snap to the click position)
- **Gaps** submenu: **Close Gap** (the gap at the click position) / **Close All Gaps** / **Go to Next Gap** / **Go to Previous Gap**
- **Select Multiple** submenu (see [Selecting several elements at once](#select-multiple))
- Toggle **Automatically Adjust Scene Duration**
- Toggle **Snap**
- **Scene settings** (open the Scene settings tab)
- **BPM Grid…** (configure BPM, beat, and offset)
- **Zoom** submenu: **Fit All** / **Fit Selection** (see [Fitting the view](#fit-the-view)), then 200% / 170% / 150% / 120% / 100% / 70% / 50% / 20%

### Drag and drop

- Drop an item from the Library (drawables, templates, etc.) to add an element.
- Drop a transition from the Library onto an element to set it on the element's edge nearer the pointer.
- Drop a file (image, including [SVG](../library/drawables/sources/image.md), video, audio, or template JSON) to add an element.
- Drop several files to add them all in one undo step. They line up one after another from the drop point, in name order with numbers in order (`1`, `2`, `10`). Sound-only files go on a layer of their own from the same frame, so background music runs under the pictures. Files that no decoder can open are left out.
- Drop a subtitle file (SRT, WebVTT, or ASS/SSA) to add one text element per cue at the times the file gives, on new layers above the scene. See [Subtitle files](#subtitle-files).

### Subtitle files {/* #subtitle-files */}

A dropped subtitle file becomes one text element per cue, named after the file. Cues that overlap in time go on separate layers, and locked layers are skipped. One undo removes the whole drop. Files written by Windows subtitle tools also read correctly: UTF-16 with a byte order mark, and the system's legacy code page.

When you have saved [templates](#saving-clips-as-a-template) that hold text, a **Text template** menu opens where you dropped the file. Click **Default** or a template to add the elements; press `Esc` or click elsewhere to give up the whole drop. The template you chose last comes first, under the pointer. A template can be a saved text object, an element, or several elements:

- Every text object in the template takes the cue's text, including those inside a drawable group.
- A single element follows the cue's start and length and keeps its position.
- In a set of elements, elements as long as a text element fit the cue with it, like a band behind the text. Other elements, such as a flourish, keep their length and lose only what would outlast the cue. A set keeps its relative layers, groups, and track mattes.

To export subtitles, choose **File → Export Subtitles…**. It exports the selected elements, or the text elements on the layers you choose, as SRT, ASS, or WebVTT. Each text element becomes one cue timed by its start and end on the timeline; elements without text are skipped, and Beutl's styling is not exported.

## Inline animation editing

This feature shows a property-specific lane directly under an element so you can edit keyframe animations on the timeline without opening the Graph Editor tab.

### Keyframe marks on elements {/* #keyframe-marks */}

An element marks the time of each of its keyframes with a small diamond along its bottom edge. The marks cover every animated property of the element, including those of its transforms, brushes, and effects, and they follow the keyframes as you add, move, or remove them. Keyframes that would be drawn too close together share one diamond, so a zoomed-out element stays readable. To edit the keyframes, open their lanes from the element's **Animation** submenu.

### Opening and closing

- Click the **vertical three-dot menu (⋮)** to the right of a property and choose **Edit Animation in Inline View** to add an inline lane below that element.
- Or right-click the element and open **Animation**. The submenu lists each property of the element that has keyframes, by its path, such as `Rectangle › Fill › Opacity`. Click a property to open its lane, or to close the lane when it is open, and click **Show All** to open a lane for every one. An element without keyframes shows **No animations**, and on a locked element the items are unavailable.
- The same property's animation cannot be opened inline twice at once.
- Close it with the **× button** in the inline lane's header (the property's animation itself remains).
- The element's right-click menu → **Animation → Finish editing** closes all of that element's inlines at once.

### Inline lane layout

- **Header (layer-header side)**
  - Reorder handle (drag vertically to change the order of inlines within the same element)
  - **× (close)** button
  - **Open** button: open the same animation in the Graph Editor tab
  - Property name text box (read-only)
  - When the layer header column is narrow, the header drops these in steps: the indent below 160 pixels, **Open** below 146, **×** below 116, and the name below 80. The reorder handle stays, and right-clicking it offers the hidden actions, **Close** and **Open in Tab**.
- **Timeline side**
  - A border showing the element's frame
  - A **graph of the value** over the element, drawn between the lowest and the highest value its keyframes and easings reach. The value holds before the first keyframe and after the last. A value with several parts, such as a point, a size, a vector, or a color, draws a line for each part, colored as in the Graph Editor. A value the Graph Editor cannot plot shows the **easing curve** between adjacent keyframes instead (drawn upward or downward depending on whether the next value is higher, lower, or the same).
  - A **diamond icon** for each keyframe

### Working with keyframes

- **Left-drag** to change a keyframe's time.
  - While you drag, the keyframe snaps to the playhead, markers, the scene start/end, the timeline origin, the edges of every element, and the keyframes in the other open inline lanes. When none of them is near, it snaps to the lines of the **BPM Grid** that show at the current zoom. It does not snap to the other keyframes in its own lane. Hold **`Alt`** to drag without snapping. Snapping follows the timeline's **Snap** setting.
  - On release, the time is snapped (rounded) to the scene's frame rate.
  - The post-drop value is recorded in the undo/redo history.
- **`Shift` + drag** moves the other keyframes in the same inline along with the dragged one (preserving their relative offsets). The dragged keyframe snaps and the others follow it; add **`Alt`** to move them without snapping.
- Keyframe right-click menu:
  - **Copy** — copies just that keyframe to the clipboard as JSON.
  - **Paste** — pastes at that keyframe's position (if the type doesn't match, only the easing is applied).
  - **Delete** — deletes that keyframe.

### Inline lane right-click menu

Right-clicking an empty area of the lane (not on a keyframe) shows the following:

- **Copy All** — copy this property's entire animation as JSON.
- **Paste** — paste a keyframe or animation at the mouse position.
  - If the clipboard holds a keyframe: insert the keyframe at the mouse position. If a keyframe already exists at the same time, its value and easing are overwritten.
  - If the clipboard holds an entire animation: replace the existing animation in its entirety.
  - If the pasted keyframe's property type doesn't match, only the easing is applied.
- **Delete Animation** — delete this property's animation in its entirety (the property reverts to a static value).

### Drag-and-dropping easings

Dropping a Library easing item onto an inline lane behaves differently depending on the drop position:

- If there is an existing keyframe near the drop position, it **changes that keyframe's easing**.
- If there is no nearby keyframe, it **inserts a new keyframe** at the drop position and applies the specified easing to that transition.

### Reordering and display order

- When multiple inlines are open on the same layer, drag the reorder handle on the header vertically to change the order.
- The element's right-click menu → **Animation → Bring to the top** moves all of that element's inlines to the top of the layer at once.

### Global clock and element clock

When an animation's **Use the Global Clock** is enabled, moving the element does not change where keyframes appear — they are always drawn at the same time position regardless of the element's start time.

## Timeline scale (top ruler)

- Click or drag on the scale to move the playhead.
- The scale's times follow the [time display format](../../settings/editor.md#time-display-format): timecodes by default, or times or frame numbers.
- Drag the red scene start/end bars to change the scene's start time and duration.
- Click a marker on the upper part of the scale to edit it; drag to move it.
- Right-click the frame-cache display along the bottom edge for **Delete All Cached Frames** / **Delete Cached Frame Range** / **Lock Cached Frame Range** / **Unlock Cached Frame Range**.

## Layer headers

- Drag the handle at the left edge up or down to move the layer, with its elements, to another row. A locked layer cannot be moved.
- The height of the layer rows, and of the inline animation lanes under them, is set with **Timeline layer height** in the [Editor settings](../../settings/editor.md#timeline-layer-height): **Small** (the default), **Medium**, or **Large**.
- Toggle **Lock** / **Video** (video mute) / **Audio** (audio mute) / **Solo** with the four buttons (see [Locking, muting, and soloing](#locking-muting-and-soloing)).
- Change the layer color with the color picker.
- Type a layer name in the text box, then press `Enter` or move the focus away. The name moves with its layer when you drag the header to another row, is saved with the scene, and can be undone (**Rename Layer**). Clear the box, or type the row's own number, to remove the name.

## Trackpad haptic feedback

On a macOS trackpad, Beutl gives a haptic pulse when a drag reaches an alignment target:

- **Timeline**: an element move, an edge trim, a slip, roll, or slide trim, or a keyframe drag in an inline lane reaches a new snap target.
- **Preview**: a `Shift` rotation with the transform handles reaches a new 15° step.
- **Number fields**: a [scrub](./element-property.md#scrubbing-number-values) reaches or crosses zero or the property's default value, including each component of a vector.
- **[Node Graph](./node-graph.md)**: a wire snaps to a port it can connect to.

Staying on a target, releasing the drag, keyboard edits, and undo or redo do not repeat the pulse. Beutl has no setting for it; macOS applies your own trackpad feedback settings.

## Auto-scroll during playback

Depending on the **Settings > Editor > Timeline auto-scroll during playback** setting, the timeline scrolls automatically to follow the playback position during playback.

## Related documents

- [Add Elements](../../get-started/add-element.md)
- [Edit Elements](../../get-started/edit-element.md)
- [Keyframes](../../get-started/keyframe.md)
- [Scene settings](./scene-settings.md)
- [Graph Editor](./graph-editor.md)

## Source

- [`TimelineTabExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.cs)
- [`TimelineTabViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/ViewModels/TimelineTabViewModel.cs)
- [`TimelineTabView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/TimelineTabView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/TimelineTabView.axaml.cs)
- [`ElementView.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/ElementView.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/ElementView.axaml.cs)
- [`InlineAnimationLayerViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/ViewModels/InlineAnimationLayerViewModel.cs)
- [`InlineKeyFrameViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/ViewModels/InlineKeyFrameViewModel.cs)
- [`InlineAnimationLayer.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/InlineAnimationLayer.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/InlineAnimationLayer.axaml.cs)
- [`InlineAnimationLayerHeader.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/InlineAnimationLayerHeader.axaml) / [`.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/InlineAnimationLayerHeader.axaml.cs)
- [`InlineEasingGraphControl.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/InlineEasingGraphControl.cs)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) (entry point for the inline view)
- [`LayerHeader.axaml`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/Views/LayerHeader.axaml) / [`LayerHeaderViewModel.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor.Components/TimelineTab/ViewModels/LayerHeaderViewModel.cs) (layer lock / mute / solo)
- [`RippleHelper.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/Services/RippleHelper.cs) (ripple edit)
- [`ElementGapService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/Services/ElementGapService.cs) (gap operations)
- [`ElementSlipService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/Services/ElementSlipService.cs) / [`ElementResizeService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/Services/ElementResizeService.cs) (slip / roll / slide trims)
- [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs)
- [`MainViewExtension.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl/Services/PrimitiveImpls/MainViewExtension.cs)
- [`ElementStructureService.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Editor/Services/ElementStructureService.cs)
- [`Scene.Gaps.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.ProjectSystem/ProjectSystem/Scene.Gaps.cs)
- [`ElementView.TrackMatte.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/TimelineTab/Views/ElementView.TrackMatte.cs) / [`SceneCompositor.TrackMatte.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.ProjectSystem/SceneCompositor.TrackMatte.cs)
- [`TemplateSaving.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/Helpers/TemplateSaving.cs) / [`ElementSet.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.ProjectSystem/ProjectSystem/ElementSet.cs)
- [`NativeHapticFeedback.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Controls/Helpers/NativeHapticFeedback.cs)
- [`FileDropLayout.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/TimelineTab/FileDropLayout.cs) / [`CaptionFileDrop.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/TimelineTab/CaptionFileDrop.cs) (dropped files and subtitle files)
- [`ElementView.SelectBehavior.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/TimelineTab/Views/ElementView.SelectBehavior.cs) / [`TimelineTabViewModel.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/TimelineTab/ViewModels/TimelineTabViewModel.cs) / [`TimelineTabView.PointerInput.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/TimelineTab/Views/TimelineTabView.PointerInput.cs) (selection)
- [`TemplateMenu.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/Helpers/TemplateMenu.cs) (template submenus) / [`InlineAnimationLayerHeader.axaml.cs`](https://github.com/b-editor/beutl/blob/ad47b2bf9c8ac2281839c681a65b3dbe57d44388/src/Beutl.Editor.Components/TimelineTab/Views/InlineAnimationLayerHeader.axaml.cs) (narrow inline headers)
- [`ElementCaptionTemplateAdapter.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor/Services/Captions/ElementCaptionTemplateAdapter.cs) (element templates as subtitle templates)
- [`TimelineSelectionMenu.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/TimelineTab/Views/TimelineSelectionMenu.cs) / [`TimelineTabViewModel.Selection.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/TimelineTab/ViewModels/TimelineTabViewModel.Selection.cs) (Select Multiple)
- [`GotoTimecodeParser.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.ProjectSystem/GotoTimecodeParser.cs) / [`TimeDisplayFormatter.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.ProjectSystem/TimeDisplayFormatter.cs) / [`TimelineScale.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/Views/TimelineScale.cs) (times and the scale)
- [`TimelineTabView.DragDrop.cs`](https://github.com/b-editor/beutl/blob/70d09a97d4491bf6616e248fec809faa58e47db7/src/Beutl.Editor.Components/TimelineTab/Views/TimelineTabView.DragDrop.cs) (drag and drop)
- [`TimelineTabView.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/TimelineTab/Views/TimelineTabView.axaml.cs) / [`NativeScrollInput.Windows.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/Helpers/NativeScrollInput.Windows.cs) (pinch zoom)
- [`TimelineTabView.axaml`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/Views/TimelineTabView.axaml) / [`TimelineTabExtension.Commands.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/TimelineTabExtension.Commands.cs) (toolbar, Zoom submenu, and fitting the view)
- [`SnapHelper.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/SnapHelper.cs) / [`BpmGridLines.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/Helpers/BpmGridLines.cs) / [`InlineKeyFrameViewModel.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/ViewModels/InlineKeyFrameViewModel.cs) / [`TimelineSnapFeedback.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/Views/TimelineSnapFeedback.cs) (snap targets)
- [`ElementView.Animation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/Views/ElementView.Animation.cs) / [`ElementAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/ViewModels/ElementAnimations.cs) / [`ElementKeyFrameMarks.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/Views/ElementKeyFrameMarks.cs) / [`InlineEasingGraphControl.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/Views/InlineEasingGraphControl.cs) (Animation submenu, keyframe marks, and value graphs)
- [`ElementViewModel.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/ViewModels/ElementViewModel.cs) / [`TimelineTabViewModel.FlowInputs.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/ViewModels/TimelineTabViewModel.FlowInputs.cs) / [`FlowInputDiagnostics.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.ProjectSystem/ProjectSystem/FlowInputDiagnostics.cs) (element warnings)
- [`ElementViewModel.Thumbnails.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/ViewModels/ElementViewModel.Thumbnails.cs) (filmstrips and waveforms while dragging)
- [`LayerHeader.axaml.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Editor.Components/TimelineTab/Views/LayerHeader.axaml.cs) (moving a layer)
