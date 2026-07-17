using BookMyDoctor.Utility.Logger;

namespace BookMyDoctor.Service.Services.ServicesBase
{
    public abstract class ServiceBase : LoggerBase
    {
        protected override string LayerName => "Service";
    }
}