from pathlib import Path
from rfdetr import RFDETRSmall

MODEL_PATH = Path(
    r"C:\Users\sherizze ann layson\source\repos\ChairCounter\ChairCounter\Models\chair_model.pt"
)

IMAGE_PATH = Path(
    r"C:\Users\sherizze ann layson\source\repos\ChairCounter\ChairCounter\Models\test_chairs.jpg"
)

CONFIDENCE_THRESHOLD = 0.70


def main():
    print("Loading custom RF-DETR model...")

    model = RFDETRSmall(pretrain_weights=str(MODEL_PATH))

    print("Model loaded!")
    print("Detecting chairs...")

    detections = model.predict(
        str(IMAGE_PATH),
        threshold=CONFIDENCE_THRESHOLD
    )

    chair_count = len(detections)

    print("--------------------------------")
    print("CHAIR DETECTION RESULTS")
    print("--------------------------------")
    print("Confidence threshold:", CONFIDENCE_THRESHOLD)
    print("Total chairs detected:", chair_count)

    for index, confidence in enumerate(detections.confidence):
        print(f"Chair {index + 1}: {confidence:.2%} confidence")


if __name__ == "__main__":
    main()