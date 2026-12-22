// DotNetFenceComponents Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;
namespace Demo
{
    class Program
    {
        // StartDemo in each demo file is demo only, not part of the component.
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("=========================================================");
                Console.WriteLine("=========== DotNetFenceComponents.com Demo ================");
                Console.WriteLine("[Licensing Status] " + DotNetFenceLicense.Status);
                Console.WriteLine("[Version] " + DotNetFenceInfo.Description);
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Quick Start (check a model answer before it is shown or parsed)");
                Console.WriteLine("2. Size, characters, canary tokens and prompt leaks");
                Console.WriteLine("3. Links, active content and data leaving through URLs");
                Console.WriteLine("4. Personal data and secrets");
                Console.WriteLine("5. JSON answers (strict parsing, schema rules, typed objects)");
                Console.WriteLine("6. Users (the signed-in user becomes the context)");
                Console.WriteLine("7. Audit (every decision sent to your audit log)");
                Console.WriteLine("8. Your own policy and dependency injection");
                Console.WriteLine("9. About OutputGuard");
                Console.WriteLine("10. Exit");
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine()?.Trim('\uFEFF', ' ', '\t');
                Console.WriteLine();
                if (choice is null) return;
                switch (choice)
                {
                    case "1": Demo.Tests.QuickStartDemo.StartDemo(); break;
                    case "2": Demo.Tests.BoundsAndLeakDemo.StartDemo(); break;
                    case "3": Demo.Tests.LinksDemo.StartDemo(); break;
                    case "4": Demo.Tests.PiiAndSecretsDemo.StartDemo(); break;
                    case "5": Demo.Tests.JsonDemo.StartDemo(); break;
                    case "6": Demo.Tests.UsersDemo.StartDemo(); break;
                    case "7": Demo.Tests.AuditDemo.StartDemo(); break;
                    case "8": Demo.Tests.PolicyAuditAndDiDemo.StartDemo(); break;
                    case "9": About(); break;
                    case "10": return;
                    default: Console.WriteLine("Invalid selection.\n"); break;
                }
            }
        }
        static void About()
        {
            Console.WriteLine(DotNetFenceInfo.Report());
            Console.WriteLine("DotNetFence OutputGuard is a free component. No license key is needed.");
            Console.WriteLine("Also from DotNetFenceComponents.com: RagGuard, Guardrails and AgentShield.");
            Console.WriteLine();
        }
    }
}
