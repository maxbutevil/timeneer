using Godot;
using System;
using System.Collections.Generic;

public partial class Hand : Control {

  const float SPACING = 76.0f;

  public readonly List<Card> cards = [];
  public readonly CardSelector selector = new();
  
  public void Add(Card card) {
    cards.Add(card);
  }
  public bool Remove(Card card) {
    return cards.Remove(card);
  }
  public override void _Process(double delta) {
    selector.Select(cards);

    for (int i = 0; i < cards.Count; i++) {
      var card = cards[i];
      var targetX = SPACING * (i + 0.5f - cards.Count / 2.0f);
      var targetY = card == selector.selected ? -10f : 0f;
      var targetPosition = Position + new Vector2(targetX, targetY);

      card.Position = Utils.Slerp(
        card.Position,
        targetPosition,
        0.05f,
        0.5f
      );
    }
  }
  
}
