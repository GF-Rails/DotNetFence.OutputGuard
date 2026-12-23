// DotNetFence Components Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;

namespace Demo.Tests
{
    public static class AuditDemo
    {
        // This demo shows the audit log. You give AuditLog a file name, OutputGuard writes its
        // events to it, and you read them back with the AuditLog methods Read, Find, Get, First,
        // Last and Count. A log created as tamper-evident can also be checked with Verify.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Automatically writes to the audit file");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.RuleIds, AuditEntry.Message
            // Checks an answer with an SSN on a guard with an audit log, then reads the log.
            // It is masked, and the log has one entry for the finding and one for the decision.

            var log1 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options1 = new OutputGuardOptions();
            options1.AuditLog = log1;

            var guard1 = new OutputGuard(options1);
            var result1 = guard1.Evaluate("SSN 123-45-6789");
            Console.WriteLine($"   Decision: {result1.Decision}");
            Console.WriteLine($"   Text:     {result1.SanitizedText}");
            foreach (var entry in log1.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {string.Join(", ", entry.RuleIds)} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) The log records which user made the request");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputContext, OutputGuardOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, OutputGuardOptions.AuditLog, OutputContext.UserId, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId
            // Checks a clean answer for alice with the caller written as it is, then reads the log.
            // It is approved, and every entry names alice as the caller.

            var log2 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options2 = new OutputGuardOptions();
            options2.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options2.AuditLog = log2;

            var guard2 = new OutputGuard(options2);
            var context2 = new OutputContext();
            context2.UserId = "alice";
            var result2 = guard2.Evaluate("Your order shipped yesterday.", context2);
            Console.WriteLine($"   Decision: {result2.Decision}");
            Console.WriteLine($"   Text:     {result2.SanitizedText}");
            foreach (var entry in log2.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} caller={entry.CallerId}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) Write adds your own note to the log");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Write, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Writes a note of your own to the log, then reads the log.
            // The note is an entry in the log, next to the entries OutputGuard writes.

            var log3 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);

            log3.Write("Nightly import finished.");
            foreach (var entry in log3.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) Read with an event type returns only that type");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, AuditLog.Read, AuditEventType.Finding, AuditEntry.Number, AuditEntry.Type, AuditEntry.RuleIds
            // Checks an answer with an SSN, then reads only the finding entries.
            // Only one entry is shown, because the decision entry has a different type.

            var log4 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options4 = new OutputGuardOptions();
            options4.AuditLog = log4;

            var guard4 = new OutputGuard(options4);
            var result4 = guard4.Evaluate("SSN 123-45-6789");
            Console.WriteLine($"   Decision: {result4.Decision}");
            Console.WriteLine($"   Text:     {result4.SanitizedText}");
            foreach (var entry in log4.Read(AuditEventType.Finding))
                Console.WriteLine($"   {entry.Number} {entry.Type} {string.Join(", ", entry.RuleIds)}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) Find returns the entries that mention a text");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputContext, OutputGuardOptions.AuditLog, OutputContext.CorrelationId, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, AuditLog.Find, AuditEntry.Number, AuditEntry.Type, AuditEntry.CorrelationId
            // Checks two answers with different correlation ids, then finds the entries of one.
            // Only the entries of request-2 are shown.

            var log5 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options5 = new OutputGuardOptions();
            options5.AuditLog = log5;

            var guard5 = new OutputGuard(options5);
            var context5a = new OutputContext();
            context5a.CorrelationId = "request-1";
            var context5b = new OutputContext();
            context5b.CorrelationId = "request-2";
            var result5a = guard5.Evaluate("Your order shipped yesterday.", context5a);
            var result5b = guard5.Evaluate("SSN 123-45-6789", context5b);
            Console.WriteLine($"   Decision: {result5a.Decision} and {result5b.Decision}");
            foreach (var entry in log5.Find("request-2"))
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.CorrelationId}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) Get returns the entry with the number you give");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, AuditLog.Get, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Checks an answer with an SSN, then gets entry number 2 from the log.
            // Entries are numbered from 1, so only that one entry is shown.

            var log6 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options6 = new OutputGuardOptions();
            options6.AuditLog = log6;

            var guard6 = new OutputGuard(options6);
            var result6 = guard6.Evaluate("SSN 123-45-6789");
            Console.WriteLine($"   Decision: {result6.Decision}");
            Console.WriteLine($"   Text:     {result6.SanitizedText}");
            var entry6 = log6.Get(2);
            Console.WriteLine($"   {entry6?.Number} {entry6?.Type} {entry6?.Message}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) First and Last return the oldest and newest");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, AuditLog.First, AuditLog.Last, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Checks an answer with an SSN, then reads the first and the last entry of the log.
            // The first entry is the oldest in the log, and the last entry is the newest.

            var log7 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options7 = new OutputGuardOptions();
            options7.AuditLog = log7;

            var guard7 = new OutputGuard(options7);
            var result7 = guard7.Evaluate("SSN 123-45-6789");
            Console.WriteLine($"   Decision: {result7.Decision}");
            Console.WriteLine($"   Text:     {result7.SanitizedText}");
            foreach (var entry in log7.First(1))
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            foreach (var entry in log7.Last(1))
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) Count returns the number of entries in the log");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, AuditLog.Count
            // Checks an answer with an SSN, then counts the entries in the log.
            // The count is 2: one entry for the finding and one for the decision.

            var log8 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options8 = new OutputGuardOptions();
            options8.AuditLog = log8;

            var guard8 = new OutputGuard(options8);
            var result8 = guard8.Evaluate("SSN 123-45-6789");
            Console.WriteLine($"   Decision: {result8.Decision}");
            Console.WriteLine($"   Text:     {result8.SanitizedText}");
            Console.WriteLine($"   Entries: {log8.Count()}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) Append mode adds to the end of an existing log");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, AuditLogMode.Append, Evaluate, OutputEvaluationResult.Decision, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Checks an answer, then opens the same file in Append mode and checks it again.
            // The new entries are added after the old ones, and the numbering carries on.

            var log9 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options9 = new OutputGuardOptions();
            options9.AuditLog = log9;
            var guard9 = new OutputGuard(options9);
            var result9a = guard9.Evaluate("SSN 123-45-6789");
            var appendLog9 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Append);
            var appendOptions9 = new OutputGuardOptions();
            appendOptions9.AuditLog = appendLog9;
            var appendGuard9 = new OutputGuard(appendOptions9);

            var result9b = appendGuard9.Evaluate("SSN 123-45-6789");
            Console.WriteLine($"   Decision: {result9a.Decision} and {result9b.Decision}");
            foreach (var entry in appendLog9.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) A tamper-evident log is verified and passes");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, AuditLog.Verify
            // Checks an answer on a log created with tamperEvident: true, then verifies it.
            // Verify returns True because no line was changed.

            var log10 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options10 = new OutputGuardOptions();
            options10.AuditLog = log10;

            var guard10 = new OutputGuard(options10);
            var result10 = guard10.Evaluate("SSN 123-45-6789");
            Console.WriteLine($"   Decision: {result10.Decision}");
            Console.WriteLine(log10.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();

            Console.WriteLine("11. (blocked) A cloud key is blocked and the log names the rule");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputFinding, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message, AuditLog.Read, AuditEventType.Finding, AuditEntry.Number, AuditEntry.RuleIds
            // Checks an answer that contains a cloud key, then reads the finding entries.
            // It is blocked because Secrets is Block by default, and the entry lists the rule.

            var log11 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create);
            var options11 = new OutputGuardOptions();
            options11.AuditLog = log11;

            var guard11 = new OutputGuard(options11);
            var result11 = guard11.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine($"   Decision: {result11.Decision}");
            foreach (OutputFinding finding11 in result11.Findings)
                Console.WriteLine($"   Finding:  {finding11.RuleCode} - {finding11.Message}");
            foreach (var entry in log11.Read(AuditEventType.Finding))
                Console.WriteLine($"   {entry.Number} {entry.Type} {string.Join(", ", entry.RuleIds)}");
            Console.WriteLine();

            Console.WriteLine("12. (blocked) A failing audit log never changes the decision");
            // API: OutputGuard, OutputGuardOptions, DelegateAuditLog, OutputFinding, OutputGuardOptions.AuditLog, OutputGuardOptions.AuditErrorHandler, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Message
            // Sets an audit log that throws and an error handler that counts the errors.
            // Blocked: a failing audit log never changes the decision, so it is still rejected.

            var errors12 = new List<string>();
            var options12 = new OutputGuardOptions();
            options12.AuditLog = new DelegateAuditLog(_ => throw new IOException("disk full"));
            options12.AuditErrorHandler = ex => errors12.Add(ex.Message);

            var guard12 = new OutputGuard(options12);
            var result12 = guard12.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine($"   Decision: {result12.Decision}");
            foreach (OutputFinding finding12 in result12.Findings)
                Console.WriteLine($"   Finding:  {finding12.RuleCode} - {finding12.Message}");
            Console.WriteLine($"   Audit errors reported: {errors12.Count}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) An edited line of the tamper-evident log is reported");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, AuditLog.Verify
            // Checks an answer on a tamper-evident log, edits one line of the file, then verifies.
            // Verify returns False because a line was changed.

            var log13 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options13 = new OutputGuardOptions();
            options13.AuditLog = log13;

            var guard13 = new OutputGuard(options13);
            var result13 = guard13.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine($"   Decision: {result13.Decision}");
            File.WriteAllText("outputguard-audit-demo.log", File.ReadAllText("outputguard-audit-demo.log").Replace("OutputGuard", "Tampered"));
            Console.WriteLine(log13.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) A deleted line of the tamper-evident log is reported");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, AuditLog.Verify
            // Checks an answer on a tamper-evident log, deletes its first line, then verifies it.
            // Verify returns False because a line is missing.

            var log14 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options14 = new OutputGuardOptions();
            options14.AuditLog = log14;

            var guard14 = new OutputGuard(options14);
            var result14 = guard14.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine($"   Decision: {result14.Decision}");
            File.WriteAllLines("outputguard-audit-demo.log", File.ReadAllLines("outputguard-audit-demo.log").Skip(1));
            Console.WriteLine(log14.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) Swapped lines of the tamper-evident log are reported");
            // API: OutputGuard, AuditLog, OutputGuardOptions, OutputGuardOptions.AuditLog, AuditLogMode.Create, Evaluate, OutputEvaluationResult.Decision, AuditLog.Verify
            // Checks an answer on a tamper-evident log, swaps its first two lines, then verifies.
            // Verify returns False because the lines are out of order.

            var log15 = new AuditLog("outputguard-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options15 = new OutputGuardOptions();
            options15.AuditLog = log15;

            var guard15 = new OutputGuard(options15);
            var result15 = guard15.Evaluate("Key AKIAIOSFODNN7EXAMPLE");
            Console.WriteLine($"   Decision: {result15.Decision}");
            var lines15 = File.ReadAllLines("outputguard-audit-demo.log");
            File.WriteAllLines("outputguard-audit-demo.log", new[] { lines15[1], lines15[0] }.Concat(lines15.Skip(2)));
            Console.WriteLine(log15.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();
        }
    }
}
