"""Small helpers that the parts share."""

from build123d import (
    Circle, Edge, Face, GeomType, Part, Plane, Polygon, Pos, Rectangle,
    Sketch, ThreePointArc, Vector, Wire, extrude, fillet, make_hull,
)

from . import dimensions as d
from .letters import OUTLINES

THROUGH = 200.0  # longer than any part


def front_plane(y=0.0):
    """A plane facing the front, y mm behind the front face. Draw on it in x and z."""
    return Plane(origin=(0, y, 0), x_dir=(1, 0, 0), z_dir=(0, -1, 0))


def slab(sketch, back, thick):
    """A solid from y = back, `thick` mm toward the front."""
    return extrude(front_plane(back) * sketch, thick)


def hole(sketch, front=-THROUGH / 2, depth=THROUGH):
    """A cutter from y = front, `depth` mm toward the back. All the way through by default."""
    return slab(sketch, front + depth, depth)


def rect(width, height, x=0.0, z=0.0):
    return Pos(x, z) * Rectangle(width, height)


def circle(diameter, x=0.0, z=0.0):
    return Pos(x, z) * Circle(diameter / 2)


def polygon(points, radii=None):
    """A polygon. `radii` rounds the corners, one number for each point."""
    turns = sum(a[0] * b[1] - b[0] * a[1] for a, b in zip(points, points[1:] + points[:1]))
    if turns < 0:  # always anticlockwise, so that extrude goes the way the plane faces
        points, radii = points[::-1], radii and radii[::-1]
    shape = Sketch() + Polygon(*points, align=None)
    for point, radius in zip(points, radii or []):
        if radius:
            corner = min(shape.vertices(), key=lambda v: (Vector(*v) - Vector(*point)).length)
            shape = fillet(corner, radius)
    return shape


def rounded_rect(width, height, x, z, low, high):
    """A rectangle with one radius for the two low corners and one for the two high ones."""
    left, right, bottom, top = x - width / 2, x + width / 2, z - height / 2, z + height / 2
    return polygon([(left, bottom), (right, bottom), (right, top), (left, top)], [low, low, high, high])


def slot(start, end, width, end_width=None):
    """A slot between two points. It tapers if `end_width` is given."""
    ends = circle(width, *start) + circle(end_width or width, *end)
    return Sketch() + make_hull(ends.edges())


def case_outline(grow=0.0):
    """The outside of the case, or a smaller copy of it if `grow` is negative."""
    return rounded_rect(
        2 * (d.HALF_WIDTH + grow), d.TOP_Z + d.LOW_Z + 2 * grow,
        0, (d.TOP_Z - d.LOW_Z) / 2, low=13 + grow, high=6 + grow,
    )


def snap_spots():
    """The centres of the four snap legs."""
    return [(x, z) for x in (d.SNAP_X, -d.SNAP_X) for z in d.SNAP_Z]


def letter(name, height):
    """A letter as a flat shape. Its baseline is at y = 0 and it is centred on x = 0."""
    faces = []
    for outline in OUTLINES[name]:
        edges, here = [], outline[0]
        for step in outline[1:]:
            if isinstance(step[0], tuple):
                middle, end = step
                edges.append(ThreePointArc(here, middle, end))
            else:
                end = step
                edges.append(Edge.make_line(here, end))
            here = end
        faces.append(Face(Wire(edges)))
    return (Sketch() + faces[0] - faces[1:]).scale(height)


def edges_at_y(part, y):
    """The edges that lie flat at depth y."""
    return part.edges().filter_by(
        lambda e: abs(e.bounding_box().min.Y - y) < 1e-4 and abs(e.bounding_box().max.Y - y) < 1e-4
    )


def round_edges(edges, diameter):
    """Only the circles of this diameter."""
    return edges.filter_by(GeomType.CIRCLE).filter_by(lambda e: abs(e.radius - diameter / 2) < 1e-4)
