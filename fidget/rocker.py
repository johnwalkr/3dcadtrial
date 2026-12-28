"""Part 4, the rocker: a see-saw, so one button can only go down if the other comes up."""

from build123d import chamfer, fillet

from . import dimensions as d
from .shapes import circle, edges_at_y, hole, polygon, rect, round_edges, rounded_rect, slab, slot

HUB_BACK = 18.6


def make():
    beam = slot((-d.REACH - 0.2, 0), (d.REACH + 0.2, 0), 8)
    mast = slot((0, 0), (0, d.ARM), 11, end_width=7)
    outline = beam + mast
    inner_corners = [v for v in outline.vertices() if abs(v.X) < 8 and abs(v.Y) < 4.01]
    body = slab(fillet(inner_corners, 3), 13.2, 2.6)

    # A long hub keeps the rocker square on its post.
    body += slab(circle(10.4) + rounded_rect(18.6, 7.6, 0, 0, 1, 1), HUB_BACK, 6.3)

    # The click tip climbs this ridge halfway over, and rests on either side of
    # it. It is on the rocker because friction works on a short arm here. On a
    # button it could stick halfway.
    ridge = polygon(
        [(-5, 3), (5, 3), (5, 9.5), (2.3, 9.5), (0, d.RIDGE_R + 0.15), (-2.3, 9.5), (-5, 9.5)],
        [0, 0, 0.5, 0, 0.3, 0, 0.5],
    )
    body += slab(ridge, HUB_BACK, 6.3)

    # This pin swings the flag. It is part of the rocker, so nothing can work loose.
    pin = slab(circle(d.FLAG_PIN_D, 0, d.ARM), 11, 7)
    body += chamfer(edges_at_y(pin, 4), 0.4)

    # The rocker turns on the back shell's post.
    bore = 5 + 2 * d.PLAY
    body -= hole(circle(bore))
    # Slots, since the buttons go straight up and down while the rocker swings.
    for side in (1, -1):
        middle = side * (d.REACH + 0.2)
        body -= hole(slot((middle - 0.5, 0), (middle + 0.5, 0), d.PEG_D + 2 * d.PLAY))

    # Clears the squashed first layer around the bore.
    return chamfer(round_edges(edges_at_y(body, HUB_BACK), bore), 0.4)
