
import sys
from pathlib import Path
from rfdetr import RFDETRSmall

# Model settings
MODEL_PATH = Path(__file__).resolve().parent.parent / "Models" / "chair_model.pt"
CONFIDENCE_THRESHOLD = 0.62


def main():
    # Get image path from the C# application
    if len(sys.argv) < 2:
        print("ERROR: No image path provided.")
        sys.exit(1)

    image_path = Path(sys.argv[1])

    if not MODEL_PATH.exists():
        print("ERROR: Model file not found.")
        sys.exit(1)

    if not image_path.is_file():
        print("ERROR: Image file not found.")
        sys.exit(1)

    # Load the trained model
    model = RFDETRSmall(
        pretrain_weights=str(MODEL_PATH),
        num_classes=1
    )

    # Detect chairs
    detections = model.predict(
        str(image_path),
        threshold=CONFIDENCE_THRESHOLD
    )

    # Count detections above the threshold
    chair_count = len(detections)

    # Return a result that C# can read
    print(f"CHAIR_COUNT={chair_count}", flush=True)


if __name__ == "__main__":
    main()
