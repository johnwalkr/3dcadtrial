FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

/**
 * A/B button fidget: all 8 printed parts as one custom feature.
 *
 * Directions: x is to the right, y goes from the front face to the back, z is up.
 * The rocker's pivot is at x = 0, z = 0, and the front face is at y = 0.
 * Sketches face the front, so sketch x is x and sketch y is z.
 *
 * All numbers inside this file are plain mm. Units are added only in mm3() and
 * the few places that call Onshape.
 */

export enum FidgetPart
{
    annotation { "Name" : "All parts" }
    ALL,
    annotation { "Name" : "1 Back shell" }
    BACK_SHELL,
    annotation { "Name" : "2 Front shell" }
    FRONT_SHELL,
    annotation { "Name" : "3 Chassis" }
    CHASSIS,
    annotation { "Name" : "4 Rocker" }
    ROCKER,
    annotation { "Name" : "5 Button A" }
    BUTTON_A,
    annotation { "Name" : "6 Button B" }
    BUTTON_B,
    annotation { "Name" : "7 Flag" }
    FLAG,
    annotation { "Name" : "9 Click tip" }
    CLICK_TIP
}

export enum FidgetLayout
{
    annotation { "Name" : "Assembled" }
    ASSEMBLED,
    annotation { "Name" : "Laid out to print" }
    PRINT
}

export enum PressedButton
{
    annotation { "Name" : "A pressed" }
    A,
    annotation { "Name" : "B pressed" }
    B
}

// Smallest, normal and largest value of each dimension, in mm.
const REACH_BOUNDS = { (millimeter) : [17.8, 18, 18.2] } as LengthBoundSpec;
const ARM_BOUNDS = { (millimeter) : [25.3, 25.5, 25.7] } as LengthBoundSpec;
const PLAY_BOUNDS = { (millimeter) : [0.1, 0.2, 0.35] } as LengthBoundSpec;
const RIDGE_R_BOUNDS = { (millimeter) : [11.8, 12, 12.1] } as LengthBoundSpec;
const FLAG_PIN_D_BOUNDS = { (millimeter) : [2.5, 2.8, 3] } as LengthBoundSpec;
const HALF_WIDTH_BOUNDS = { (millimeter) : [33.8, 34, 36] } as LengthBoundSpec;
const TOP_Z_BOUNDS = { (millimeter) : [40.3, 40.5, 41] } as LengthBoundSpec;
const LOW_Z_BOUNDS = { (millimeter) : [11.2, 11.2, 13] } as LengthBoundSpec;
const CASE_DEPTH_BOUNDS = { (millimeter) : [21, 21, 21.6] } as LengthBoundSpec;
const WALL_BOUNDS = { (millimeter) : [2, 2.4, 2.4] } as LengthBoundSpec;
const LEG_WIDE_BOUNDS = { (millimeter) : [3.6, 4, 4.2] } as LengthBoundSpec;
const WINDOW_BOUNDS = { (millimeter) : [9, 11, 11] } as LengthBoundSpec;
const CHASSIS_THICK_BOUNDS = { (millimeter) : [2.4, 2.6, 2.6] } as LengthBoundSpec;
const FLAG_TIP_BOUNDS = { (millimeter) : [20.4, 20.6, 20.8] } as LengthBoundSpec;
const HINGE_D_BOUNDS = { (millimeter) : [2.3, 2.6, 2.8] } as LengthBoundSpec;
const CAP_HEIGHT_BOUNDS = { (millimeter) : [3.5, 4.5, 6] } as LengthBoundSpec;
const PEG_D_BOUNDS = { (millimeter) : [3.6, 3.8, 3.8] } as LengthBoundSpec;
const TIP_WIDE_BOUNDS = { (millimeter) : [3.7, 4, 4.2] } as LengthBoundSpec;
const TIP_TALL_BOUNDS = { (millimeter) : [3.5, 3.7, 4] } as LengthBoundSpec;
const LETTER_DEPTH_BOUNDS = { (millimeter) : [0.2, 0.6, 1] } as LengthBoundSpec;
const TILT_BOUNDS = { (degree) : [11.5, 12, 12.2] } as AngleBoundSpec;

// The letters, 1 mm tall, stored as points so they never depend on a font.
// "start" is the first point. Each step is [end] for a line or [middle, end] for an arc.
const LETTER_A = [
        { "start" : [-0.140313, 1], "steps" : [
            [[-0.502137, 0]], [[-0.247151, 0]], [[-0.187322, 0.176638]], [[0.185897, 0.176638]],
            [[0.245726, 0]], [[0.503561, 0]], [[0.141738, 1]], [[-0.140313, 1]] ] },
        { "start" : [0.123219, 0.364672], "steps" : [
            [[-0.123219, 0.364672]], [[-0.000712, 0.730769]], [[0.123219, 0.364672]] ] } ];

const LETTER_B = [
        { "start" : [-0.381054, 1], "steps" : [
            [[-0.381054, 0]], [[0.084758, 0]], [[0.150138, 0.0039], [0.21459, 0.015543]], [[0.275156, 0.037858], [0.32906, 0.073362]],
            [[0.367236, 0.114001], [0.394706, 0.162522]], [[0.411122, 0.216211], [0.416667, 0.27208]], [[0.413279, 0.313485], [0.403207, 0.353788]], [[0.386643, 0.391862], [0.36396, 0.426638]],
            [[0.335416, 0.45714], [0.301847, 0.482005]], [[0.264404, 0.500685], [0.224359, 0.512821]], [[0.259458, 0.525989], [0.292345, 0.543984]], [[0.322024, 0.566724], [0.347578, 0.594017]],
            [[0.368699, 0.626813], [0.38302, 0.663097]], [[0.391148, 0.701542], [0.393875, 0.740741]], [[0.388358, 0.794299], [0.37204, 0.845608]], [[0.34496, 0.891779], [0.307692, 0.930199]],
            [[0.254714, 0.96405], [0.195532, 0.985265]], [[0.132738, 0.996304], [0.069088, 1]], [[-0.381054, 1]] ] },
        { "start" : [0.042023, 0.196581], "steps" : [
            [[-0.137464, 0.196581]], [[-0.137464, 0.417379]], [[0.039174, 0.417379]], [[0.064983, 0.415749], [0.090382, 0.410887]],
            [[0.114197, 0.401751], [0.135328, 0.387464]], [[0.15081, 0.370488], [0.161702, 0.350258]], [[0.168078, 0.327948], [0.170228, 0.304843]], [[0.168231, 0.282302], [0.162301, 0.260463]],
            [[0.151908, 0.240726], [0.136752, 0.224359]], [[0.115823, 0.210754], [0.092323, 0.202335]], [[0.067337, 0.198024], [0.042023, 0.196581]] ] },
        { "start" : [0.02208, 0.595442], "steps" : [
            [[-0.137464, 0.595442]], [[-0.137464, 0.804843]], [[0.02208, 0.804843]], [[0.046667, 0.803451], [0.070939, 0.799293]],
            [[0.093733, 0.791102], [0.11396, 0.777778]], [[0.128535, 0.761774], [0.138473, 0.742545]], [[0.144113, 0.721315], [0.146011, 0.69943]], [[0.144123, 0.677682], [0.138513, 0.656584]],
            [[0.128582, 0.637534], [0.11396, 0.621795]], [[0.093633, 0.608746], [0.070827, 0.600785]], [[0.046599, 0.596782], [0.02208, 0.595442]] ] } ];

annotation { "Feature Type Name" : "A/B fidget", "Feature Type Description" : "Makes the parts of the A/B button fidget" }
export const abFidget = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Part" }
        definition.part is FidgetPart;
        annotation { "Name" : "Layout" }
        definition.layout is FidgetLayout;
        if (definition.layout == FidgetLayout.ASSEMBLED)
        {
            annotation { "Name" : "Position" }
            definition.pressed is PressedButton;
        }

        annotation { "Group Name" : "Rocker", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Rocker reach" }
            isLength(definition.reach, REACH_BOUNDS);
            annotation { "Name" : "Rocker arm to flag pin" }
            isLength(definition.arm, ARM_BOUNDS);
            annotation { "Name" : "Gap around moving pins" }
            isLength(definition.play, PLAY_BOUNDS);
            annotation { "Name" : "Click ridge height" }
            isLength(definition.ridgeR, RIDGE_R_BOUNDS);
            annotation { "Name" : "Flag pin diameter" }
            isLength(definition.flagPinD, FLAG_PIN_D_BOUNDS);
            annotation { "Name" : "Tilt each way" }
            isAngle(definition.tilt, TILT_BOUNDS);
        }
        annotation { "Group Name" : "Case", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Half the case width" }
            isLength(definition.halfWidth, HALF_WIDTH_BOUNDS);
            annotation { "Name" : "Pivot to case top" }
            isLength(definition.topZ, TOP_Z_BOUNDS);
            annotation { "Name" : "Pivot to case bottom" }
            isLength(definition.lowZ, LOW_Z_BOUNDS);
            annotation { "Name" : "Case depth" }
            isLength(definition.caseDepth, CASE_DEPTH_BOUNDS);
            annotation { "Name" : "Side wall" }
            isLength(definition.wall, WALL_BOUNDS);
            annotation { "Name" : "Snap leg width" }
            isLength(definition.legWide, LEG_WIDE_BOUNDS);
            annotation { "Name" : "Flag window" }
            isLength(definition.window, WINDOW_BOUNDS);
        }
        annotation { "Group Name" : "Chassis, flag and buttons", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Chassis thickness" }
            isLength(definition.chassisThick, CHASSIS_THICK_BOUNDS);
            annotation { "Name" : "Hinge to flag edge" }
            isLength(definition.flagTip, FLAG_TIP_BOUNDS);
            annotation { "Name" : "Flag hinge pin diameter" }
            isLength(definition.hingeD, HINGE_D_BOUNDS);
            annotation { "Name" : "Button cap height" }
            isLength(definition.capHeight, CAP_HEIGHT_BOUNDS);
            annotation { "Name" : "Button peg diameter" }
            isLength(definition.pegD, PEG_D_BOUNDS);
        }
        annotation { "Group Name" : "Click tip and letters", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Click tip width" }
            isLength(definition.tipWide, TIP_WIDE_BOUNDS);
            annotation { "Name" : "Click tip height" }
            isLength(definition.tipTall, TIP_TALL_BOUNDS);
            annotation { "Name" : "Letter depth" }
            isLength(definition.letterDepth, LETTER_DEPTH_BOUNDS);
        }
    }
    {
        const d = dimensions(definition);
        const makeAll = definition.part == FidgetPart.ALL;

        // Turn: how each part is turned to lie flat on the printer.
        // Spot: where its middle goes when it is laid out to print.
        const parts = [
                { "key" : FidgetPart.BACK_SHELL, "id" : "backShell", "name" : "1 Back shell", "turn" : -90, "spot" : [-36, 28] },
                { "key" : FidgetPart.FRONT_SHELL, "id" : "frontShell", "name" : "2 Front shell", "turn" : 90, "spot" : [36, 28] },
                { "key" : FidgetPart.CHASSIS, "id" : "chassis", "name" : "3 Chassis", "turn" : -90, "spot" : [-36, -28] },
                { "key" : FidgetPart.ROCKER, "id" : "rocker", "name" : "4 Rocker", "turn" : -90, "spot" : [24, -20] },
                { "key" : FidgetPart.BUTTON_A, "id" : "buttonA", "name" : "5 Button A", "turn" : -90, "spot" : [58, -28] },
                { "key" : FidgetPart.BUTTON_B, "id" : "buttonB", "name" : "6 Button B", "turn" : -90, "spot" : [78, -28] },
                { "key" : FidgetPart.FLAG, "id" : "flag", "name" : "7 Flag", "turn" : 90, "spot" : [24, -56] },
                { "key" : FidgetPart.CLICK_TIP, "id" : "clickTip", "name" : "9 Click tip", "turn" : -90, "spot" : [44, -52] }
            ];

        for (var part in parts)
        {
            if (!makeAll && definition.part != part.key)
                continue;

            const partId = id + part.id;
            makePart(context, partId, d, part.key);
            opDeleteBodies(context, partId + "deleteSketches", { "entities" : qSketchFilter(qCreatedBy(partId, EntityType.BODY), SketchObject.YES) });
            const body = solids(partId);

            if (definition.layout == FidgetLayout.PRINT)
                layFlat(context, partId, body, part.turn, makeAll ? part.spot : [0, 0]);
            else
            {
                addJoints(context, partId, part.key, d);
                const joints = qBodyType(qCreatedBy(partId, EntityType.BODY), BodyType.MATE_CONNECTOR);
                opTransform(context, partId + "place", { "bodies" : qUnion([body, joints]), "transform" : assembledPlace(part.key, d, definition.pressed == PressedButton.A ? d.tilt : -d.tilt) });
            }

            setProperty(context, { "entities" : body, "propertyType" : PropertyType.NAME, "value" : part.name });
            // White ABS. The painted letters keep their own color.
            setProperty(context, { "entities" : body, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.93, 0.93, 0.91) });
        }
    });

// ---------------------------------------------------------------- dimensions

/** The dialog's dimensions as plain numbers, plus the ones worked out from them. */
function dimensions(definition is map) returns map
{
    var d = {
            "reach" : definition.reach / millimeter,
            "arm" : definition.arm / millimeter,
            "play" : definition.play / millimeter,
            "ridgeR" : definition.ridgeR / millimeter,
            "flagPinD" : definition.flagPinD / millimeter,
            "halfWidth" : definition.halfWidth / millimeter,
            "topZ" : definition.topZ / millimeter,
            "lowZ" : definition.lowZ / millimeter,
            "caseDepth" : definition.caseDepth / millimeter,
            "wall" : definition.wall / millimeter,
            "legWide" : definition.legWide / millimeter,
            "window" : definition.window / millimeter,
            "chassisThick" : definition.chassisThick / millimeter,
            "flagTip" : definition.flagTip / millimeter,
            "hingeD" : definition.hingeD / millimeter,
            "capHeight" : definition.capHeight / millimeter,
            "pegD" : definition.pegD / millimeter,
            "tipWide" : definition.tipWide / millimeter,
            "tipTall" : definition.tipTall / millimeter,
            "letterDepth" : definition.letterDepth / millimeter,
            "tilt" : definition.tilt / degree
    };
    d.travel = d.reach * tan(d.tilt * degree); // button movement each way from level
    d.capZ = d.topZ + d.travel; // a cap lands on the roof when it is fully down
    // At this height, a full tilt turns the flag by exactly 90 degrees.
    d.flagPivotZ = d.arm * (cos(d.tilt * degree) + sin(d.tilt * degree));
    d.snapX = d.halfWidth - 5.5;
    // The centres of the four pairs of snap legs.
    d.snaps = [[d.snapX, 32], [d.snapX, 3], [-d.snapX, 32], [-d.snapX, 3]];
    return d;
}

// --------------------------------------------------------------------- parts

function makePart(context is Context, id is Id, d is map, part is FidgetPart)
{
    if (part == FidgetPart.BACK_SHELL)
        makeBackShell(context, id, d);
    else if (part == FidgetPart.FRONT_SHELL)
        makeFrontShell(context, id, d);
    else if (part == FidgetPart.CHASSIS)
        makeChassis(context, id, d);
    else if (part == FidgetPart.ROCKER)
        makeRocker(context, id, d);
    else if (part == FidgetPart.BUTTON_A)
        makeButtonA(context, id, d);
    else if (part == FidgetPart.BUTTON_B)
        makeButtonB(context, id, d);
    else if (part == FidgetPart.FLAG)
        makeFlag(context, id, d);
    else if (part == FidgetPart.CLICK_TIP)
        makeClickTip(context, id, d);
}

/** Part 1: a tray that holds everything. */
function makeBackShell(context is Context, id is Id, d is map)
{
    slab(context, id + "outside", caseOutline(d, 0), d.caseDepth, 18.6);
    chamferLoop(context, id + "backEdge", id + "outside", 2);
    cut(context, id + "inside", caseOutline(d, -d.wall), 0, 18.8);

    // Side ribs keep the buttons straight, and stop short of the rocker.
    const ribs = [d.reach - 6.55, d.reach + 6.55, -d.reach - 6.55, -d.reach + 6.55];
    for (var i = 0; i < size(ribs); i += 1)
        clippedSlab(context, id + ("rib" ~ i), rect(1.5, 60, ribs[i], 20), caseOutline(d, -1), 19, 4.7);

    // The rocker's long hub turns on this post.
    slab(context, id + "post", disc(5, 0, 0), 19, 11);

    // An upright tunnel holds the click spring and the click tip. Its closed
    // end is lower, so the rocker's flag pin can swing over it.
    slab(context, id + "tunnel", rect(7, 9, 0, 16.8), 19, 5.1);
    slab(context, id + "tunnelEnd", rect(7, 6, 0, 21.7), 19, 4.4);

    // Four boxes take the front shell's snap legs, which click behind a sloped ledge.
    for (var i = 0; i < size(d.snaps); i += 1)
        clippedSlab(context, id + ("snapBox" ~ i), rect(7.4, 11, d.snaps[i][0], d.snaps[i][1]), caseOutline(d, -1), 19, 8.7);

    merge(context, id);

    // The roof is open where the buttons drop in from the front.
    cut(context, id + "roofRight", rect(11.6, 20, d.reach, 47), 0, 18.8);
    cut(context, id + "roofLeft", rect(11.6, 20, -d.reach, 47), 0, 18.8);
    cut(context, id + "roofFront", rect(49.6, 20, 0, 47), 0, 10.5);

    const up = plane(mm3(0, 17.4, 5.4), vector(0, 0, 1), vector(1, 0, 0));
    cutFrom(context, id + "springBore", up, disc(4.5, 0, 0), 18);

    // A paper clip pushed in here holds the click tip up while the rocker drops in.
    cut(context, id + "clipHole", disc(1.4, 0, 13.6), -5, 40);

    const legTall = 6.4; // two 2 mm legs with a 2.4 mm slit between them
    const half = legTall / 2 + 0.2;
    const wide = d.legWide + 0.4;
    for (var i = 0; i < size(d.snaps); i += 1)
    {
        const x = d.snaps[i][0];
        const z = d.snaps[i][1];
        cut(context, id + ("legHole" ~ i), rect(wide, legTall + 0.4, x, z), -5, 40);

        // Behind each ledge it widens at 45 degrees, so it prints without
        // supports and the legs pull the case shut.
        const side = plane(mm3(x - wide / 2, 0, 0), vector(1, 0, 0), vector(0, 1, 0));
        cutFrom(context, id + ("ledge" ~ i), side, polygon([
                        [17, z - half], [18.2, z - half - 1.2], [22, z - half - 1.2],
                        [22, z + half + 1.2], [18.2, z + half + 1.2], [17, z + half]], 0), wide);
        // This funnel guides the legs in.
        cutFrom(context, id + ("funnel" ~ i), side, polygon([
                        [10, z - half - 1], [11, z - half], [11, z + half], [10, z + half + 1]], 0), wide);
    }
}

/** Part 2: the face, the flag window and the snap legs. */
function makeFrontShell(context is Context, id is Id, d is map)
{
    slab(context, id + "face", caseOutline(d, 0), 2.4, 2.4);
    chamferLoop(context, id + "frontEdge", id + "face", 1.4, true);

    // Closes the roof in front of the buttons.
    slab(context, id + "roof", rect(49, 2.2, 0, d.topZ - 1.1), 7.4, 6);

    for (var i = 0; i < size(d.snaps); i += 1)
    {
        const x = d.snaps[i][0];
        const z = d.snaps[i][1];
        for (var side in [1, -1])
        {
            const which = i ~ (side > 0 ? "up" : "down");
            // Pads clamp the chassis above and below each pair of legs.
            clippedSlab(context, id + ("pad" ~ which), rect(6.4, 1.5, x, z + side * 4.75), caseOutline(d, -d.wall - 0.2), 7.6, 6);

            // The two legs of a pair flex toward each other, then hook behind a ledge.
            var profile = [];
            for (var p in [[1.6, 1.2], [1.6, 3.7], [2.4, 3.7], [4, 3.2], [16.7, 3.2], [17.3, 3.8], [17.7, 3.8], [19.9, 2.4], [19.9, 1.2]])
                profile = append(profile, [p[0], z + side * p[1]]);
            const start = plane(mm3(x - d.legWide / 2, 0, 0), vector(1, 0, 0), vector(0, 1, 0));
            extrudeFrom(context, id + ("leg" ~ which), start, polygon(profile, 0), d.legWide);
        }
    }

    merge(context, id);

    // The flag's hub sits in front of the round pocket, and the rocker's pin
    // swings in the wide one.
    cut(context, id + "hubPocket", disc(3.4, 0, d.flagPivotZ), 1.6, 2);
    cut(context, id + "pinPocket", slot([-5.5, d.arm - 0.25], [5.5, d.arm - 0.25], 4.1, 4.1), 1.6, 2);

    const windowZ = d.flagPivotZ - 14.3;
    cut(context, id + "window", roundedRect(d.window, d.window, 0, windowZ, 2.5, 2.5), -5, 20);
    chamferAt(context, id + "windowRim", id, mm3(d.window / 2, 0, windowZ), 1.2);
}

/** Part 3: a plate that keeps the buttons and the rocker in. */
function makeChassis(context is Context, id is Id, d is map)
{
    slab(context, id + "plate", caseOutline(d, -d.wall - 0.25), 10.2, d.chassisThick);
    // Closes the roof between the buttons and the flag.
    slab(context, id + "roof", rect(49, 10, 0, d.topZ - 5), 10.2, d.chassisThick);
    // A low ring keeps the flag off the plate.
    slab(context, id + "ring", disc(5.5, 0, d.flagPivotZ), 8, 0.5);
    merge(context, id);

    // The rocker's flag pin swings in this window.
    cut(context, id + "pinWindow", slot([-5.5, d.arm - 0.25], [5.5, d.arm - 0.25], 4.3, 4.3), -5, 40);
    cut(context, id + "postHole", disc(5.3, 0, 0), -5, 40);
    cut(context, id + "hingeHole", disc(3, 0, d.flagPivotZ), -5, 40);
    // Open notches let the snap legs through.
    for (var i = 0; i < size(d.snaps); i += 1)
    {
        const x = d.snaps[i][0];
        cut(context, id + ("notch" ~ i), rect(9.6, 8.2, x > 0 ? x + 2.5 : x - 2.5, d.snaps[i][1]), -5, 40);
    }
}

/** Part 4: a see-saw, so one button can only go down if the other comes up. */
function makeRocker(context is Context, id is Id, d is map)
{
    const hubBack = 18.6;
    slab(context, id + "beam", slot([-d.reach - 0.2, 0], [d.reach + 0.2, 0], 8, 8), 13.2, 2.6);
    const mast = slot([0, 0], [0, d.arm], 11, 7);
    slab(context, id + "mast", mast, 13.2, 2.6);
    merge(context, id);

    // Round the four inner corners where the mast crosses the beam.
    const low = mast.corners[0]; // where the mast's side leaves its big end
    const high = mast.corners[1]; // where it meets its small end
    const upperX = low[0] + (high[0] - low[0]) * (4 - low[1]) / (high[1] - low[1]);
    const lowerX = sqrt(5.5 ^ 2 - 4 ^ 2);
    opFillet(context, id + "innerCorners", {
                "entities" : qUnion([
                        edgeAt(id, mm3(upperX, 11.9, 4)), edgeAt(id, mm3(-upperX, 11.9, 4)),
                        edgeAt(id, mm3(lowerX, 11.9, -4)), edgeAt(id, mm3(-lowerX, 11.9, -4))]),
                "radius" : 3 * millimeter });

    // A long hub keeps the rocker square on its post.
    slab(context, id + "hub", disc(10.4, 0, 0), hubBack, 6.3);
    slab(context, id + "hubBlock", roundedRect(18.6, 7.6, 0, 0, 1, 1), hubBack, 6.3);

    // The click tip climbs this ridge halfway over, and rests on either side of
    // it. It is on the rocker because friction works on a short arm here. On a
    // button it could stick halfway.
    const ridge = [[-5, 3], [5, 3], [5, 9.5], [2.3, 9.5], [0, d.ridgeR + 0.15], [-2.3, 9.5], [-5, 9.5]];
    slab(context, id + "ridge", polygon(ridge, [0, 0, 0.5, 0, 0.3, 0, 0.5]), hubBack, 6.3);

    // This pin swings the flag. It is part of the rocker, so nothing can work loose.
    slab(context, id + "flagPin", disc(d.flagPinD, 0, d.arm), 11, 7);
    chamferLoop(context, id + "flagPinTip", id + "flagPin", 0.4, true);
    merge(context, id, "mergeAll");

    // The rocker turns on the back shell's post.
    const bore = 5 + 2 * d.play;
    cut(context, id + "bore", disc(bore, 0, 0), -5, 40);
    // Slots, since the buttons go straight up and down while the rocker swings.
    for (var side in [1, -1])
    {
        const middle = side * (d.reach + 0.2);
        cut(context, id + ("pegSlot" ~ (side > 0 ? "B" : "A")), slot([middle - 0.5, 0], [middle + 0.5, 0], d.pegD + 2 * d.play, d.pegD + 2 * d.play), -5, 40);
    }
    // Clears the squashed first layer around the bore.
    chamferAt(context, id + "boreEdge", id, mm3(bore / 2, hubBack, 0), 0.4);
}

function makeButtonA(context is Context, id is Id, d is map)
{
    makeButton(context, id, d, LETTER_A, color(0.1, 0.6, 0.25));
}

function makeButtonB(context is Context, id is Id, d is map)
{
    makeButton(context, id, d, LETTER_B, color(0.85, 0.12, 0.12));
}

/** Parts 5 and 6: the two buttons differ only in their letter. */
function makeButton(context is Context, id is Id, d is map, letter is array, paint is Color)
{
    // A long shank keeps the button from rocking in its guide.
    slab(context, id + "shank", roundedRect(11, d.capZ + 3.7, 0, (d.capZ - 2.7) / 2, 2, 0), 18.5, 8);
    slab(context, id + "cap", roundedRect(16, d.capHeight, 0, d.capZ + d.capHeight / 2, 0.6, 2), 18.5, 8);
    merge(context, id);

    // The lower end is thinner, to make room for the rocker in front of it.
    cut(context, id + "lowerEnd", rect(20, 20, 0, -3.4), 0, 14.3);

    // This peg rides in the rocker's slot, so the button is pushed and pulled.
    slab(context, id + "peg", disc(d.pegD, 0, 0), 15, 4.3);
    merge(context, id, "mergePeg");

    const top = plane(mm3(0, 12, d.capZ + d.capHeight), vector(0, 0, 1), vector(1, 0, 0));
    engrave(context, id + "letter", id, top, letter, 5, d.letterDepth, paint);
}

/**
 * Part 7: one flat piece with A and B a quarter turn apart.
 * The hinge is at x = 0, z = 0 here. It is drawn with A in the window.
 */
function makeFlag(context is Context, id is Id, d is map)
{
    const front = 2.8;
    const hingeBack = 10.3;
    const middle = 7 - d.flagTip;

    slab(context, id + "clothA", roundedRect(14, 14, 0, middle, 2.5, 2.5), front + 2, 2);
    slab(context, id + "clothB", roundedRect(14, 14, middle, 0, 2.5, 2.5), front + 2, 2);
    slab(context, id + "poleA", rect(7, 10, 0, -5), front + 2, 2);
    slab(context, id + "poleB", rect(10, 7, -5, 0), front + 2, 2);

    // The hub and the slotted arm are thicker, to reach back to the chassis
    // ring and the rocker's pin.
    const near = -4.75 * sqrt(0.5);
    const far = -7.7 * sqrt(0.5);
    slab(context, id + "hub", disc(8, 0, 0), 7.3, 4.5);
    slab(context, id + "arm", slot([0, 0], [far, far], 6.4, 6.4), 7.3, 4.5);

    // This pin turns in the chassis's 3 mm hole.
    slab(context, id + "hinge", disc(d.hingeD, 0, 0), hingeBack, 3.2);
    chamferLoop(context, id + "hingeTip", id + "hinge", 0.4);
    merge(context, id);

    // The rocker's pin slides in this slot and swings the flag.
    cut(context, id + "pinSlot", slot([near, near], [far, far], d.flagPinD + 2 * d.play, d.flagPinD + 2 * d.play), -5, 40);

    // Each letter is upright when it is in the window.
    const planeA = plane(mm3(0, front, -18.4), vector(0, -1, 0), vector(1, 0, 0));
    const planeB = plane(mm3(-18.4, front, 0), vector(0, -1, 0), vector(0, 0, -1));
    engrave(context, id + "letterA", id, planeA, LETTER_A, 8.2, d.letterDepth, color(0.1, 0.6, 0.25));
    engrave(context, id + "letterB", id, planeB, LETTER_B, 8.2, d.letterDepth, color(0.85, 0.12, 0.12));
}

/**
 * Part 9: a round nose that the spring presses onto the rocker's ridge.
 * The middle of the round nose is at 0, 0, 0 here.
 */
function makeClickTip(context is Context, id is Id, d is map)
{
    const r = d.tipWide / 2;
    const top = d.tipTall - r;
    const s = r * sqrt(0.5);
    const profile = { "loops" : [{ "start" : [0, -r], "steps" : [[[s, -s], [r, 0]], [[r, top - 0.3]], [[r - 0.3, top]], [[0, top]], [[0, -r]]] }] };
    drawSketch(context, id + "profile", frontPlane(0), profile);
    opRevolve(context, id + "revolve", {
                "entities" : qSketchRegion(id + "profile"),
                "axis" : line(mm3(0, 0, 0), vector(0, 0, 1)),
                "angleForward" : 360 * degree });

    // Flat sides, so it prints lying down and the nose comes out smooth.
    cut(context, id + "flatFront", rect(20, 20, 0, 0), -r * 0.7 - 4, 4);
    cut(context, id + "flatBack", rect(20, 20, 0, 0), r * 0.7, 4);
}

// ----------------------------------------------------------------- placement

/** Where a part goes in the finished fidget. A positive tilt is A pressed. */
function assembledPlace(part is FidgetPart, d is map, tilt is number) returns Transform
{
    const drop = d.reach * tan(tilt * degree);
    if (part == FidgetPart.ROCKER)
        return turnAboutY(-tilt);
    if (part == FidgetPart.BUTTON_A)
        return transform(mm3(-d.reach, 0, -drop));
    if (part == FidgetPart.BUTTON_B)
        return transform(mm3(d.reach, 0, drop));
    if (part == FidgetPart.FLAG)
    {
        // The rocker's pin has turned the flag this far from A.
        const x = -d.arm * sin(tilt * degree);
        const z = d.arm * cos(tilt * degree) - d.flagPivotZ;
        const turn = atan2(z, x) / degree + 135;
        return transform(mm3(0, 0, d.flagPivotZ)) * turnAboutY(-turn);
    }
    if (part == FidgetPart.CLICK_TIP)
        return transform(mm3(0, 17.4, 12.4));
    return transform(mm3(0, 0, 0));
}

function turnAboutY(angle is number) returns Transform
{
    return rotationAround(line(mm3(0, 0, 0), vector(0, 1, 0)), angle * degree);
}

/**
 * Mate connectors, for the joints in an assembly. Turning joints face the front.
 * Sliding joints point up. In a slot, x runs along the slot.
 */
function addJoints(context is Context, id is Id, part is FidgetPart, d is map)
{
    const right = vector(1, 0, 0);
    const front = vector(0, -1, 0);
    const up = vector(0, 0, 1);
    if (part == FidgetPart.BACK_SHELL)
    {
        joint(context, id, "Pivot", mm3(0, 12, 0), right, front);
        joint(context, id, "GuideA", mm3(-d.reach, 14.5, 0), right, up);
        joint(context, id, "GuideB", mm3(d.reach, 14.5, 0), right, up);
        joint(context, id, "TipGuide", mm3(0, 17.4, 12.4), right, up);
    }
    else if (part == FidgetPart.CHASSIS)
        joint(context, id, "Hinge", mm3(0, 8, d.flagPivotZ), right, front);
    else if (part == FidgetPart.ROCKER)
    {
        joint(context, id, "Pivot", mm3(0, 12, 0), right, front);
        joint(context, id, "SlotA", mm3(-d.reach, 12, 0), right, front);
        joint(context, id, "SlotB", mm3(d.reach, 12, 0), right, front);
        joint(context, id, "FlagPin", mm3(0, 6, d.arm), right, front);
    }
    else if (part == FidgetPart.BUTTON_A || part == FidgetPart.BUTTON_B)
    {
        joint(context, id, "Guide", mm3(0, 14.5, 0), right, up);
        joint(context, id, "Peg", mm3(0, 12, 0), right, front);
    }
    else if (part == FidgetPart.FLAG)
    {
        joint(context, id, "Hinge", mm3(0, 8, 0), right, front);
        joint(context, id, "Slot", mm3(0, 6, 0), vector(-1, 0, -1), front);
    }
    else if (part == FidgetPart.CLICK_TIP)
        joint(context, id, "Guide", mm3(0, 0, 0), right, up);
}

function joint(context is Context, id is Id, name is string, origin is Vector, xAxis is Vector, zAxis is Vector)
{
    opMateConnector(context, id + ("joint" ~ name), { "coordSystem" : coordSystem(origin, xAxis, zAxis), "owner" : solids(id) });
}

/** Turns a part the way it is printed, with its underside at z = 0. */
function layFlat(context is Context, id is Id, body is Query, angle is number, spot is array)
{
    opTransform(context, id + "turn", { "bodies" : body, "transform" : rotationAround(line(mm3(0, 0, 0), vector(1, 0, 0)), angle * degree) });
    const bounds = evBox3d(context, { "topology" : body, "tight" : true });
    const middle = (bounds.minCorner + bounds.maxCorner) / 2;
    const corner = vector(middle[0], middle[1], bounds.minCorner[2]);
    opTransform(context, id + "move", { "bodies" : body, "transform" : transform(mm3(spot[0], spot[1], 0) - corner) });
}

// -------------------------------------------------------- solids and cutters

function mm3(x is number, y is number, z is number) returns Vector
{
    return vector(x, y, z) * millimeter;
}

/** A sketch plane that faces the front, y mm behind the front face. */
function frontPlane(y is number) returns Plane
{
    return plane(mm3(0, y, 0), vector(0, -1, 0), vector(1, 0, 0));
}

/** The solid bodies made so far under this id. */
function solids(id is Id) returns Query
{
    return qBodyType(qCreatedBy(id, EntityType.BODY), BodyType.SOLID);
}

function edgeAt(id is Id, point is Vector) returns Query
{
    return qContainsPoint(qOwnedByBody(solids(id), EntityType.EDGE), point);
}

/** A solid from a profile on a plane, thick mm the way the plane faces. */
function extrudeFrom(context is Context, id is Id, from is Plane, profile is map, thick is number)
{
    drawSketch(context, id + "sketch", from, profile);
    opExtrude(context, id + "extrude", {
                "entities" : qSketchRegion(id + "sketch", true),
                "direction" : from.normal,
                "endBound" : BoundingType.BLIND,
                "endDepth" : thick * millimeter });
}

/** A solid from y = back, thick mm toward the front. */
function slab(context is Context, id is Id, profile is map, back is number, thick is number)
{
    extrudeFrom(context, id, frontPlane(back), profile, thick);
}

/** A slab that is trimmed to stay inside an outline. */
function clippedSlab(context is Context, id is Id, profile is map, outline is map, back is number, thick is number)
{
    slab(context, id + "shape", profile, back, thick);
    slab(context, id + "limit", outline, back, thick);
    opBoolean(context, id + "clip", {
                "tools" : qUnion([solids(id + "shape"), solids(id + "limit")]),
                "operationType" : BooleanOperationType.INTERSECTION });
}

/** Joins all the solids made so far for a part. */
function merge(context is Context, id is Id)
{
    merge(context, id, "merge");
}

function merge(context is Context, id is Id, name is string)
{
    opBoolean(context, id + name, { "tools" : solids(id), "operationType" : BooleanOperationType.UNION });
}

/** Cuts from a plane into the part, depth mm the way the plane faces. The part's id is one level above id. */
function cutFrom(context is Context, id is Id, from is Plane, profile is map, depth is number)
{
    const part = resize(id, size(id) - 1) as Id;
    extrudeFrom(context, id, from, profile, depth);
    opBoolean(context, id + "cut", {
                "tools" : solids(id),
                "targets" : qSubtraction(solids(part), solids(id)),
                "operationType" : BooleanOperationType.SUBTRACTION });
}

/** Cuts from y = front, depth mm toward the back. */
function cut(context is Context, id is Id, profile is map, front is number, depth is number)
{
    cutFrom(context, id, frontPlane(front + depth), profile, depth);
}

/** Chamfers the whole outline of a fresh slab, on its back face or on its front face. */
function chamferLoop(context is Context, id is Id, slabId is Id, width is number)
{
    chamferLoop(context, id, slabId, width, false);
}

function chamferLoop(context is Context, id is Id, slabId is Id, width is number, onFront is boolean)
{
    // A slab starts at its back face and ends at its front face.
    bevel(context, id, qCapEntity(slabId + "extrude", onFront ? CapType.END : CapType.START, EntityType.EDGE), width);
}

/** Chamfers the smooth loop of edges that passes through a point. */
function chamferAt(context is Context, id is Id, part is Id, point is Vector, width is number)
{
    bevel(context, id, edgeAt(part, point), width);
}

function bevel(context is Context, id is Id, edges is Query, width is number)
{
    opChamfer(context, id, {
                "entities" : edges,
                "chamferType" : ChamferType.EQUAL_OFFSETS,
                "width" : width * millimeter,
                "tangentPropagation" : true });
}

/** Sinks a letter into a face and paints it. The plane's origin is the middle of the letter's baseline. */
function engrave(context is Context, id is Id, part is Id, face is Plane, letter is array, height is number, depth is number, paint is Color)
{
    const base = plane(face.origin - face.normal * depth * millimeter, face.normal, face.x);
    // The cutter starts at the letter's floor and ends 1 mm outside the part.
    cutFrom(context, id, base, letterProfile(letter, height), depth + 1);
    for (var step in letter[0].steps)
    {
        // Paint the walls and the floor by touching the letter's outline on the floor.
        const p = step[size(step) - 1];
        const corner = base.origin + (base.x * p[0] + cross(base.normal, base.x) * p[1]) * height * millimeter;
        setProperty(context, {
                    "entities" : qContainsPoint(qOwnedByBody(solids(part), EntityType.FACE), corner),
                    "propertyType" : PropertyType.APPEARANCE,
                    "value" : paint });
    }
}

// ------------------------------------------------------------------ profiles
// A profile is a map with "loops". A loop has a "start" point and "steps":
// [end] is a straight line and [middle, end] is an arc. A circle is a loop
// with a "center" and a "radius" instead.

function disc(diameter is number, x is number, y is number) returns map
{
    return { "loops" : [{ "center" : [x, y], "radius" : diameter / 2 }] };
}

function rect(width is number, height is number, x is number, y is number) returns map
{
    return roundedRect(width, height, x, y, 0, 0);
}

/** A rectangle with one radius for the two low corners and one for the two high ones. */
function roundedRect(width is number, height is number, x is number, y is number, low is number, high is number) returns map
{
    const w = width / 2;
    const h = height / 2;
    return polygon([[x - w, y - h], [x + w, y - h], [x + w, y + h], [x - w, y + h]], [low, low, high, high]);
}

/** A polygon with sharp corners. */
function polygon(points is array, radius is number) returns map
{
    return polygon(points, makeArray(size(points), radius));
}

/** A polygon with a radius for each corner. */
function polygon(points is array, radii is array) returns map
{
    const n = size(points);
    var steps = [];
    var start = undefined;
    for (var i = 0; i < n; i += 1)
    {
        const corner = points[i];
        if (radii[i] == 0)
        {
            steps = append(steps, [corner]);
            if (start == undefined)
                start = corner;
            continue;
        }
        const a = unit2(minus(points[(i + n - 1) % n], corner));
        const b = unit2(minus(points[(i + 1) % n], corner));
        // Half the angle between the two sides, from its cosine.
        const cosine = a[0] * b[0] + a[1] * b[1];
        const sinHalf = sqrt((1 - cosine) / 2);
        const cosHalf = sqrt((1 + cosine) / 2);
        const reach = radii[i] * cosHalf / sinHalf; // from the corner to where the arc starts
        const middle = radii[i] / sinHalf - radii[i]; // from the corner to the middle of the arc
        const inward = unit2([a[0] + b[0], a[1] + b[1]]);
        const arcStart = along(corner, a, reach);
        steps = append(steps, [arcStart]);
        steps = append(steps, [along(corner, inward, middle), along(corner, b, reach)]);
        if (start == undefined)
            start = arcStart;
    }
    // The first step only reaches the start point, so it moves to the end and closes the loop.
    const closing = steps[0];
    steps = append(subArray(steps, 1), closing);
    return { "loops" : [{ "start" : start, "steps" : steps }] };
}

/** A slot between two points. It tapers if the widths differ. "corners" lists where its first side starts and ends. */
function slot(from is array, to is array, width is number, endWidth is number) returns map
{
    const r1 = width / 2;
    const r2 = endWidth / 2;
    const long = sqrt((to[0] - from[0]) ^ 2 + (to[1] - from[1]) ^ 2);
    const u = unit2(minus(to, from));
    const lean = (r1 - r2) / long;
    const square = sqrt(1 - lean ^ 2);
    // The way out to the right side and to the left side.
    const right = [u[0] * lean + u[1] * square, u[1] * lean - u[0] * square];
    const left = [u[0] * lean - u[1] * square, u[1] * lean + u[0] * square];
    const a = along(from, right, r1);
    const b = along(to, right, r2);
    const c = along(to, left, r2);
    const e = along(from, left, r1);
    return { "loops" : [{ "start" : a, "steps" : [[b], [along(to, u, r2), c], [e], [along(from, u, -r1), a]] }],
            "corners" : [a, b] };
}

/** The outside of the case, or a smaller copy of it if grow is negative. */
function caseOutline(d is map, grow is number) returns map
{
    return roundedRect(2 * (d.halfWidth + grow), d.topZ + d.lowZ + 2 * grow, 0, (d.topZ - d.lowZ) / 2, 13 + grow, 6 + grow);
}

/** A letter outline, scaled up from 1 mm tall. */
function letterProfile(letter is array, height is number) returns map
{
    var loops = [];
    for (var outline in letter)
    {
        var steps = [];
        for (var step in outline.steps)
        {
            var scaled = [];
            for (var p in step)
                scaled = append(scaled, [p[0] * height, p[1] * height]);
            steps = append(steps, scaled);
        }
        loops = append(loops, { "start" : [outline.start[0] * height, outline.start[1] * height], "steps" : steps });
    }
    return { "loops" : loops };
}

function drawSketch(context is Context, id is Id, on is Plane, profile is map)
{
    const sketch = newSketchOnPlane(context, id, { "sketchPlane" : on });
    for (var i = 0; i < size(profile.loops); i += 1)
    {
        const loop = profile.loops[i];
        if (loop.center != undefined)
        {
            skCircle(sketch, "circle" ~ i, { "center" : mm2(loop.center), "radius" : loop.radius * millimeter });
            continue;
        }
        var here = loop.start;
        for (var j = 0; j < size(loop.steps); j += 1)
        {
            const step = loop.steps[j];
            const end = step[size(step) - 1];
            const name = "edge" ~ i ~ "_" ~ j;
            if (size(step) == 1)
                skLineSegment(sketch, name, { "start" : mm2(here), "end" : mm2(end) });
            else
                skArc(sketch, name, { "start" : mm2(here), "mid" : mm2(step[0]), "end" : mm2(end) });
            here = end;
        }
    }
    skSolve(sketch);
}

function mm2(p is array) returns Vector
{
    return vector(p[0], p[1]) * millimeter;
}

function minus(p is array, q is array) returns array
{
    return [p[0] - q[0], p[1] - q[1]];
}

/** The point distance from p in direction v. */
function along(p is array, v is array, distance is number) returns array
{
    return [p[0] + v[0] * distance, p[1] + v[1] * distance];
}

function unit2(v is array) returns array
{
    const long = sqrt(v[0] ^ 2 + v[1] ^ 2);
    return [v[0] / long, v[1] / long];
}
