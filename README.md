# 📊 SimpleAnalytics for Unity

A lightweight helper for logging custom analytics events to **Firebase Analytics** with a clean and simple API.

---

## 🚀 What is it?

**SimpleAnalytics** is a static utility that allows you to send Firebase Analytics events from anywhere in your Unity project using one short, readable line of code.

It automatically handles type conversion and parameter formatting — **no boilerplate required**.

---

## ✅ Features

- 🔹 One function to log all events
- 🔹 Supports multiple parameter types:
  - `int`, `long`, `float`, `double`, `bool`, `string`
- 🔹 Converts unsupported types to string automatically
- 🔹 Perfect for clean, maintainable analytics tracking in Unity

---

## 📌 Installation

1. Install **Firebase Analytics SDK** in Unity  
   (via Firebase Unity SDK or UPM packages)
2. Add `SimpleAnalytics.cs` to your project
3. Initialize Firebase normally in your game startup scene

✔ That’s it — ready to use!

---

## 🧪 Usage Examples

### Log a simple event
```csharp
SimpleAnalytics.Log("game_started");
SimpleAnalytics.Log("player_dead",("damage",5));


