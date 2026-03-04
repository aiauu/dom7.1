using System;
using System.Collections.Generic;

interface ICommand
{
    void Execute();
    void Undo();
}

class Light
{
    public void On() => Console.WriteLine("Свет включен");
    public void Off() => Console.WriteLine("Свет выключен");
}

class Door
{
    public void Open() => Console.WriteLine("Дверь открыта");
    public void Close() => Console.WriteLine("Дверь закрыта");
}

class Thermostat
{
    private int temperature = 20;
    public void Increase() { temperature++; Console.WriteLine($"Температура: {temperature}°C"); }
    public void Decrease() { temperature--; Console.WriteLine($"Температура: {temperature}°C"); }
}

class LightOnCommand : ICommand
{
    private Light light;
    public LightOnCommand(Light l) { light = l; }
    public void Execute() => light.On();
    public void Undo() => light.Off();
}

class LightOffCommand : ICommand
{
    private Light light;
    public LightOffCommand(Light l) { light = l; }
    public void Execute() => light.Off();
    public void Undo() => light.On();
}

class DoorOpenCommand : ICommand
{
    private Door door;
    public DoorOpenCommand(Door d) { door = d; }
    public void Execute() => door.Open();
    public void Undo() => door.Close();
}

class DoorCloseCommand : ICommand
{
    private Door door;
    public DoorCloseCommand(Door d) { door = d; }
    public void Execute() => door.Close();
    public void Undo() => door.Open();
}

class TempIncreaseCommand : ICommand
{
    private Thermostat thermostat;
    public TempIncreaseCommand(Thermostat t) { thermostat = t; }
    public void Execute() => thermostat.Increase();
    public void Undo() => thermostat.Decrease();
}

class TempDecreaseCommand : ICommand
{
    private Thermostat thermostat;
    public TempDecreaseCommand(Thermostat t) { thermostat = t; }
    public void Execute() => thermostat.Decrease();
    public void Undo() => thermostat.Increase();
}


class RemoteControl
{
    private Stack<ICommand> history = new Stack<ICommand>();
    public void Press(ICommand command)
    {
        command.Execute();
        history.Push(command);
    }
    public void Undo()
    {
        if(history.Count > 0)
        {
            ICommand command = history.Pop();
            command.Undo();
        }
        else Console.WriteLine("Нет команд для отмены");
    }
}

class Program
{
    static void Main()
    {
        Light light = new Light();
        Door door = new Door();
        Thermostat thermostat = new Thermostat();

        RemoteControl remote = new RemoteControl();

        remote.Press(new LightOnCommand(light));
        remote.Press(new DoorOpenCommand(door));
        remote.Press(new TempIncreaseCommand(thermostat));

        Console.WriteLine("Отмена последней команды:");
        remote.Undo();
        remote.Undo();
        remote.Undo();
    }
}