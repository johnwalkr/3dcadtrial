"""The main dimensions of the fidget, in mm and degrees.

Change a number here, then run `python build.py` and the tests. The range in
each comment is what the design was drawn for. Outside it, parts may collide.

Directions: x is to the right, y is from the front face to the back, and z is
up. The rocker's pivot is at x = 0, z = 0. The front face is at y = 0.
"""

from math import cos, radians, sin, tan

# Rocker
REACH = 18.0  # pivot to each button (17.8 to 18.2)
TILT = 12.0  # tilt each way, in degrees (11.5 to 12.2)
ARM = 25.5  # pivot to the pin that swings the flag (25.3 to 25.7)
PLAY = 0.2  # gap around moving pins (0.1 to 0.35)
RIDGE_R = 12.0  # pivot to the click ridge (11.8 to 12.1)
FLAG_PIN_D = 2.8  # pin that swings the flag (2.5 to 3)

# Case
HALF_WIDTH = 34.0  # half the case width (33.8 to 36)
TOP_Z = 40.5  # pivot to the case top (40.3 to 41)
LOW_Z = 11.2  # pivot to the case bottom (11.2 to 13)
CASE_DEPTH = 21.0  # front face to back face
WALL = 2.4  # side wall (2 to 2.4)
LEG_WIDE = 4.0  # snap leg width (3.6 to 4.2)
WINDOW = 11.0  # window for the flag, square (9 to 11)

# Chassis
CHASSIS_THICK = 2.6  # plate thickness (2.4 to 2.6)

# Flag
FLAG_TIP = 20.6  # pivot to the flag's edge (20.4 to 20.8)
HINGE_D = 2.6  # pin that turns in the chassis's 3 mm hole (2.3 to 2.8)

# Buttons
CAP_HEIGHT = 4.5  # (3.5 to 6)
PEG_D = 3.8  # peg that rides in the rocker's slot

# Click tip
TIP_WIDE = 4.0  # width across (3.7 to 4.2)
TIP_TALL = 3.7  # height (3.5 to 4)

# Letters
LETTER_DEPTH = 0.6  # sunk, to fill with paint

# Worked out from the numbers above. Do not type values in here.
TRAVEL = REACH * tan(radians(TILT))  # button movement each way from level
CAP_Z = TOP_Z + TRAVEL  # a cap lands on the roof when it is fully down
# At this height, a full tilt turns the flag by exactly 90 degrees.
FLAG_PIVOT_Z = ARM * (cos(radians(TILT)) + sin(radians(TILT)))
SNAP_X = HALF_WIDTH - 5.5  # centre of the snap legs, left and right
SNAP_Z = (32.0, 3.0)  # centres of the upper and lower snap legs
