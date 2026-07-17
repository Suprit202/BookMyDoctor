using BookMyDoctor.Utility.Logger;
using System.Runtime.CompilerServices;

namespace BookMyDoctor.Utility.Logger
{
    public abstract class LoggerBase
    {
        protected abstract string LayerName { get; }

        protected void HandleError(
            Exception exception,
            [CallerMemberName] string methodName = "",    
            [CallerFilePath] string filePath = "")       
        {
            var className = Path.GetFileNameWithoutExtension(filePath);

            ErrorLogger.LogError(exception, LayerName, className, methodName);
        }
    }
}