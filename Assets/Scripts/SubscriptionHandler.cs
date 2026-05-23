using System.Collections.Generic;
using Mirror;
using System.Threading.Tasks;
using Zenject;

public class SubscriptionHandler : NetworkBehaviour
{
	public struct SubscribeRequest : NetworkMessage { }
	public struct UnsubscribeRequest : NetworkMessage { }

	[Inject] private MessageSender _messageSender;

	private HashSet<NetworkConnectionToClient> _subscribedClients = new();
	bool _isServerWork = false;

	public override void OnStartServer()
	{
		NetworkServer.RegisterHandler<SubscribeRequest>(SubscribeClient);
		NetworkServer.RegisterHandler<UnsubscribeRequest>(UnsubscribeClient);
		NetworkServer.OnDisconnectedEvent += ClientDisconnected;
		_isServerWork = true;
		SendMessageLoop();
	}

	public override void OnStopServer()
	{
		_isServerWork = false;
	}

	public override void OnStartClient()
	{
		Subscribe();
	}

	[Server]
	private void SubscribeClient(NetworkConnectionToClient client, SubscribeRequest subscribeRequest)
	{
		_subscribedClients.Add(client);
		_messageSender.SendHelloMessage(client);
	}

	[Server]
	private void UnsubscribeClient(NetworkConnectionToClient client, UnsubscribeRequest unsubscribeRequest)
	{
		_subscribedClients.Remove(client);
	}

	[Server]
	private void SendToAllSubs()
	{
		foreach (var client in _subscribedClients)
		{
			_messageSender.SendHelloMessage(client);
		}
	}

	public void ClientDisconnected(NetworkConnectionToClient client)
	{
		_subscribedClients.Remove(client);
	}

	[Client]
	public void Subscribe()
	{
		NetworkClient.Send(new SubscribeRequest());
		_messageSender.RegistryHelloMessage();
	}

	[Server]
	public async void SendMessageLoop()
	{
		while (_isServerWork)
		{
			await Task.Delay(2000);
			SendToAllSubs();
		}
	}
}