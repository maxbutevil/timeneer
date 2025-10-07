using Godot;
using System;

public partial class CardVisual : Control {

  ColorRect frame;
  Tween tween;

  public override void _Ready() {
    frame = GetNode<ColorRect>("Frame");
  }
  public override void _Process(double delta) {

  }
  private void ClearTween() {
    if (tween is not null) {
      tween.CustomStep(1000.0);
      tween.Kill();
      tween = null;
    }
  }
  private Tween NewTween() {
    ClearTween();
    return GetTree().CreateTween().BindNode(this).Parallel();
  }
}
