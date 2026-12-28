"""Part 9, the click tip: a round nose that the spring presses onto the rocker's ridge.

It replaced a steel ball. There is no part 8 any more. The middle of the round
nose is at 0, 0, 0 here.
"""

from math import sqrt

from build123d import Axis, Box, Edge, Face, Plane, Pos, ThreePointArc, Wire, revolve

from . import dimensions as d


def make():
    r = d.TIP_WIDE / 2
    top = d.TIP_TALL - r
    points = [(r, 0), (r, top - 0.3), (r - 0.3, top), (0, top), (0, -r)]
    edges = [ThreePointArc((0, -r), (r * sqrt(0.5), -r * sqrt(0.5)), (r, 0))]
    edges += [Edge.make_line(a, b) for a, b in zip(points, points[1:])]
    body = revolve(Plane.XZ * Face(Wire(edges)), Axis.Z)
    # Flat sides, so it prints lying down and the nose comes out smooth.
    for side in (1, -1):
        body -= Pos(0, side * (r * 0.7 + 2), 0) * Box(8, 4, 20)
    return body
