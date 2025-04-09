using Microsoft.AspNet.SignalR.Hubs;
using System;
using Unity;

namespace EELiveChat.WEB
{
    /// <summary>
    /// Unity Hub activator
    /// </summary>
    public class UnityHubActivator : IHubActivator
    {
        private readonly IUnityContainer _container;

        /// <summary>
        /// Paraméteres konstruktor
        /// </summary>
        /// <param name="container">Unity konténer</param>
        public UnityHubActivator(IUnityContainer container)
        {
            _container = container;
        }

        /// <summary>
        /// Hub létrehozása
        /// </summary>
        /// <param name="descriptor">Hub leíró</param>
        public IHub Create(HubDescriptor descriptor)
        {
            if (descriptor == null)
            {
                throw new ArgumentNullException(nameof(descriptor));
            }

            if (descriptor.HubType == null)
            {
                return null;
            }

            var hub = _container.Resolve(descriptor.HubType) ?? Activator.CreateInstance(descriptor.HubType);

            return hub as IHub;
        }
    }
}
