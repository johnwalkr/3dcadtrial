# 3dcadtrial

Recreate artefacts of claude 3d cad in onshape

## Summary

A 3D printed fidget with two buttons, A and B. Only one can be down at a time, and a flag in the window shows which one. This project holds Python scripts that create its CAD files: eight printed parts, as STEP and STL files, plus a STEP file of the whole assembly. It also holds the code that makes the same parts in Onshape. The design is plain text, so Git shows every change to a dimension.

![The fidget with A pressed on the left and B pressed on the right](docs/scripts-assembled.png)

[How this was made](#how-this-was-made) tells the story, with my prompts and more pictures.

## Status

The scripts create all eight parts, and the parts match the ones that were printed. The same parts are also in Onshape, once made by script and once with normal sketches and features. The fidget has been printed, assembled and painted, and it works. The one thing to improve is under [Issues](#issues).

## Make the CAD files

This needs Python 3.12 or newer. In a PowerShell terminal in this folder, the first time only:

```powershell
py -3 -m venv .venv
.venv\Scripts\python -m pip install -r requirements.txt
```

Then, each time:

```powershell
.venv\Scripts\python build.py
```

The files go in `build/step` and `build/stl`, each part lying flat the way it is printed. Git ignores the `build` folder, because the scripts can always make it again.

The scripts use [build123d](https://build123d.readthedocs.io), a CAD library for Python.

## Change the design

1. Change a number in `fidget/dimensions.py`. Each one has a comment with the range that the design allows. Smaller details are in the file of the part itself.
2. Run `build.py`, then run the tests.
3. Commit the change with a message that says why.

| File | What it makes |
| :- | :- |
| `fidget/dimensions.py` | The main dimensions, shared by all parts |
| `fidget/back_shell.py` | 1, back shell |
| `fidget/front_shell.py` | 2, front shell |
| `fidget/chassis.py` | 3, chassis |
| `fidget/rocker.py` | 4, rocker with its pin |
| `fidget/button.py` | 5 and 6, buttons A and B |
| `fidget/flag.py` | 7, flag with A, B and its pin |
| `fidget/click_tip.py` | 9, click tip (there is no part 8 any more) |
| `fidget/assembly.py` | How the parts lie to print, and where they go in the case |
| `fidget/letters.py` | The outlines of the letters, so no font is needed |
| `fidget/shapes.py` | Small helpers |
| `onshape/ab-fidget.fs` | The same eight parts, as code for Onshape |

One part is bought: a compression spring, 0.4 mm wire, 4 mm outside, 15 mm long. The rocker needs supports to print.

## Requirements

What this project must do. "Shall" means it must be done; "should" means it is preferred and is done where feasible.

How this list works:

- Each requirement is one row: a tick (✓) when I agree it has been checked in the built project, a Δ when I agree it is only partly met, or a D when it is deprecated (no longer wanted); blank while it has not been checked yet; the requirement, with its number and up to two hashtags for sorting; its category, which is the kind of requirement it is; the rationale, which is why the requirement was made; and the rationale for the tick or D, which is how and when it was checked (and, for a Δ, what is still missing), or why and when it was deprecated.
- The numbers are fixed once given. New requirements are added at the end with the next number. A requirement that is no longer wanted is deprecated: its text is struck through and it is marked D, with the reason and date in its last column, not removed or renumbered.
- Typical categories are UI, coding, data handling and functions. A project can add its own where none of these fits.
- The chart shows those counts over time. Its total is the requirements still wanted: a deprecated requirement leaves the total and is counted on a line of its own.
- The first table counts the requirements in each state. It is updated whenever a requirement is added or its state changes.

![A chart of the requirements over time: one requirement, not checked yet](docs/requirements-chart.svg)

The chart is drawn by a script from every committed version of this README. The script is shared by all my projects and is not kept in this repo.

| State | Mark | Requirements |
| :- | :-: | -: |
| Checked | ✓ | 0 |
| Partly met | Δ | 0 |
| Not checked yet | blank | 1 |
| Deprecated | D | 0 |
| **Total** | | **1** |

| Tick | Requirement | Category | Rationale | Rationale for tick or D |
| :-: | :- | :- | :- | :- |
|  | **R001** Scripts shall create the CAD files of the fidget, with the same dimensions as the printed parts. #cad #fidget | Functions | So the design is version-controllable. |  |

## Block diagram

Each app or program in this project is one box, with its major functions inside it. The arrows show which apps talk to each other and what passes between them.

```mermaid
flowchart LR
    subgraph APP1[Scripts in this project]
        A1[Main dimensions]
        A2[One script per part]
        A3[build.py]
        A1 --> A2 --> A3
    end
    subgraph APP2[QIDI Studio]
        B1[Slice and print]
    end
    subgraph APP3[Onshape]
        C1["A/B fidget feature"]
        C2["Parametric version, not linked to this project"]
    end
    A3 -- STEP or STL files --> B1
    F1["onshape/ab-fidget.fs"] -- FeatureScript code, pasted in --> C1
```

## How this is tested

Run `.venv\Scripts\python -m pytest`. It takes about 20 seconds.

| Check | What it is | What it shows | Kept in the project? |
| :- | :- | :- | :- |
| Same as printed | Compares each part with the STEP file it was printed from, in `tests/reference` | Every corner and edge is within 0.002 mm, and the volume within 0.01 mm³ | Yes |
| No overlaps | Moves the buttons from A to B in five steps and looks for parts that share space | The parts fit together and can move, on paper | Yes |
| Flag turn | Works out how far the flag turns | It turns exactly 90 degrees between A and B | Yes |

"Same as printed" fails when you change a dimension on purpose, and names the parts that changed. When you are happy with the new version, copy those parts from `build/step` to `tests/reference` and commit them.

These checks are about shape only. They do not check strength or feel, so have someone qualified check a changed design before you rely on it.

## How this was made

I made the fidget with Claude, an AI from Anthropic, in three stages in December 2026. First we designed it online, then it was written again as the scripts in this project, and then it was built in Onshape, once by script and once with normal sketches and features. I decided what to make, answered questions, printed the parts and said what to change. Claude (Opus 5.6) did the modelling and wrote most of the code and text, including this README.

This 50-second video shows the whole process. The forces in it are simulated, not measured. Select the picture to open it:

[![The last frame of the video: the 3D model, the print, the Python parts and the Onshape parts side by side](docs/design-process.jpg)](docs/design-process.mp4)

### 1. Designed online

The design was made in a claude.ai project, in an online CAD tool there called 3D Builds. Claude wrote each part as a short text file with named dimensions, and the tool turned those files into solid parts that I could turn around and press on screen.

![The fidget in the online tool, with A pressed on the left and B pressed on the right](docs/online-design.jpg)

*The online design. The parts are printed in white, and the letters are sunk so they can be painted.*

A see-saw inside, the rocker, joins the two buttons, so one goes down only when the other comes up. A pin on the rocker turns the flag a quarter turn, which brings A or B into the window. A spring pushes a small tip against a ridge on the rocker, which gives the click.

What I asked for, in short:

| Step | My prompts, summarised | What came out |
| :- | :- | :- |
| Idea | A 3D printed fidget that I assemble from several parts and that fits in my hand. Two buttons, A and B, that work like radio buttons, and a mechanism that shows a flag reading A or B. | The rocker, the buttons and the flag behind a window |
| Limits | For a QIDI Q1 Pro with a 0.4 mm nozzle. Only common hardware. The case presses together without fasteners. | Gaps set for that printer, and snap legs in place of screws |
| Confidence | An assembly drawing, a simulation where I can press the buttons, graphs of force and friction, and a short movie of why it should work. "8N is a lot" for a button press. | A drawing, a force simulation and a movie. The calculated press came down to about 3 N with grease and 4 N dry |
| First print | Everything in white ABS, with sunk letters that I paint green and red. STEP files for all parts. | The first eight parts, which printed well |
| Redesign | The hardware store had no steel pins, and I doubted that pins would stay put in thin parts. Build the pins into the parts, print the ball as well, and don't make me reprint the rest. | A rocker with its own pin, one flag with both letters and its own pin, and a click tip in place of the ball |
| Second print | It worked well, so make one print file with everything and start it. | A complete second fidget, sent to the printer from QIDI Studio |

The assembly drawing, updated for the redesign with built-in pins. It has three sheets, also as a [PDF](docs/assembly-drawing.pdf). The dimensions are model sizes, not measurements of the printed parts.

Sheet 1, the outside from each side, with the main dimensions:

![Sheet 1 of the assembly drawing: top, front, right, back and isometric views with dimensions](docs/assembly-drawing-1.png)

Sheet 2, the parts pulled apart, the parts list and a cut through the snap legs:

![Sheet 2 of the assembly drawing: exploded view with numbered parts, parts list and snap leg section](docs/assembly-drawing-2.png)

Sheet 3, the mechanism, cuts through the click, the assembly steps and the gaps between parts:

![Sheet 3 of the assembly drawing: the mechanism with A down, two sections, assembly steps and a table of fits](docs/assembly-drawing-3.png)

The complete second print, still in the printer. The outlines around some parts are brims, which hold them to the plate and are removed afterwards. Two of the three click tips are spares:

![The printed parts on the plate inside the 3D printer](docs/photo-in-printer.jpg)

The eight parts cleaned up, with the spring:

![The eight printed parts and the spring, laid out on a table](docs/photo-parts.jpg)

Two assembled fidgets, unpainted on the left and painted on the right. Note: I painted the colours the wrong way around. A should be green and B red, as in the drawn pictures:

![An unpainted white fidget next to one with a grey case and a red A](docs/photo-assembled.jpg)

Both of them working:

[![Pressing the buttons of the unpainted and the painted fidget](docs/video-assembled.webp)](docs/video-assembled.mp4)

*Select the moving picture to open the [video with sound](docs/video-assembled.mp4).*

### 2. Written as scripts

My prompt was: "Can you make scripts or something there to created the cad files of the same dimensions in a version-controllable way?"

Claude wrote each part again in Python with build123d, from the text files of the online design. Three choices matter for later changes:

- The main dimensions are in one file, and the other sizes are worked out from them or are in the file of the part.
- The letters are stored as outlines instead of taken from a font, so they come out the same on every computer.
- The STEP files that I printed from are kept in `tests/reference`, and a test compares every new part with them.

That comparison was useful straight away. In the first version, the snap legs of the front shell pointed the wrong way, and the test caught it.

This is what the scripts make:

![The eight parts from the scripts, lying the way they are printed](docs/scripts-parts.png)

*The eight parts, lying the way they are printed.*

![The assembled fidget from the scripts, with A pressed on the left and B pressed on the right](docs/scripts-assembled.png)

*The parts put together by `fidget/assembly.py`, with A pressed and with B pressed. The pictures and the animation below were drawn from the scripts' parts; the letters are coloured to show the paint.*

![The scripts' parts moving from A to B and back, closed on top and open below](docs/scripts-motion.gif)

*The scripts' parts switching from A to B and back. The closed fidget is on top. Below it, the front shell and the chassis are hidden. The spring is not shown, because it is a bought part. An animation of the Onshape version is [further down](#3-built-in-onshape-by-script).*

And this is what `build.py` prints:

```text
1-back-shell                68.00 x 51.70 x 18.60 mm
2-front-shell               68.00 x 51.70 x 19.90 mm
3-chassis                   62.70 x 49.05 x  2.70 mm
4-rocker-with-pin           44.40 x 34.50 x 14.60 mm
5-button-A                  16.00 x 52.03 x  8.00 mm
6-button-B                  16.00 x 52.03 x  8.00 mm
7-flag-A-and-B-with-pin     27.60 x 27.60 x  7.50 mm
9-click-tip                  4.00 x  3.70 x  2.80 mm
Saved in ...\3dcadtrial\build
```

### 3. Built in Onshape by script

My prompt was to use another agent to make the same files in the Part Studio that I had open in Chrome, and to say whether it is better to work there directly or to set up an MCP server.

Claude wrote the fidget in FeatureScript, Onshape's own programming language, instead of drawing it with the mouse. One custom feature, "A/B fidget", makes all eight parts. It has settings for 21 dimensions, for which button is pressed, and for showing the parts assembled or laid out to print.

**Note:** the parts were made by scripting in Onshape's Feature Studio, not by drawing sketches by hand.

![The FeatureScript code of the fidget in Onshape's Feature Studio](docs/onshape-feature-studio.png)

*The start of the script in the Feature Studio.*

![The Part Studio, with the A/B fidget feature, its mate connectors and the eight parts](docs/onshape-part-studio.png)

*What the script makes in the Part Studio: one feature with all eight parts. The round symbols are the mate connectors, the joint positions that the moving assembly uses.*

![The assembled fidget in Onshape, with the feature and parts lists](docs/onshape-assembled.png)

*The fidget in Onshape, with A pressed.*

![The fidget in Onshape without its front shell and chassis](docs/onshape-inside.png)

*The same, with the front shell and the chassis hidden. The rocker is at the bottom, and its pin has turned the flag to A.*

![The settings of the A/B fidget feature, with the parts laid out to print](docs/onshape-settings-print-layout.png)

*The feature's settings, with the parts laid out to print.*

The code was first tested outside Onshape, with a small program that compared each part with the STEP file it was printed from. Claude then opened my document in Chrome through the Claude browser extension and put the code in a Feature Studio. Onshape refused two things that the test program had allowed: a variable called `box`, which is a reserved word, and functions stored as values. After those two fixes, all eight parts appeared. Their volumes in Onshape are within 0.003 mm³ of the printed parts.

Next I asked for an assembly that lets me move the mechanism, and for an animation of it made with Onshape. Claude added joint positions to the FeatureScript code, put the eight parts in an Onshape assembly and joined them with mates. Dragging one button there tilts the rocker, moves the other button and turns the flag, and the rocker stops at 12 degrees each way.

![The mechanism moving in Onshape, from A to B and back](docs/onshape-motion.gif)

*The mechanism switching from A to B and back, with the front shell and the chassis hidden. Claude moved it step by step in Onshape, captured Onshape's picture at each step and joined the pictures.*

The spring is not simulated, so in Onshape there is no click and a button stays where I let go of it. The click tip does not follow the rocker by itself there either. For the animation, Claude moved it to its calculated height at each step.

**In the browser or through MCP?** Working in the browser was fine for this, because it needed no setup. Onshape also has a [FeatureScript MCP server](https://www.onshape.com/en/resource-center/tech-tips/connect-featurescript-mcp-server-claude-code), in early access, which would suit regular use better.

To use the code, paste `onshape/ab-fidget.fs` into a new Feature Studio, commit it there, and add the "A/B fidget" feature in a Part Studio. The code makes the parts and their joint positions, but not the assembly with its mates. The Onshape code and the Python scripts are separate, so a dimension that changes in one has to be changed in the other too.

### 4. Built in Onshape without a script

Then I asked for the same parts and assembly without scripting, as parametric CAD that I can edit the normal way.

Claude rebuilt all eight parts in a second Part Studio with ordinary sketches, extrudes, cuts and fillets, in one folder per part. The sizes come from 29 named dimensions in a folder called "Dimensions (change these)". To change one, double-click its value.

![The feature tree of the parametric version, with one folder per part, next to the assembled fidget](docs/onshape-parametric-feature-tree.png)

*The parametric version, with the button folder open.*

The volume of each part is within 0.01 mm³ of the printed one. Claude also changed 20 of the dimensions up and down, and everything rebuilt without errors. It did not check that every sketch is fully constrained, so a few lines may still move when they are dragged.

This version has its own assembly with mates, and dragging a button moves the mechanism:

![The mechanism of the parametric version moving from A to B and back](docs/onshape-parametric-motion.gif)

*The parametric assembly, with the front shell and the chassis hidden. As before, there is no spring, and Claude moved the click tip separately for the animation.*

This version exists only in Onshape, so Git does not track its changes. It is also separate from the Python scripts and from the Onshape script.

## Issues

- The instructions to use a paper clip in a hole, to hold the spring and the click tip in place, should be more explicit. This was the only tricky step.

<img src="docs/build-instructions.jpg" alt="The online build instructions, open at step 5 of 13, Load the click spring" width="360">

*The online build instructions, open at step 5. The paper clip comes in at step 6, "Add the click tip and clip it in place", and is pulled out at step 9.*

---

*Detailed logs of this work, called AInotes, are kept and are available on request.*
