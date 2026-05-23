using UnityEngine;
using Mirror;

public class MessageSender : NetworkBehaviour
{
	public struct HelloMessage : NetworkMessage
	{
		public string Text;
	}

	private HelloMessage _helloMessage;

	private void Start()
	{
		_helloMessage.Text = "Hello Client!";
	}

	public void RegistryHelloMessage()
	{
		NetworkClient.RegisterHandler<HelloMessage>(DisplayMessage);
	}

	[Server]
	public void SendHelloMessage(NetworkConnectionToClient client)
	{
		SendMessage(client, _helloMessage);
	}

	[Server]
	private void SendMessage(NetworkConnectionToClient client, HelloMessage message)
	{
		client.Send(message);
	}


	[Client]
	private void DisplayMessage(HelloMessage message)
	{
		Debug.Log(message.Text);
	}
}