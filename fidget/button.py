"""Parts 5 and 6, the two buttons. They differ only in their letter."""

from build123d import Plane, Pos, extrude

from . import dimensions as d
from .shapes import circle, hole, letter, rect, rounded_rect, slab


def make(name):
    # A long shank keeps the button from rocking in its guide.
    height = d.CAP_Z + 3.7
    body = slab(rounded_rect(11, height, 0, (d.CAP_Z - 2.7) / 2, 2, 0), 18.5, 8)
    body += slab(rounded_rect(16, d.CAP_HEIGHT, 0, d.CAP_Z + d.CAP_HEIGHT / 2, 0.6, 2), 18.5, 8)

    # The lower end is thinner, to make room for the rocker in front of it.
    body -= hole(rect(20, 20, 0, -3.4), 0, 14.3)

    # This peg rides in the rocker's slot, so the button is pushed and pulled.
    body += slab(circle(d.PEG_D), 15, 4.3)

    top = Plane.XY.offset(d.CAP_Z + d.CAP_HEIGHT)
    return body - extrude(top * Pos(0, 12) * letter(name, 5), -d.LETTER_DEPTH)
