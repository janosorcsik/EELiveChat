using EELiveChat.DAL.Interfaces.Services;
using EELiveChat.DAL.Interfaces.UnitOfWork;
using EELiveChat.DAL.Services;
using EELiveChat.DAL.UnitOfWork;
using EELiveChat.WEB.Controllers;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System;
using Unity;
using Unity.Injection;

namespace EELiveChat.WEB
{
    /// <summary>
    /// Specifies the Unity configuration for the main container.
    /// </summary>
    public static class UnityConfig
    {
        #region Unity Container

        private static readonly Lazy<IUnityContainer> container =
            new Lazy<IUnityContainer>(() =>
            {
                var container = new UnityContainer();
                RegisterTypes(container);
                return container;
            });

        /// <summary>
        /// Configured Unity Container.
        /// </summary>
        public static IUnityContainer Container => container.Value;

        #endregion

        /// <summary>
        /// Registers the type mappings with the Unity container.
        /// </summary>
        /// <param name="container">The unity container to configure.</param>
        /// <remarks>
        /// There is no need to register concrete types such as controllers or
        /// API controllers (unless you want to change the defaults), as Unity
        /// allows resolving a concrete type even if it was not previously
        /// registered.
        /// </remarks>
        public static void RegisterTypes(IUnityContainer container)
        {
            // NOTE: To load from web.config uncomment the line below.
            // Make sure to add a Unity.Configuration to the using statements.
            // container.LoadConfiguration();

            // TODO: Register your type's mappings here.
            // container.RegisterType<IProductRepository, ProductRepository>();

            container.RegisterType<IDALContext, DALContext>();
            container.RegisterType<IMessageService, MessageService>();
            container.RegisterType<BaseController>(new InjectionConstructor());
            GlobalHost.DependencyResolver.Register(typeof(IHubActivator), () => new UnityHubActivator(Container));
        }
    }
}
