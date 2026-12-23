# Lab 16 - Dependency Injection Design Pattern

Zahid Bin Naseer (25-ST-072), 3rd Semester Software Engineering Technology, Section B
Punjab Tianjin University of Technology, Lahore
Course: Software Modeling Technologies (Lab) - Sir Umar Hayat

## Objective
To implement Dependency Injection: the MessageService receives its message sender from outside (through the constructor) instead of creating it itself, so Email and SMS senders can be swapped easily.

## How to Run
1. Open this folder in Visual Studio, or open a terminal in this folder.
2. Run the project:
   ```
   dotnet run
   ```

## Files
- `IMessageSender.cs` - sender interface
- `EmailSender.cs`, `SmsSender.cs` - concrete senders
- `MessageService.cs` - uses the injected sender
- `Program.cs` - injects EmailSender, then SmsSender

## Expected Output
```
Dependency Injection Design Pattern
Email: Welcome to Home Decor Store, Zahid!
SMS: Welcome to Home Decor Store, Zahid!
```
