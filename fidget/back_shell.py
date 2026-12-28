"""Part 1, the back shell: a tray that holds everything."""

from build123d import Plane, chamfer, extrude

from . import dimensions as d
from .shapes import case_outline, circle, edges_at_y, hole, polygon, rect, slab, snap_spots

LEG_TALL = 6.4  # two 2 mm legs with a 2.4 mm slit between them, so they can bend


def make():
    body = slab(case_outline(), d.CASE_DEPTH, 18.6)
    body = chamfer(edges_at_y(body, d.CASE_DEPTH), 2)
    body -= hole(case_outline(-d.WALL), 0, 18.8)

    # Side ribs keep the buttons straight, and stop short of the rocker.
    bars = [rect(1.5, 60, side * (d.REACH + offset), 20) for side in (1, -1) for offset in (-6.55, 6.55)]
    body += slab((bars[0] + bars[1:]) & case_outline(-1), 19, 4.7)

    # The rocker's long hub turns on this post.
    body += slab(circle(5), 19, 11)

    # The roof is open where the buttons drop in from the front.
    body -= hole(rect(11.6, 20, d.REACH, 47) + rect(11.6, 20, -d.REACH, 47), 0, 18.8)
    body -= hole(rect(49.6, 20, 0, 47), 0, 10.5)

    # An upright tunnel holds the click spring and the click tip. Its closed
    # end is lower, so the rocker's flag pin can swing over it.
    body += slab(rect(7, 9, 0, 16.8), 19, 5.1)
    body += slab(rect(7, 6, 0, 21.7), 19, 4.4)
    body -= extrude(Plane.XY.offset(23.4) * circle(4.5, 0, 17.4), -18)

    # A paper clip pushed in here holds the click tip up while the rocker drops in.
    body -= hole(circle(1.4, 0, 13.6))

    # Four boxes take the front shell's snap legs, which click behind a sloped ledge.
    boxes = [rect(7.4, 11, x, z) for x, z in snap_spots()]
    body += slab((boxes[0] + boxes[1:]) & case_outline(-1), 19, 8.7)
    for x, z in snap_spots():
        body -= hole(rect(d.LEG_WIDE + 0.4, LEG_TALL + 0.4, x, z))
        body -= _catch(x, z)
    return body


def _catch(x, z):
    """The space behind one ledge, plus a funnel that guides the legs in.

    It widens at 45 degrees, so it prints without supports and the legs pull
    the case shut.
    """
    half = LEG_TALL / 2 + 0.2
    width = d.LEG_WIDE + 0.4
    behind = polygon([
        (17, z - half), (18.2, z - half - 1.2), (22, z - half - 1.2),
        (22, z + half + 1.2), (18.2, z + half + 1.2), (17, z + half),
    ])
    funnel = polygon([(10, z - half - 1), (11, z - half), (11, z + half), (10, z + half + 1)])
    return extrude(Plane.YZ.offset(x - width / 2) * (behind + funnel), width)
