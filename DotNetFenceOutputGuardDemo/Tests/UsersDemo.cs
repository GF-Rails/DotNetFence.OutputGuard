// DotNetFence Components Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DotNetFence.OutputGuard;
namespace Demo.Tests
{
    public static class UsersDemo
    {
        // This demo shows how the signed-in user of your application (a ClaimsPrincipal) becomes
        // an OutputContext. Its user id goes to the audit log and can be read by a policy.
        // Approved examples come first, blocked examples after.
        public static void StartDemo()
        {
            var guard = new OutputGuard();

            Console.WriteLine("1. (approved) An anonymous user receives a clean answer");
            // API: OutputGuard, DotNetFenceUser, OutputContext, OutputFinding, DotNetFenceUser.Create, OutputContext.FromPrincipal, OutputContext.UserId, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message
            // Creates a user without a user id and converts it to a context.
            // Approved: the answer has no finding, so it passes. The UserId is empty.

            var user1 = DotNetFenceUser.Create();
            var context1 = OutputContext.FromPrincipal(user1);

            var result1 = guard.Evaluate("Your order shipped yesterday.", context1);
            Console.WriteLine("   UserId:   " + context1.UserId);
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A signed-in user created with DotNetFenceUser");
            // API: OutputGuard, DotNetFenceUser, OutputFinding, DotNetFenceUser.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message
            // Creates a signed-in principal from a plain user id and passes it directly.
            // Approved: the answer has no finding, so it passes. The user id is bob.

            var user2 = DotNetFenceUser.Create("bob");

            var result2 = guard.Evaluate("Your order shipped yesterday.", user2);
            Console.WriteLine("   UserId:   " + user2.Identity?.Name);
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A signed-in user from a ClaimsPrincipal");
            // API: OutputGuard, ClaimsPrincipal, ClaimsIdentity, Claim, OutputContext, OutputFinding, OutputContext.FromPrincipal, OutputContext.UserId, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message
            // Builds a sample principal; in your app, use the existing ClaimsPrincipal, such as HttpContext.User.
            // Approved: the answer has no finding, so it passes. The UserId is taken from the user.

            var claims3 = new List<Claim>();
            claims3.Add(new Claim(ClaimTypes.Name, "ann"));
            var identity3 = new ClaimsIdentity(claims3, "demo");
            var user3 = new ClaimsPrincipal(identity3);
            var context3 = OutputContext.FromPrincipal(user3, "users-3");

            var result3 = guard.Evaluate("Your order shipped yesterday.", context3);
            Console.WriteLine("   UserId:   " + context3.UserId);
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A user with a tenant and roles");
            // API: OutputGuard, DotNetFenceUser, OutputContext, OutputFinding, DotNetFenceUser.Create, OutputContext.FromPrincipal, OutputContext.UserId, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message
            // Creates a user with a tenant and a role. The context keeps only the user id.
            // Approved: the answer has no finding, so it passes. The UserId is still bob.

            var roles4 = new string[] { "admin" };
            var user4 = DotNetFenceUser.Create("bob", "acme", roles4);
            var context4 = OutputContext.FromPrincipal(user4);

            var result4 = guard.Evaluate("Your order shipped yesterday.", context4);
            Console.WriteLine("   UserId:   " + context4.UserId);
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("5. (approved) The audit log stores the user as a hash");
            // API: OutputGuard, AuditLog, OutputGuardOptions, DotNetFenceUser, OutputContext, OutputFinding, OutputGuardOptions.AuditLog, AuditLogMode.Create, DotNetFenceUser.Create, OutputContext.FromPrincipal, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId
            // Checks a clean answer for bob, then reads the log.
            // Approved: the entries name the caller as a hash, not as bob.

            var log5 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options5 = new OutputGuardOptions();
            options5.AuditLog = log5;
            var guard5 = new OutputGuard(options5);
            var user5 = DotNetFenceUser.Create("bob");
            var context5 = OutputContext.FromPrincipal(user5);

            var result5 = guard5.Evaluate("Your order shipped yesterday.", context5);
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            foreach (var entry in log5.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("6. (approved) The audit log stores the user id as it is");
            // API: OutputGuard, AuditLog, OutputGuardOptions, DotNetFenceUser, OutputContext, OutputFinding, OutputGuardOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, OutputGuardOptions.AuditLog, AuditLogMode.Create, DotNetFenceUser.Create, OutputContext.FromPrincipal, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId
            // Sets the caller mode to Raw, checks a clean answer for bob, then reads the log.
            // Approved: the entries name bob as the caller.

            var log6 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options6 = new OutputGuardOptions();
            options6.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options6.AuditLog = log6;
            var guard6 = new OutputGuard(options6);
            var user6 = DotNetFenceUser.Create("bob");
            var context6 = OutputContext.FromPrincipal(user6);

            var result6 = guard6.Evaluate("Your order shipped yesterday.", context6);
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            foreach (var entry in log6.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) A social security number is blocked for a signed-in user");
            // API: OutputGuard, OutputGuardOptions, DotNetFenceUser, OutputContext, OutputFinding, OutputGuardOptions.Ssn, SensitiveDataAction.Block, DotNetFenceUser.Create, OutputContext.FromPrincipal, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message
            // Sets the Ssn option to Block and converts the signed-in user to a context.
            // Blocked: the answer contains a social security number and Ssn is set to Block.

            var options7 = new OutputGuardOptions();
            options7.Ssn = SensitiveDataAction.Block;
            var guard7 = new OutputGuard(options7);
            var user7 = DotNetFenceUser.Create("bob");
            var context7 = OutputContext.FromPrincipal(user7);

            var result7 = guard7.Evaluate("Your SSN is 123-45-6789.", context7);
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Text:     " + result7.SanitizedText);
            foreach (OutputFinding f in result7.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) An anonymous user, the answer contains a secret");
            // API: OutputGuard, DotNetFenceUser, OutputContext, OutputFinding, DotNetFenceUser.Create, OutputContext.FromPrincipal, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message
            // Converts an anonymous user to a context and checks an answer that contains a key.
            // Blocked: Secrets is Block by default, so not being signed in changes nothing.

            var user8 = DotNetFenceUser.Create();
            var context8 = OutputContext.FromPrincipal(user8);

            var result8 = guard.Evaluate("Key AKIAIOSFODNN7EXAMPLE", context8);
            Console.WriteLine("   Decision: " + result8.Decision);
            Console.WriteLine("   Text:     " + result8.SanitizedText);
            foreach (OutputFinding f in result8.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " - " + f.Message);
            Console.WriteLine();
        }
    }
}
