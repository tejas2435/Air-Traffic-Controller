# ✈️ Air Traffic Controller Game (VR)

A Virtual Reality Air Traffic Control simulation developed in Unity that allows players to manage aircraft operations at an airport. Players act as an Air Traffic Controller by assigning landing aircraft to available stands, monitoring aircraft movement, preventing conflicts, and ensuring smooth airport operations in an immersive VR environment.

Live Demo : https://play.unity.com/api/v1/games/game/a564be52-eb2c-4b93-83a6-7d3c5140b342/build/latest/frame


---

## 📌 Overview

The Air Traffic Controller Game is designed to simulate real-world airport ground management in Virtual Reality. The game focuses on aircraft landing, taxiing, stand allocation, departures, and airport traffic management while providing an engaging learning experience.

The project demonstrates airport operation workflows and introduces users to the responsibilities of an Air Traffic Controller through interactive gameplay.

---

## 🎯 Features

- Immersive VR environment
- Aircraft landing simulation
- Dynamic stand assignment
- Taxi path navigation
- Aircraft departure management
- Flight information panel
- Upcoming flights dashboard
- Real-time airport operations
- Collision avoidance system
- Interactive UI panels
- Smooth aircraft animations
- Airport environment with multiple stands

---

## 🛠 Technologies Used

- Unity
- C#
- Unity XR Toolkit
- XR Interaction Toolkit
- Visual Studio

---

## 🎮 Gameplay

### Landing

- Aircraft arrive automatically.
- The player monitors incoming flights.
- Select an available stand for each aircraft.

### Taxiing

- Aircraft follows assigned taxi route.
- Moves toward allocated stand.
- Stops after reaching destination.

### Stand Management

- Airport contains multiple parking stands.
- Only available stands can be assigned.
- Stand becomes free after aircraft departure.

### Departure

- Aircraft requests departure.
- Player clears aircraft.
- Aircraft taxis to runway and exits airport.

---

## 🏗 Project Structure

```
Assets/
│
├── Scripts/
│   ├── GameManager.cs
│   ├── PlaneController.cs
│   ├── FlightManager.cs
│   ├── UIManager.cs
│   ├── TaxiPath.cs
│   └── StandManager.cs
│
├── Prefabs/
│
├── Scenes/
│
├── Materials/
│
├── Models/
│
├── Animations/
│
└── UI/
```

---

## 🧠 Core Modules

### Flight Management

- Generate incoming aircraft
- Maintain flight queue
- Track aircraft status

### Stand Allocation

- Assign aircraft to available stands
- Prevent duplicate assignments
- Update stand occupancy

### Aircraft Controller

- Aircraft movement
- Taxi navigation
- Rotation handling
- Speed control

### UI System

- Flight Information
- Stand Selection
- Aircraft Status
- Notifications

### Game Manager

- Controls complete game flow
- Initializes airport
- Updates flight operations
- Handles game events

---

## 🚀 Installation

### Clone Repository

```bash
git clone https://github.com/tejas2435/AirTrafficControllerGame.git
```

### Open Project

1. Open Unity Hub
2. Add Project
3. Select project folder
4. Open using supported Unity version

---

## ▶ Running the Project

1. Open the Main Scene.
2. Connect VR headset (optional).
3. Press Play.
4. Monitor arriving aircraft.
5. Assign available stands.
6. Manage departures efficiently.

---

## 🎯 Future Improvements

- AI-controlled aircraft
- Weather system
- Emergency landing scenarios
- Fuel management
- Multiplayer ATC
- Voice command support
- Multiple airports
- Day/Night cycle
- Aircraft scheduling
- Performance scoring system

---

## 📈 Learning Outcomes

This project demonstrates knowledge of:

- Virtual Reality Development
- Unity Game Development
- Object-Oriented Programming
- Game State Management
- Interactive UI Design
- Aircraft Movement Simulation
- Path Navigation
- Event-driven Programming
- Airport Operation Logic
- XR Development

---

## 👨‍💻 Author

**Tejas Mistry**

Computer Engineering Professional

GitHub: https://github.com/tejs2435

LinkedIn: https://linkedin.com/in/tejasmistry77

---

## 📄 License

This project is developed for educational and portfolio purposes.

MIT License

```

⭐ If you found this project useful, consider giving it a star.
