"""Checks the scripts against the parts that were printed, and checks the fit."""

from itertools import combinations
from pathlib import Path

import pytest
from build123d import Vertex, import_step

from fidget import dimensions as d
from fidget.assembly import PARTS, assemble, flag_turn, lay_flat, make_parts

REFERENCE = Path(__file__).parent / "reference"


@pytest.fixture(scope="module")
def parts():
    return make_parts()


def points_on(part):
    """Every corner, and points along every edge."""
    points = [v.center() for v in part.vertices()]
    for edge in part.edges():
        points += [edge @ t for t in (0.25, 0.5, 0.75)]
    return points


def farthest(points, part):
    shell = part.shells()[0]
    return max(shell.distance_to(Vertex(*p)) for p in points)


@pytest.mark.parametrize("name", PARTS)
def test_same_as_printed(parts, name):
    """Compares a part with the STEP file that was printed, to within 0.002 mm."""
    new = lay_flat(name, parts[name])
    old = import_step(REFERENCE / f"{name}.step")
    assert len(new.solids()) == 1 and new.is_valid
    assert new.volume == pytest.approx(old.volume, abs=0.01)
    assert farthest(points_on(new), old) < 0.002
    assert farthest(points_on(old), new) < 0.002


def shared_volume(a, b):
    common = a & b
    if common is None:
        return 0.0
    return common.volume if hasattr(common, "volume") else sum(s.volume for s in common)


@pytest.mark.parametrize("tilt", [d.TILT, d.TILT / 2, 0, -d.TILT / 2, -d.TILT])
def test_parts_do_not_overlap(parts, tilt):
    """Moves the buttons from A pressed to B pressed."""
    # These pairs touch on purpose, so they may share a little space.
    allowed = {
        # The snap legs press lightly on their ledges, to pull the case shut.
        ("1-back-shell", "2-front-shell"): 1.5,
        # A spring holds the click tip against the ridge.
        ("4-rocker-with-pin", "9-click-tip"): 0.2,
    }
    placed = assemble(parts, tilt).children
    if abs(tilt) < d.TILT:  # the ridge lifts the click tip here, which is not drawn
        placed = [p for p in placed if p.label != "9-click-tip"]
    for a, b in combinations(placed, 2):
        limit = allowed.get((a.label, b.label), 0.001)
        assert shared_volume(a, b) < limit, f"{a.label} overlaps {b.label}"


def test_flag_turns_a_quarter():
    assert flag_turn(d.TILT) == pytest.approx(0, abs=1e-6)
    assert flag_turn(-d.TILT) == pytest.approx(90, abs=1e-6)
