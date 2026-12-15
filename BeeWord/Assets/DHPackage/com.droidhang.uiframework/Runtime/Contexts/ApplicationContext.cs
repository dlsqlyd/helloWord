

using DH.UIFramework.Services;
using UnityEngine;

namespace DH.UIFramework.Contexts
{
    /// <summary>
    /// ApplicationContext
    /// </summary>
    public class ApplicationContext : Context
    {
        public ApplicationContext() : this(null)
        {
        }

        public ApplicationContext(IServiceContainer container) : base(container, null)
        {

        }
        
        [RuntimeInitializeOnLoadMethod]
        static void InitBindingEnv()
        {
            var context = Context.GetApplicationContext();

            /* Initialize the data binding service */
            BindingServiceBundle bundle = new BindingServiceBundle(context.GetContainer());
            bundle.Start();
        }
    }
}
