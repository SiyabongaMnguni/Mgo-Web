using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Mgobhozi_Web_System.Startup))]
namespace Mgobhozi_Web_System
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
