using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SeekerGateway.Startup))]
namespace SeekerGateway
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app); 
        }
    }
}

