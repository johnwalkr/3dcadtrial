"""Part 3, the chassis: a plate that keeps the buttons and the rocker in."""

from . import dimensions as d
from .shapes import case_outline, circle, hole, rect, slab, slot, snap_spots


def make():
    strip = rect(49, 10, 0, d.TOP_Z - 5)  # closes the roof between the buttons and the flag
    body = slab(case_outline(-d.WALL - 0.25) + strip, 10.2, d.CHASSIS_THICK)

    # The rocker's flag pin swings in this window.
    body -= hole(slot((-5.5, d.ARM - 0.25), (5.5, d.ARM - 0.25), 4.3))

    body -= hole(circle(5.3))  # the back shell's post
    # Open notches let the snap legs through.
    for x, z in snap_spots():
        side = 1 if x > 0 else -1
        body -= hole(rect(9.6, 8.2, x + side * 2.5, z))

    # A low ring keeps the flag off the plate, and the flag's hinge pin turns in it.
    body += slab(circle(5.5, 0, d.FLAG_PIVOT_Z), 8, 0.5)
    body -= hole(circle(3, 0, d.FLAG_PIVOT_Z))
    return body
