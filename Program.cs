using System;

namespace Coding.Exercise
{
    public interface ILoggingService
    {
        void Log(string message);
    }

    public class LoggingService : ILoggingService
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
        }
    }

    public class MyClassConstructorInjection
    {
        private readonly ILoggingService _loggingService;
        
        // 1. CONSTRUCTOR INJECTION: The dependency is passed in when the object is created.
        public MyClassConstructorInjection(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public void PerformAction()
        {
            _loggingService.Log("Constructor Injection: Logging message.");
        }
    }

    public class MyClassSetterInjection
    {
        // 2. SETTER INJECTION: The dependency is passed in via a public property.
        public ILoggingService LoggingService { private get; set; }

        public void PerformAction()
        {
            LoggingService.Log("Setter Injection: Logging message.");
        }
    }

    public interface IDependencyInjector
    {
        void SetDependency(ILoggingService loggingService);
    }

    public class MyClassInterfaceInjection : IDependencyInjector
    {
        private ILoggingService _loggingService;
        
        // 3. INTERFACE INJECTION: The dependency is passed in via a method forced by an interface.
        public void SetDependency(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        public void PerformAction()
        {
            _loggingService.Log("Interface Injection: Logging message.");
        }
    }

    public class Exercise
    {
        public void Run()
        {
            // We create the service ONCE here...
            var loggingService = new LoggingService();

            // ...and then inject it using the three different methods!

            var constructorInjection = new MyClassConstructorInjection(loggingService);
            constructorInjection.PerformAction();

            var setterInjection = new MyClassSetterInjection { LoggingService = loggingService };
            setterInjection.PerformAction();

            var interfaceInjection = new MyClassInterfaceInjection();
            interfaceInjection.SetDependency(loggingService);
            interfaceInjection.PerformAction();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Exercise ex = new Exercise();
            ex.Run();
        }
    }
}