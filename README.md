# 🎮 Smooth 2D Player Movement in Unity

## 🎯 Goal
This project contains a clean, optimized, and professional C# script for 2D player movement in **Unity 6**. The goal was to create a movement logic that is smooth and supports multiple input devices out of the box.

## 🧠 Logic & Features
Instead of using hardcoded keys (`Input.GetKey`), this script uses Unity's Input Manager:
* **`Input.GetAxis("Horizontal")`**: Provides smooth acceleration and deceleration. It automatically works with Keyboard (A/D or Arrows) and Gamepad controllers.
* **`[SerializeField]`**: Used to keep the `speed` variable secure (private) while allowing designers to tweak it in the Unity Inspector without touching the code.
* **`Time.deltaTime`**: Ensures the player moves at the same speed regardless of the computer's frame rate.

## 🚀 How to Use
1. Create a new C# script in Unity named `PlayerMovement`.
2. Copy and paste the code into the script.
3. Attach the script to your Player `GameObject`.
4. Adjust the `speed` value in the Unity Inspector.

---
*Developed by Youssef Lfakir - Future Technical Artist & Game Dev CEO.*
