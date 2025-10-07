using Godot;
using System;
using System.Collections.Generic;

public partial class Pile : TextureRect {

  public readonly List<Card> cards = [];

  void Add(Card card) {
    cards.Add(card);
  }
  void Remove(Card card) {
    cards.Remove(card);
  }
  void _Process() {
    foreach (var card in cards) {
      card.Position = Utils.Slerp(
        card.Position,
        Position,
        0.05f,
        0.5f
      );
    }
  }
  
}
