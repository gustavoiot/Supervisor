using Supervisor.Core.Models;

namespace Supervisor.Core.Services;

public sealed class ModuleSessionService
{
    public ModuleSessionState State { get; private set; } = ModuleSessionState.Disconnected;
    public string LastMessage { get; private set; } = "desconectado";

    public void StartConnection()
    {
        State = ModuleSessionState.Connecting;
        LastMessage = "conectando modulo";
    }

    public void MarkApiConfigured()
    {
        State = ModuleSessionState.Configuring;
        LastMessage = "configurando API/rede";
    }

    public void MarkActive()
    {
        State = ModuleSessionState.Active;
        LastMessage = "modulo ativo";
    }

    public void MarkError(string message)
    {
        State = ModuleSessionState.Error;
        LastMessage = message;
    }

    public void Disconnect()
    {
        State = ModuleSessionState.Disconnected;
        LastMessage = "desconectado";
    }
}
