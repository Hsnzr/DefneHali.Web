using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(DefneHali.Web.Startup))]

namespace DefneHali.Web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}