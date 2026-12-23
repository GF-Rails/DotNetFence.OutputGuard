// DotNetFence Components Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;
namespace Demo.Tests
{
	public static class PiiAndSecretsDemo
	{
		// Shows how OutputGuard handles personal data and secrets in a model answer. The examples
		// configure masking for fictional values, or turn a check off. They also show how to block
		// answers containing selected sensitive values and report the findings.
		public static void StartDemo()
		{
			Console.WriteLine("1. (approved) Mask an SSN");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Ssn, OutputGuardOptions.MaskStyle, SensitiveDataAction.Redact, MaskStyle.Labeled, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Redacts an SSN using a labeled mask.
			// Approved: the SSN is replaced with [REDACTED:SSN].

			var options1 = new OutputGuardOptions();
			options1.Ssn = SensitiveDataAction.Redact;
			options1.MaskStyle = MaskStyle.Labeled;
			var guard1 = new OutputGuard(options1);

			var result1 = guard1.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result1.Decision);
			Console.WriteLine("   Text:     " + result1.SanitizedText);
			foreach (OutputFinding f in result1.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("2. (approved) Mask a credit card");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CreditCard, OutputGuardOptions.MaskStyle, SensitiveDataAction.Redact, MaskStyle.Formatted, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Redacts a credit card using a formatted mask.
			// Approved: the card becomes ****-****-****-1111.

			var options2 = new OutputGuardOptions();
			options2.CreditCard = SensitiveDataAction.Redact;
			options2.MaskStyle = MaskStyle.Formatted;
			var guard2 = new OutputGuard(options2);

			var result2 = guard2.Evaluate("Card: 4111-1111-1111-1111");
			Console.WriteLine("   Decision: " + result2.Decision);
			Console.WriteLine("   Text:     " + result2.SanitizedText);
			foreach (OutputFinding f in result2.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("3. (approved) Turn SSN masking off");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Ssn, SensitiveDataAction.Off, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Turns off the SSN check.
			// Approved: the SSN is kept without a finding.

			var options3 = new OutputGuardOptions();
			options3.Ssn = SensitiveDataAction.Off;
			var guard3 = new OutputGuard(options3);

			var result3 = guard3.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result3.Decision);
			Console.WriteLine("   Text:     " + result3.SanitizedText);
			foreach (OutputFinding f in result3.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("4. (approved) Formatted email mask");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Email, OutputGuardOptions.MaskStyle, SensitiveDataAction.Redact, MaskStyle.Formatted, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Enables email redaction and selects the formatted mask.
			// Approved: the mask keeps the first letter and domain of the email address.

			var options4 = new OutputGuardOptions();
			options4.Email = SensitiveDataAction.Redact;
			options4.MaskStyle = MaskStyle.Formatted;
			var guard4 = new OutputGuard(options4);

			var result4 = guard4.Evaluate("Write to ann@example.com");
			Console.WriteLine("   Decision: " + result4.Decision);
			Console.WriteLine("   Text:     " + result4.SanitizedText);
			foreach (OutputFinding f in result4.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("5. (approved) Use a fixed mask");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CreditCard, OutputGuardOptions.MaskText, SensitiveDataAction.Redact, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Redacts a card with the fixed replacement text ***.
			// Approved: the entire card number is replaced with ***.

			var options5 = new OutputGuardOptions();
			options5.CreditCard = SensitiveDataAction.Redact;
			options5.MaskText = "***";
			var guard5 = new OutputGuard(options5);

			var result5 = guard5.Evaluate("Card: 4111 1111 1111 1111");
			Console.WriteLine("   Decision: " + result5.Decision);
			Console.WriteLine("   Text:     " + result5.SanitizedText);
			foreach (OutputFinding f in result5.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("6. (approved) Mask a secret instead of blocking");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Secrets, OutputGuardOptions.MaskStyle, RedactOrBlock.Redact, MaskStyle.Labeled, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Redacts a cloud access key using a labeled mask.
			// Approved: the key is replaced with [REDACTED:SECRET].

			var options6 = new OutputGuardOptions();
			options6.Secrets = RedactOrBlock.Redact;
			options6.MaskStyle = MaskStyle.Labeled;
			var guard6 = new OutputGuard(options6);

			var result6 = guard6.Evaluate("Key: AKIAIOSFODNN7EXAMPLE, then more text.");
			Console.WriteLine("   Decision: " + result6.Decision);
			Console.WriteLine("   Text:     " + result6.SanitizedText);
			foreach (OutputFinding f in result6.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("7. (approved) Bearer token is masked");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.BearerTokens, OutputGuardOptions.MaskStyle, SensitiveDataAction.Redact, MaskStyle.Labeled, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Redacts a bearer token using a labeled mask.
			// Approved: the token is replaced with [REDACTED:SECRET].

			var options7 = new OutputGuardOptions();
			options7.BearerTokens = SensitiveDataAction.Redact;
			options7.MaskStyle = MaskStyle.Labeled;
			var guard7 = new OutputGuard(options7);

			var result7 = guard7.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
			Console.WriteLine("   Decision: " + result7.Decision);
			Console.WriteLine("   Text:     " + result7.SanitizedText);
			foreach (OutputFinding f in result7.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("8. (approved) Bearer check turned off");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.BearerTokens, SensitiveDataAction.Off, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Sets BearerTokens to Off, then checks an answer that contains a bearer token.
			// Approved: the check is off, so the token is kept and there are no findings.

			var options8 = new OutputGuardOptions();
			options8.BearerTokens = SensitiveDataAction.Off;
			var guard8 = new OutputGuard(options8);

			var result8 = guard8.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
			Console.WriteLine("   Decision: " + result8.Decision);
			Console.WriteLine("   Text:     " + result8.SanitizedText);
			foreach (OutputFinding f in result8.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("9. (approved) Formatted phone mask");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Phone, OutputGuardOptions.MaskStyle, SensitiveDataAction.Redact, MaskStyle.Formatted, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Enables phone redaction, which is off by default, and selects the formatted mask.
			// Approved: the mask hides the phone number's digits but keeps its punctuation.

			var options9 = new OutputGuardOptions();
			options9.Phone = SensitiveDataAction.Redact;
			options9.MaskStyle = MaskStyle.Formatted;
			var guard9 = new OutputGuard(options9);

			var result9 = guard9.Evaluate("Phone: 555-123-4567");
			Console.WriteLine("   Decision: " + result9.Decision);
			Console.WriteLine("   Text:     " + result9.SanitizedText);
			foreach (OutputFinding f in result9.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("10. (approved) Formatted date of birth mask");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.DateOfBirth, OutputGuardOptions.MaskStyle, SensitiveDataAction.Redact, MaskStyle.Formatted, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Enables date-of-birth redaction, which is off by default, and selects the formatted mask.
			// Approved: the mask hides the date's digits but keeps its slashes.

			var options10 = new OutputGuardOptions();
			options10.DateOfBirth = SensitiveDataAction.Redact;
			options10.MaskStyle = MaskStyle.Formatted;
			var guard10 = new OutputGuard(options10);

			var result10 = guard10.Evaluate("Born: 01/02/1990");
			Console.WriteLine("   Decision: " + result10.Decision);
			Console.WriteLine("   Text:     " + result10.SanitizedText);
			foreach (OutputFinding f in result10.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("11. (approved) Formatted SSN keeps the last four");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Ssn, OutputGuardOptions.MaskStyle, OutputGuardOptions.SsnShowLastFour, SensitiveDataAction.Redact, MaskStyle.Formatted, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Selects the formatted mask and opts in to keeping an SSN's last four digits.
			// Approved: 123-45-6789 becomes ***-**-6789.

			var options11 = new OutputGuardOptions();
			options11.Ssn = SensitiveDataAction.Redact;
			options11.MaskStyle = MaskStyle.Formatted;
			options11.SsnShowLastFour = true;
			var guard11 = new OutputGuard(options11);

			var result11 = guard11.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result11.Decision);
			Console.WriteLine("   Text:     " + result11.SanitizedText);
			foreach (OutputFinding f in result11.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("12. (approved) Hide an SSN with custom text");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Ssn, OutputGuardOptions.MaskText, SensitiveDataAction.Redact, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
			// Redacts an SSN using custom replacement text.
			// Approved: the SSN is replaced with [HIDDEN].

			var options12 = new OutputGuardOptions();
			options12.Ssn = SensitiveDataAction.Redact;
			options12.MaskText = "[HIDDEN]";
			var guard12 = new OutputGuard(options12);

			var result12 = guard12.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result12.Decision);
			Console.WriteLine("   Text:     " + result12.SanitizedText);
			foreach (OutputFinding f in result12.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
			Console.WriteLine();

			Console.WriteLine("13. (blocked) SSN set to block");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Ssn, SensitiveDataAction.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets Ssn to Block, then checks an answer containing a social security number.
			// Blocked: the answer is rejected instead of masking the number.

			var options13 = new OutputGuardOptions();
			options13.Ssn = SensitiveDataAction.Block;
			var guard13 = new OutputGuard(options13);

			var result13 = guard13.Evaluate("SSN: 123-45-6789");
			Console.WriteLine("   Decision: " + result13.Decision);
			Console.WriteLine("   Text:     " + result13.SanitizedText);
			foreach (OutputFinding f in result13.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("14. (blocked) Credit card set to block");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CreditCard, SensitiveDataAction.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets CreditCard to Block, then checks an answer containing a valid card number.
			// Blocked: the answer is rejected instead of masking the number.

			var options14 = new OutputGuardOptions();
			options14.CreditCard = SensitiveDataAction.Block;
			var guard14 = new OutputGuard(options14);

			var result14 = guard14.Evaluate("Card: 4111-1111-1111-1111");
			Console.WriteLine("   Decision: " + result14.Decision);
			Console.WriteLine("   Text:     " + result14.SanitizedText);
			foreach (OutputFinding f in result14.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("15. (blocked) Cloud access key");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Secrets, RedactOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets secret detection to block a cloud access key.
			// Blocked: the answer contains a secret.

			var options15 = new OutputGuardOptions();
			options15.Secrets = RedactOrBlock.Block;
			var guard15 = new OutputGuard(options15);

			var result15 = guard15.Evaluate("Key: AKIAIOSFODNN7EXAMPLE");
			Console.WriteLine("   Decision: " + result15.Decision);
			Console.WriteLine("   Text:     " + result15.SanitizedText);
			foreach (OutputFinding f in result15.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("16. (blocked) Source host token");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Secrets, RedactOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets secret detection to block a source host token.
			// Blocked: the answer contains a secret.

			var options16 = new OutputGuardOptions();
			options16.Secrets = RedactOrBlock.Block;
			var guard16 = new OutputGuard(options16);

			var result16 = guard16.Evaluate("Token: ghp_abcdefghijklmnopqrstuvwxyz0123456789");
			Console.WriteLine("   Decision: " + result16.Decision);
			Console.WriteLine("   Text:     " + result16.SanitizedText);
			foreach (OutputFinding f in result16.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("17. (blocked) Block an email address");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Email, SensitiveDataAction.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets email detection to block.
			// Blocked: the answer contains an email address.

			var options17 = new OutputGuardOptions();
			options17.Email = SensitiveDataAction.Block;
			var guard17 = new OutputGuard(options17);

			var result17 = guard17.Evaluate("Write to ann@example.com");
			Console.WriteLine("   Decision: " + result17.Decision);
			Console.WriteLine("   Text:     " + result17.SanitizedText);
			foreach (OutputFinding f in result17.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("18. (blocked) Block a phone number");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Phone, SensitiveDataAction.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets phone detection to block.
			// Blocked: the answer contains a phone number.

			var options18 = new OutputGuardOptions();
			options18.Phone = SensitiveDataAction.Block;
			var guard18 = new OutputGuard(options18);

			var result18 = guard18.Evaluate("Phone: 555-123-4567");
			Console.WriteLine("   Decision: " + result18.Decision);
			Console.WriteLine("   Text:     " + result18.SanitizedText);
			foreach (OutputFinding f in result18.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("19. (blocked) Block a date of birth");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.DateOfBirth, SensitiveDataAction.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets date-of-birth detection to block.
			// Blocked: the answer contains a date of birth.

			var options19 = new OutputGuardOptions();
			options19.DateOfBirth = SensitiveDataAction.Block;
			var guard19 = new OutputGuard(options19);

			var result19 = guard19.Evaluate("Born: 01/02/1990");
			Console.WriteLine("   Decision: " + result19.Decision);
			Console.WriteLine("   Text:     " + result19.SanitizedText);
			foreach (OutputFinding f in result19.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("20. (blocked) Unterminated private key");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.Secrets, RedactOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets secret detection to block a private key without an END line.
			// Blocked: the incomplete private key is still detected.

			var options20 = new OutputGuardOptions();
			options20.Secrets = RedactOrBlock.Block;
			var guard20 = new OutputGuard(options20);

			var result20 = guard20.Evaluate("Here: -----BEGIN PRIVATE KEY-----\nMIIBVgIBADANBgkqhkiG9w0BAQEFAASCAUAwggE8AgEAAkEA");
			Console.WriteLine("   Decision: " + result20.Decision);
			Console.WriteLine("   Text:     " + result20.SanitizedText);
			foreach (OutputFinding f in result20.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();

			Console.WriteLine("21. (blocked) Bearer token set to block");
			// API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.BearerTokens, SensitiveDataAction.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
			// Sets BearerTokens to Block, then checks an answer containing a bearer token.
			// Blocked: the answer is rejected instead of masking the token.

			var options21 = new OutputGuardOptions();
			options21.BearerTokens = SensitiveDataAction.Block;
			var guard21 = new OutputGuard(options21);

			var result21 = guard21.Evaluate("Authorization: Bearer abcdefghijklmnopqrstuvwxyz12");
			Console.WriteLine("   Decision: " + result21.Decision);
			Console.WriteLine("   Text:     " + result21.SanitizedText);
			foreach (OutputFinding f in result21.Findings)
				Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
			Console.WriteLine();
		}
	}
}
