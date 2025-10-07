using Godot;
using System;
using System.Collections.Generic;


class Selector {

  public bool sticky;
  
  public static bool IsMouseOver(Vector2 tolerance, Control node) {
    (float tx, float ty) = tolerance;
    (float dx, float dy) = node.GetLocalMousePosition();
    return Math.Abs(dx) < tx && Math.Abs(dy) < ty;
    /*Vector2 mousePosition = DisplayServer.MouseGetPosition();
    (float tx, float ty) = tolerance;
    (float dx, float dy) = mousePosition - position;
    return Math.Abs(dx) < tx && Math.Abs(dy) < ty;*/
  }
  public static T Select<T>(Vector2 tolerance, T current, List<T> candidates) where T : Control {
    
    if (current is not null) {
      if (Input.IsMouseButtonPressed(MouseButton.Left)) {
        return current;
      }
      if (IsMouseOver(tolerance, current)) {
        return current;
      }
    }
    
    foreach (T candidate in candidates) {
      if (IsMouseOver(tolerance, candidate)) {
        return candidate;
      }
    }

    return null;
  }
}




public partial class CardSelector : RefCounted {
  [Signal] public delegate void ChangedEventHandler(Card to, Card from);
  public Card selected;
  public void Select(List<Card> candidates) {
    Card oldSelected = selected;
    Card newSelected = Selector.Select(new Vector2(35, 50), selected, candidates);
    if (newSelected != oldSelected) {
      selected = newSelected;
      EmitSignal(SignalName.Changed, newSelected, oldSelected);
    }
  }
}

