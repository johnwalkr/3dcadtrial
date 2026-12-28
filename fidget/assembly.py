"""All the parts, how they lie on the printer, and how they fit together."""

from math import atan2, cos, degrees, radians, sin, tan

from build123d import Compound, Pos, Rot

from . import back_shell, button, chassis, click_tip, flag, front_shell, rocker
from . import dimensions as d

# File name: (how to make the part, which way to turn it so it lies flat to print)
PARTS = {
    "1-back-shell": (back_shell.make, -90),
    "2-front-shell": (front_shell.make, 90),
    "3-chassis": (chassis.make, -90),
    "4-rocker-with-pin": (rocker.make, -90),
    "5-button-A": (lambda: button.make("A"), -90),
    "6-button-B": (lambda: button.make("B"), -90),
    "7-flag-A-and-B-with-pin": (flag.make, 90),
    "9-click-tip": (click_tip.make, -90),
}


def make_parts():
    """Every part, in the position it was drawn in."""
    return {name: make() for name, (make, _) in PARTS.items()}


def lay_flat(name, part):
    """Turn a part the way it is printed, centred, with its underside at z = 0."""
    turned = Rot(PARTS[name][1], 0, 0) * part
    box = turned.bounding_box()
    return Pos(-box.center().X, -box.center().Y, -box.min.Z) * turned


def flag_turn(tilt):
    """How far the rocker's pin has turned the flag from A, in degrees."""
    x = -d.ARM * sin(radians(tilt))
    z = d.ARM * cos(radians(tilt)) - d.FLAG_PIVOT_Z
    return degrees(atan2(z, x)) + 135


def assemble(parts, tilt=d.TILT):
    """The parts in place. tilt = TILT is A pressed, and tilt = -TILT is B pressed.

    The click tip is always drawn in its resting position. Halfway, the ridge
    lifts it.
    """
    drop = d.REACH * tan(radians(tilt))
    places = {
        # Seen from the front, a positive tilt is anticlockwise.
        "4-rocker-with-pin": Rot(0, -tilt, 0),
        "5-button-A": Pos(-d.REACH, 0, -drop),
        "6-button-B": Pos(d.REACH, 0, drop),
        "7-flag-A-and-B-with-pin": Pos(0, 0, d.FLAG_PIVOT_Z) * Rot(0, -flag_turn(tilt), 0),
        "9-click-tip": Pos(0, 17.4, 12.4),
    }
    placed = []
    for name, part in parts.items():
        moved = places.get(name, Pos(0, 0, 0)) * part
        moved.label = name
        placed.append(moved)
    return Compound(label="ab-fidget", children=placed)
