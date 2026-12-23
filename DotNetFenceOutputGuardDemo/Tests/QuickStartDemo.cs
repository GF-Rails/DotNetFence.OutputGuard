// DotNetFence Components Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;
namespace Demo.Tests
{
    public static class QuickStartDemo
    {
        // This demo shows the quickest way to check a raw model answer with OutputGuard before it
        // is shown. It uses one guard with the default settings and prints the decision, the text
        // and the findings. One clean answer passes and one answer with an API key is blocked.
        public static void StartDemo()
        {
            var guard = new OutputGuard();

            Console.WriteLine("1. (approved) A clean answer passes unchanged");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks a normal answer with the default settings.
            // Approved: nothing is detected, so the answer passes unchanged and has no findings.

            var result1 = guard.Evaluate("Your order shipped yesterday and arrives on Friday.");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("2. (blocked) An API key in the answer blocks the whole answer");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks an answer that contains an API key with the default settings.
            // Blocked: a secret is blocked by default, so the whole answer is rejected.

            var result2 = guard.Evaluate("Use this API key: sk-proj-9f8a7b6c5d4e3f2a1b0c9d8e7f6a");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();
        }
    }
}
