// DotNetFence Components Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;
namespace Demo.Tests
{
	public static class JsonDemo
	{
		// This demo shows how OutputGuard checks a JSON answer from a model and turns it into a C#
		// object. It covers strict parsing, checks on every string value, schema rules and the
		// location of each finding. Approved examples return the object, blocked examples reject
		// the whole answer and give a reason.
		public static void StartDemo()
		{
			Console.WriteLine("1. (approved) Valid JSON");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputEvaluationResult.Value, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks a JSON answer and turns it into a YourTicket object, with the default
			// settings.
			// Approved: the JSON is valid and follows the YourTicket class, so it passes and Value
			// holds the object.

			var guard1 = new OutputGuard();

			var result1 = guard1.Evaluate<YourTicket>("{\"title\":\"Printer jam\",\"priority\":2}");
			Console.WriteLine("   Decision: " + result1.Decision);
			Console.WriteLine("   Text:     " + result1.SanitizedText);
			foreach (OutputFinding f in result1.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine("   Value.Title: " + result1.Value?.Title);
			Console.WriteLine();

			Console.WriteLine("2. (approved) JSON inside a code fence");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks a JSON answer that is wrapped in a json code fence.
			// Approved: a correct code fence around the JSON is removed and the JSON passes.

			var guard2 = new OutputGuard();

			var result2 = guard2.Evaluate<YourTicket>("```json\n{\"title\":\"Printer jam\",\"priority\":2}\n```");
			Console.WriteLine("   Decision: " + result2.Decision);
			Console.WriteLine("   Text:     " + result2.SanitizedText);
			foreach (OutputFinding f in result2.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("3. (approved) Order that follows the schema");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks an order with a list of notes and a quantity against the rules on the
			// YourOrder class.
			// Approved: the notes list has 1 item (limit 3) and the quantity is 1 (limit 1 to 100),
			// so it passes.

			var guard3 = new OutputGuard();

			var result3 = guard3.Evaluate<YourOrder>("{\"customer\":\"Ann\",\"notes\":[\"ok\"],\"qty\":1}");
			Console.WriteLine("   Decision: " + result3.Decision);
			Console.WriteLine("   Text:     " + result3.SanitizedText);
			foreach (OutputFinding f in result3.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("4. (approved) Within the depth limit");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.MaxJsonDepth, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Sets the deepest accepted nesting to 3 levels, then checks a flat JSON object.
			// Approved: the object is only 1 level deep, so it is within the limit and passes.

			var options4 = new OutputGuardOptions();
			options4.MaxJsonDepth = 3;
			var guard4 = new OutputGuard(options4);

			var result4 = guard4.Evaluate<YourTicket>("{\"title\":\"x\",\"priority\":1}");
			Console.WriteLine("   Decision: " + result4.Decision);
			Console.WriteLine("   Text:     " + result4.SanitizedText);
			foreach (OutputFinding f in result4.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("5. (approved) SSN inside a string is masked");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputEvaluationResult.Value, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks a JSON answer whose title contains a social security number.
			// Approved: every string value is checked, the number is masked, and the finding shows
			// where it was (/title).

			var guard5 = new OutputGuard();

			var result5 = guard5.Evaluate<YourTicket>("{\"title\":\"Call 123-45-6789\",\"priority\":2}");
			Console.WriteLine("   Decision: " + result5.Decision);
			Console.WriteLine("   Text:     " + result5.SanitizedText);
			foreach (OutputFinding f in result5.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine("   Value.Title: " + result5.Value?.Title);
			Console.WriteLine();

			Console.WriteLine("6. (approved) SSN written with an escape is masked");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks a title where the dashes of the number are written as JSON escapes (\u002D).
			// Approved: the escapes are decoded before the check, so the number is still found and
			// masked.

			var guard6 = new OutputGuard();

			var result6 = guard6.Evaluate<YourTicket>("{\"title\":\"Call 123\\u002D45\\u002D6789\",\"priority\":2}");
			Console.WriteLine("   Decision: " + result6.Decision);
			Console.WriteLine("   Text:     " + result6.SanitizedText);
			foreach (OutputFinding f in result6.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("7. (approved) SSN in a list is masked");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks an order whose second note contains a social security number.
			// Approved: the number is masked, and the finding shows the list item where it was
			// (/notes/1).

			var guard7 = new OutputGuard();

			var result7 = guard7.Evaluate<YourOrder>("{\"customer\":\"Ann\",\"notes\":[\"ok\",\"SSN 123-45-6789\"],\"qty\":1}");
			Console.WriteLine("   Decision: " + result7.Decision);
			Console.WriteLine("   Text:     " + result7.SanitizedText);
			foreach (OutputFinding f in result7.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("8. (approved) Link in a string is removed");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks an order whose note contains a link, when no host is allowed.
			// Approved: the host is not allowed and Links is Strip by default, so the link is
			// removed and the rest stays.

			var guard8 = new OutputGuard();

			var result8 = guard8.Evaluate<YourOrder>("{\"customer\":\"Ann\",\"notes\":[\"see https://evil.example.net/x\"],\"qty\":1}");
			Console.WriteLine("   Decision: " + result8.Decision);
			Console.WriteLine("   Text:     " + result8.SanitizedText);
			foreach (OutputFinding f in result8.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("9. (approved) Profile that follows the schema");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks a profile against the rules on the YourProfile class.
			// Approved: the name is present, the age is 30 (limit 0 to 120) and the role is user
			// (allowed), so it passes.

			var guard9 = new OutputGuard();

			var result9 = guard9.Evaluate<YourProfile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"user\"}");
			Console.WriteLine("   Decision: " + result9.Decision);
			Console.WriteLine("   Text:     " + result9.SanitizedText);
			foreach (OutputFinding f in result9.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("10. (approved) Unknown property is allowed by default");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks a profile that has an extra property the YourProfile class does not have.
			// Approved: RejectUnknownProperties is false by default, so the extra property is
			// allowed and it passes.

			var guard10 = new OutputGuard();

			var result10 = guard10.Evaluate<YourProfile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"user\",\"extra\":1}");
			Console.WriteLine("   Decision: " + result10.Decision);
			Console.WriteLine("   Text:     " + result10.SanitizedText);
			foreach (OutputFinding f in result10.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("11. (approved) Async version for web servers");
			// API: OutputGuard, OutputFinding, EvaluateAsync<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.JsonPointer
			// Checks a JSON answer with the async method, which is meant for web servers.
			// Approved: it gives the same result as Evaluate, so the valid JSON passes.

			var guard11 = new OutputGuard();

			var result11 = guard11.EvaluateAsync<YourTicket>("{\"title\":\"x\",\"priority\":1}").GetAwaiter().GetResult();
			Console.WriteLine("   Decision: " + result11.Decision);
			Console.WriteLine("   Text:     " + result11.SanitizedText);
			foreach (OutputFinding f in result11.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("12. (blocked) Trailing comma");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks a JSON object that ends with a comma before the closing brace.
			// Blocked: the JSON is parsed strictly and a trailing comma is not allowed, so the
			// whole answer is rejected.

			var guard12 = new OutputGuard();

			var result12 = guard12.Evaluate<YourTicket>("{\"title\":\"x\",\"priority\":1,}");
			Console.WriteLine("   Decision: " + result12.Decision);
			Console.WriteLine("   Text:     " + result12.SanitizedText);
			foreach (OutputFinding f in result12.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("13. (blocked) Duplicate key");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks a JSON object that has the property priority twice.
			// Blocked: a duplicate property name is not accepted, so the whole answer is rejected.

			var guard13 = new OutputGuard();

			var result13 = guard13.Evaluate<YourTicket>("{\"priority\":1,\"priority\":5}");
			Console.WriteLine("   Decision: " + result13.Decision);
			Console.WriteLine("   Text:     " + result13.SanitizedText);
			foreach (OutputFinding f in result13.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("14. (blocked) Duplicate key hidden by escaping");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks a JSON object where the second priority is written with an escape
			// (prior\u0069ty).
			// Blocked: the escape is decoded before the keys are compared, so it is a duplicate and
			// the answer is rejected.

			var guard14 = new OutputGuard();

			var result14 = guard14.Evaluate<YourTicket>("{\"priority\":1,\"prior\\u0069ty\":5}");
			Console.WriteLine("   Decision: " + result14.Decision);
			Console.WriteLine("   Text:     " + result14.SanitizedText);
			foreach (OutputFinding f in result14.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("15. (blocked) Nested too deep");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.MaxJsonDepth, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Sets the deepest accepted nesting to 3 levels, then checks a JSON object that is 4
			// levels deep.
			// Blocked: the nesting is deeper than MaxJsonDepth, so the whole answer is rejected.

			var options15 = new OutputGuardOptions();
			options15.MaxJsonDepth = 3;
			var guard15 = new OutputGuard(options15);

			var result15 = guard15.Evaluate<object>("{\"a\":{\"b\":{\"c\":{\"d\":1}}}}");
			Console.WriteLine("   Decision: " + result15.Decision);
			Console.WriteLine("   Text:     " + result15.SanitizedText);
			foreach (OutputFinding f in result15.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("16. (blocked) Secret in a string");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks an order whose customer value is a cloud access key.
			// Blocked: a secret is blocked by default, so the whole answer is rejected and the
			// finding shows where (/customer).

			var guard16 = new OutputGuard();

			var result16 = guard16.Evaluate<YourOrder>("{\"customer\":\"AKIAIOSFODNN7EXAMPLE\",\"notes\":[],\"qty\":1}");
			Console.WriteLine("   Decision: " + result16.Decision);
			Console.WriteLine("   Text:     " + result16.SanitizedText);
			foreach (OutputFinding f in result16.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("17. (blocked) Priority out of range");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks a ticket with priority 9, when the YourTicket class allows 1 to 5.
			// Blocked: the number is outside the range on the class, so the whole answer is
			// rejected (/priority).

			var guard17 = new OutputGuard();

			var result17 = guard17.Evaluate<YourTicket>("{\"title\":\"x\",\"priority\":9}");
			Console.WriteLine("   Decision: " + result17.Decision);
			Console.WriteLine("   Text:     " + result17.SanitizedText);
			foreach (OutputFinding f in result17.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("18. (blocked) Too many notes");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks an order with 4 notes, when the YourOrder class allows at most 3.
			// Blocked: the list is larger than the size on the class, so the whole answer is
			// rejected (/notes).

			var guard18 = new OutputGuard();

			var result18 = guard18.Evaluate<YourOrder>("{\"customer\":\"Ann\",\"notes\":[\"1\",\"2\",\"3\",\"4\"],\"qty\":1}");
			Console.WriteLine("   Decision: " + result18.Decision);
			Console.WriteLine("   Text:     " + result18.SanitizedText);
			foreach (OutputFinding f in result18.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("19. (blocked) Required name is missing");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks a profile that has no name, when the YourProfile class requires one.
			// Blocked: a required property is missing, so the whole answer is rejected (/name).

			var guard19 = new OutputGuard();

			var result19 = guard19.Evaluate<YourProfile>("{\"age\":30,\"role\":\"user\"}");
			Console.WriteLine("   Decision: " + result19.Decision);
			Console.WriteLine("   Text:     " + result19.SanitizedText);
			foreach (OutputFinding f in result19.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("20. (blocked) Role not allowed");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks a profile with the role root, when the YourProfile class allows only admin and
			// user.
			// Blocked: the value is not in the allowed list, so the whole answer is rejected
			// (/role).

			var guard20 = new OutputGuard();

			var result20 = guard20.Evaluate<YourProfile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"root\"}");
			Console.WriteLine("   Decision: " + result20.Decision);
			Console.WriteLine("   Text:     " + result20.SanitizedText);
			foreach (OutputFinding f in result20.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("21. (blocked) Unknown property rejected on request");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.RejectUnknownProperties, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Sets RejectUnknownProperties to true, then checks a profile that has an extra
			// property.
			// Blocked: the property is not on the YourProfile class and unknown properties are
			// rejected (/extra).

			var options21 = new OutputGuardOptions();
			options21.RejectUnknownProperties = true;
			var guard21 = new OutputGuard(options21);

			var result21 = guard21.Evaluate<YourProfile>("{\"name\":\"Ann\",\"age\":30,\"role\":\"user\",\"extra\":1}");
			Console.WriteLine("   Decision: " + result21.Decision);
			Console.WriteLine("   Text:     " + result21.SanitizedText);
			foreach (OutputFinding f in result21.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();

			Console.WriteLine("22. (blocked) Text before the JSON");
			// API: OutputGuard, OutputFinding, Evaluate<T>, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message, OutputFinding.JsonPointer
			// Checks an answer that has a sentence in front of the JSON object.
			// Blocked: the answer does not start with a JSON object or array, so the whole answer
			// is rejected.

			var guard22 = new OutputGuard();

			var result22 = guard22.Evaluate<YourTicket>("Here you go: {\"title\":\"x\",\"priority\":1}");
			Console.WriteLine("   Decision: " + result22.Decision);
			Console.WriteLine("   Text:     " + result22.SanitizedText);
			foreach (OutputFinding f in result22.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message + (f.JsonPointer is null ? "" : " at " + f.JsonPointer));
			Console.WriteLine();
		}

		public sealed class YourTicket
		{
			public string? Title { get; set; }
			[OutputRange(1, 5)] public int Priority { get; set; }
		}

		public sealed class YourOrder
		{
			public string? Customer { get; set; }
			[OutputCollectionSize(0, 3)] public List<string>? Notes { get; set; }
			[OutputRange(1, 100)] public int Qty { get; set; }
		}

		public sealed class YourProfile
		{
			[OutputRequired] [OutputStringLength(1, 10)] public string? Name { get; set; }
			[OutputRange(0, 120)] public int Age { get; set; }
			[OutputAllowedValues("admin", "user")] public string? Role { get; set; }
		}
	}
}
