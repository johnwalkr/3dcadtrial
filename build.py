"""Make the CAD files: run `python build.py`. They go in the build folder."""

from pathlib import Path

from build123d import export_step, export_stl

from fidget.assembly import assemble, lay_flat, make_parts

OUT = Path(__file__).parent / "build"


def main():
    for folder in ("step", "stl"):
        (OUT / folder).mkdir(parents=True, exist_ok=True)
    parts = make_parts()
    for name, part in parts.items():
        flat = lay_flat(name, part)
        flat.label = name
        export_step(flat, OUT / "step" / f"{name}.step")
        export_stl(flat, OUT / "stl" / f"{name}.stl", tolerance=0.01, angular_tolerance=0.1)
        size = flat.bounding_box().size
        print(f"{name:26}{size.X:7.2f} x{size.Y:6.2f} x{size.Z:6.2f} mm")
    export_step(assemble(parts), OUT / "step" / "assembly-A-pressed.step")
    print(f"Saved in {OUT}")


if __name__ == "__main__":
    main()
