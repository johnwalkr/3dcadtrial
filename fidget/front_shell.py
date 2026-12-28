"""Part 2, the front shell: the face, the flag window and the snap legs."""

from build123d import Plane, chamfer, extrude

from . import dimensions as d
from .shapes import case_outline, circle, edges_at_y, hole, polygon, rect, rounded_rect, slab, slot, snap_spots


def make():
    body = slab(case_outline(), 2.4, 2.4)
    body = chamfer(edges_at_y(body, 0), 1.4)

    # Closes the roof in front of the buttons.
    body += slab(rect(49, 2.2, 0, d.TOP_Z - 1.1), 7.4, 6)

    # Pads clamp the chassis above and below each pair of legs.
    pads = [rect(6.4, 1.5, x, z + side * 4.75) for x, z in snap_spots() for side in (1, -1)]
    body += slab((pads[0] + pads[1:]) & case_outline(-d.WALL - 0.2), 7.6, 6)

    for x, z in snap_spots():
        body += _leg(x, z, 1) + _leg(x, z, -1)

    # The flag's hub sits in front of the round pocket, and the rocker's pin
    # swings in the wide one.
    body -= hole(circle(3.4, 0, d.FLAG_PIVOT_Z), 1.6, 2)
    body -= hole(slot((-5.5, d.ARM - 0.25), (5.5, d.ARM - 0.25), 4.1), 1.6, 2)

    window_z = d.FLAG_PIVOT_Z - 14.3
    body -= hole(rounded_rect(d.WINDOW, d.WINDOW, 0, window_z, 2.5, 2.5))
    rim = edges_at_y(body, 0).filter_by(
        lambda e: abs(e.center().X) < d.WINDOW / 2 + 0.1 and abs(e.center().Z - window_z) < d.WINDOW / 2 + 0.1
    )
    return chamfer(rim, 1.2)


def _leg(x, z, side):
    """One snap leg. The two legs of a pair flex toward each other, then hook behind a ledge."""
    profile = [
        (1.6, 1.2), (1.6, 3.7), (2.4, 3.7), (4, 3.2), (16.7, 3.2),
        (17.3, 3.8), (17.7, 3.8), (19.9, 2.4), (19.9, 1.2),
    ]
    shape = polygon([(y, z + side * height) for y, height in profile])
    return extrude(Plane.YZ.offset(x - d.LEG_WIDE / 2) * shape, d.LEG_WIDE)
