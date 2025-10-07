using Godot;
using System;

public partial class Battle : Control {

  Hand hand;
  public override void _Ready() {
    hand = GetNode<Hand>("Hand");

    for (int i = 0; i < 5; i++) {
      var card = Card.Instantiate();
      AddChild(card);
      hand.Add(card);
    }
  }
  public override void _Process(double delta) {
    //base._Process(delta);
  }

}
