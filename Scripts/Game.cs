using Godot;
using System;

public partial class Game : Control {

  [Signal] public delegate void TestEventHandler(int payload);

  public override void _Ready() {
    /*Test += (int payload) => GD.Print($"Signal emitted: {payload}");
    EmitSignal(SignalName.Test, 11);
    EmitSignal(SignalName.Test, 12);*/
  }
  public override void _ExitTree() {

  }
  public override void _Process(double delta) {
    
  }
}
