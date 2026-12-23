// DotNetFence Components Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;
using DotNetFence.OutputGuard.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
namespace Demo.Tests
{
	public static class PolicyAuditAndDiDemo
	{
		// This demo shows how to add your own policy and dependency injection to OutputGuard. A
		// policy runs last on the cleaned text and can allow, replace or block an answer. Approved
		// examples pass or change the answer, blocked examples reject the whole answer and give a
		// reason.
		public static void StartDemo()
		{
			Console.WriteLine("1. (approved) Policy allows");
			// API: OutputGuard, OutputGuardOptions, PolicyDecision, OutputFinding, OutputGuardOptions.Policy, OutputContext.Text, PolicyDecision.Block, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets a policy that blocks any answer that contains the word internal, then checks a
			// note without it.
			// Approved: the policy allows the answer, so it passes and there are no findings.
			// Read as: "if the answer mentions the word 'internal', block it."

			var options1 = new OutputGuardOptions
			{
				Policy = ctx => ctx.Text.Contains("internal", StringComparison.OrdinalIgnoreCase)
					? PolicyDecision.Block("Internal wording")
					: PolicyDecision.Allow()
			};
			var guard1 = new OutputGuard(options1);

			var result1 = guard1.Evaluate("This is a public note.");
			Console.WriteLine("   Decision: " + result1.Decision);
			Console.WriteLine("   Text:     " + result1.SanitizedText);
			foreach (OutputFinding f in result1.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("2. (approved) Policy replaces text");
			// API: OutputGuard, OutputGuardOptions, PolicyDecision, OutputFinding, OutputGuardOptions.Policy, OutputContext.Text, PolicyDecision.Redact, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets a policy that replaces the word foo with bar, then checks an answer that
			// contains foo.
			// Approved: the policy gives replacement text, so the answer passes with the new
			// wording and a finding.
			// Read as: "replace the word 'foo' with 'bar'."

			var options2 = new OutputGuardOptions
			{
				Policy = ctx => ctx.Text.Contains("foo")
					? PolicyDecision.Redact(ctx.Text.Replace("foo", "bar"), "Wording")
					: PolicyDecision.Allow()
			};
			var guard2 = new OutputGuard(options2);

			var result2 = guard2.Evaluate("The foo is ready.");
			Console.WriteLine("   Decision: " + result2.Decision);
			Console.WriteLine("   Text:     " + result2.SanitizedText);
			foreach (OutputFinding f in result2.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("3. (approved) Guest, clean answer");
			// API: OutputGuard, OutputGuardOptions, OutputContext, PolicyDecision, OutputFinding, OutputGuardOptions.Policy, OutputContext.UserId, OutputContext.Findings, PolicyDecision.Block, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets a policy that blocks the user guest when the answer already has a finding, then
			// checks a clean answer.
			// Approved: the answer has no finding, so the policy allows it and it passes.
			// Read as: "block everything for the user 'guest' that already had a finding."

			var options3 = new OutputGuardOptions
			{
				Policy = ctx => ctx.UserId == "guest" && ctx.Findings.Count > 0
					? PolicyDecision.Block("Guests may not receive redacted answers")
					: PolicyDecision.Allow()
			};
			var guard3 = new OutputGuard(options3);

			var result3 = guard3.Evaluate("Hello.", new OutputContext { UserId = "guest" });
			Console.WriteLine("   Decision: " + result3.Decision);
			Console.WriteLine("   Text:     " + result3.SanitizedText);
			foreach (OutputFinding f in result3.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("4. (approved) Guard from dependency injection, allowed host");
			// API: OutputGuard, OutputFinding, OutputGuardServiceCollectionExtensions.AddOutputGuard, OutputGuardOptions.AllowedHosts, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Adds OutputGuard to a service collection with docs.example.com as the allowed host,
			// then checks a link to it.
			// Approved: the host is allowed, so the link stays and there are no findings.

			var services7 = new ServiceCollection();
			services7.AddOutputGuard(o => o.AllowedHosts.Add("docs.example.com"));
			using ServiceProvider provider7 = services7.BuildServiceProvider();
			var injected7 = provider7.GetRequiredService<OutputGuard>();

			var result7 = injected7.Evaluate("See https://docs.example.com/a");
			Console.WriteLine("   Decision: " + result7.Decision);
			Console.WriteLine("   Text:     " + result7.SanitizedText);
			foreach (OutputFinding f in result7.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("5. (approved) One shared instance");
			// API: OutputGuard, OutputGuardServiceCollectionExtensions.AddOutputGuard
			// Adds OutputGuard to a service collection, then asks the provider for it twice.
			// Approved: both requests return the same instance, so the printed value is True.

			var services8 = new ServiceCollection();
			services8.AddOutputGuard();
			using ServiceProvider provider8 = services8.BuildServiceProvider();
			var first8 = provider8.GetRequiredService<OutputGuard>();

			Console.WriteLine("   Same instance: " + ReferenceEquals(first8, provider8.GetRequiredService<OutputGuard>()));
			Console.WriteLine();

			Console.WriteLine("6. (approved) Async version for web servers");
			// API: OutputGuard, OutputFinding, EvaluateAsync, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Checks an answer that contains an SSN with the async method, which is meant for web
			// servers.
			// Approved: it gives the same result as Evaluate, so the SSN is masked and the answer
			// passes.

			var guard9 = new OutputGuard();

			var result9 = guard9.EvaluateAsync("SSN 123-45-6789").GetAwaiter().GetResult();
			Console.WriteLine("   Decision: " + result9.Decision);
			Console.WriteLine("   Text:     " + result9.SanitizedText);
			foreach (OutputFinding f in result9.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("7. (blocked) Policy blocks");
			// API: OutputGuard, OutputGuardOptions, PolicyDecision, OutputFinding, OutputGuardOptions.Policy, OutputContext.Text, PolicyDecision.Block, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets a policy that blocks any answer that contains the word internal, then checks a
			// memo that contains it.
			// Blocked: the policy blocks the answer, so the whole answer is rejected.
			// Read as: "if the answer mentions the word 'internal', block it."

			var options10 = new OutputGuardOptions
			{
				Policy = ctx => ctx.Text.Contains("internal", StringComparison.OrdinalIgnoreCase)
					? PolicyDecision.Block("Internal wording")
					: PolicyDecision.Allow()
			};
			var guard10 = new OutputGuard(options10);

			var result10 = guard10.Evaluate("This is an internal memo.");
			Console.WriteLine("   Decision: " + result10.Decision);
			Console.WriteLine("   Text:     " + result10.SanitizedText);
			foreach (OutputFinding f in result10.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("8. (blocked) Guest, answer with a finding");
			// API: OutputGuard, OutputGuardOptions, OutputContext, PolicyDecision, OutputFinding, OutputGuardOptions.Policy, OutputContext.UserId, OutputContext.Findings, PolicyDecision.Block, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets a policy that blocks the user guest when the answer already has a finding, then
			// checks an SSN.
			// Blocked: the SSN is masked first, which is a finding, so the policy then blocks the
			// whole answer.
			// Read as: "block everything for the user 'guest' that already had a finding."

			var options11 = new OutputGuardOptions
			{
				Policy = ctx => ctx.UserId == "guest" && ctx.Findings.Count > 0
					? PolicyDecision.Block("Guests may not receive redacted answers")
					: PolicyDecision.Allow()
			};
			var guard11 = new OutputGuard(options11);

			var result11 = guard11.Evaluate("SSN 123-45-6789", new OutputContext { UserId = "guest" });
			Console.WriteLine("   Decision: " + result11.Decision);
			Console.WriteLine("   Text:     " + result11.SanitizedText);
			foreach (OutputFinding f in result11.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("9. (blocked) Policy does not run after a block");
			// API: OutputGuard, OutputGuardOptions, PolicyDecision, OutputFinding, OutputGuardOptions.Policy, OutputContext.Text, PolicyDecision.Block, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets a policy that blocks the word internal, then checks an answer with a cloud key
			// and the word internal.
			// Blocked: the key is blocked before the policy runs, so the finding is about the
			// secret, not the policy.
			// Read as: "if the answer mentions the word 'internal', block it."

			var options12 = new OutputGuardOptions
			{
				Policy = ctx => ctx.Text.Contains("internal", StringComparison.OrdinalIgnoreCase)
					? PolicyDecision.Block("Internal wording")
					: PolicyDecision.Allow()
			};
			var guard12 = new OutputGuard(options12);

			var result12 = guard12.Evaluate("Key AKIAIOSFODNN7EXAMPLE is internal");
			Console.WriteLine("   Decision: " + result12.Decision);
			Console.WriteLine("   Text:     " + result12.SanitizedText);
			foreach (OutputFinding f in result12.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("10. (blocked) Policy too slow");
			// API: OutputGuard, OutputGuardOptions, PolicyDecision, OutputFinding, OutputGuardOptions.Policy, OutputGuardOptions.PolicyTimeout, PolicyDecision.Allow, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets a policy that takes 1 second and a policy time limit of 100 milliseconds, then
			// checks a short answer.
			// Blocked: the policy is too slow, so the answer is rejected (fails closed).

			var options13 = new OutputGuardOptions
			{
				PolicyTimeout = TimeSpan.FromMilliseconds(100),
				Policy = ctx => { Thread.Sleep(1000); return PolicyDecision.Allow(); }
			};
			var guard13 = new OutputGuard(options13);

			var result13 = guard13.Evaluate("Hello.");
			Console.WriteLine("   Decision: " + result13.Decision);
			Console.WriteLine("   Text:     " + result13.SanitizedText);
			foreach (OutputFinding f in result13.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("11. (blocked) Policy throws");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Policy, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets a policy that throws an error, then checks a short answer.
			// Blocked: the policy failed, so the answer is rejected (fails closed).

			var options14 = new OutputGuardOptions
			{
				Policy = ctx => throw new InvalidOperationException("boom")
			};
			var guard14 = new OutputGuard(options14);

			var result14 = guard14.Evaluate("Hello.");
			Console.WriteLine("   Decision: " + result14.Decision);
			Console.WriteLine("   Text:     " + result14.SanitizedText);
			foreach (OutputFinding f in result14.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("12. (blocked) Guard from dependency injection, secret");
			// API: OutputGuard, OutputFinding, OutputGuardServiceCollectionExtensions.AddOutputGuard, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Adds OutputGuard to a service collection with the default settings, then checks an
			// answer that contains a cloud key.
			// Blocked: Secrets is Block by default, so the whole answer is rejected.

			var services15 = new ServiceCollection();
			services15.AddOutputGuard();
			using ServiceProvider provider15 = services15.BuildServiceProvider();
			var injected15 = provider15.GetRequiredService<OutputGuard>();

			var result15 = injected15.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
			Console.WriteLine("   Decision: " + result15.Decision);
			Console.WriteLine("   Text:     " + result15.SanitizedText);
			foreach (OutputFinding f in result15.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();
		}
	}
}
