using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
	[SerializeField] private SubscriptionHandler _subscriptionHandler;
	[SerializeField] private MessageSender _messageSender;

	public override void InstallBindings()
	{
		Container.Bind<SubscriptionHandler>().FromInstance(_subscriptionHandler).AsSingle();
		Container.Bind<MessageSender>().FromInstance(_messageSender).AsSingle();
	}
}