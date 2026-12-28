"""Part 7, the flag: one flat piece with A and B a quarter turn apart.

The hinge is at x = 0, z = 0 here. It is drawn with A in the window.
"""

from math import sqrt

from build123d import Plane, Pos, chamfer, extrude

from . import dimensions as d
from .shapes import circle, edges_at_y, hole, letter, rect, rounded_rect, slab, slot

FRONT = 2.8  # depth of the flag's front face
HINGE_BACK = 10.3


def make():
    middle = 7 - d.FLAG_TIP
    cloth = rounded_rect(14, 14, 0, middle, 2.5, 2.5) + rounded_rect(14, 14, middle, 0, 2.5, 2.5)
    poles = rect(7, 10, 0, -5) + rect(10, 7, -5, 0)
    body = slab(cloth + poles + circle(8), FRONT + 2, 2)

    # The hub and the slotted arm are thicker, to reach back to the chassis
    # ring and the rocker's pin.
    near, far = -4.75 * sqrt(0.5), -7.7 * sqrt(0.5)
    body += slab(circle(8) + slot((0, 0), (far, far), 6.4), 7.3, 4.5)
    # The rocker's pin slides in this slot and swings the flag.
    body -= hole(slot((near, near), (far, far), d.FLAG_PIN_D + 2 * d.PLAY))

    # This pin turns in the chassis's 3 mm hole.
    hinge = slab(circle(d.HINGE_D), HINGE_BACK, 3.2)
    body += chamfer(edges_at_y(hinge, HINGE_BACK), 0.4)

    # Each letter is upright when it is in the window.
    for name, x_dir in (("A", (1, 0, 0)), ("B", (0, 0, -1))):
        face = Plane(origin=(0, FRONT, 0), x_dir=x_dir, z_dir=(0, -1, 0))
        body -= extrude(face * Pos(0, -18.4) * letter(name, 8.2), -d.LETTER_DEPTH)
    return body
