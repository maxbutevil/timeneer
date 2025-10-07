using Godot;
using System;

public partial class Utils : Node {
  public static float Slerp(float from, float to, float a, float b = 0f) {
    //a *= (float)delta;
    //b *= (float)delta;
    float d = to - from;

    if (Math.Abs(d) <= b) {
      return to;
    } else {
      float b_shift = b * (d > 0.0f ? 1.0f : -1.0f);
      float a_shift = a * (d - b_shift);
      return from + a_shift + b_shift;
    }
  }
  public static Vector2 Slerp(Vector2 from, Vector2 to, float a, float b = 0f) {
    //a *= (float)delta;
    //b *= (float)delta;
    Vector2 d = to - from;
    float d_mag = d.Length();

    if (d_mag <= b) {
      return to;
    } else {
      float b_shift = b;
      float a_shift = a * (d_mag - b_shift);
      return from + (a_shift + b_shift) * (d / d_mag);
    }
  }
  public static void SlerpTo(Vector2 from, Vector2 to, float a, float b = 0f) {
    
  }
}
