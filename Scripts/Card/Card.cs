using Godot;
using System;

public partial class Card : Control {

  public static readonly PackedScene scene = ResourceLoader.Load<PackedScene>("res://Scenes/Instances/card.tscn");
  public static Card Instantiate() {
    return scene.Instantiate<Card>();
  }
  
  //[Export] CardVisual visual;
  CardVisual visual;
  public override void _Ready() {
    visual = GetNode<CardVisual>("Visual");
  }
  
}
