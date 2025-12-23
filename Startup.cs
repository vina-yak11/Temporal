using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Temporal.Startup))]
namespace Temporal
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
