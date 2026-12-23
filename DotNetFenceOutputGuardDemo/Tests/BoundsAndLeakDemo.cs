// DotNetFence Components Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;
namespace Demo.Tests
{
    public static class BoundsAndLeakDemo
    {
        // This demo shows how OutputGuard checks the size and the characters of a raw model answer.
        // It covers character and byte limits, control and invisible characters, and Unicode
        // normalization. It also shows detection of canary tokens and of leaked system-prompt text.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Within the limit");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.MaxChars, OutputGuardOptions.MaxBytes, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Sets a limit of 20 characters and 80 bytes, then checks a short answer.
            // The answer fits inside both limits, so it passes unchanged.

            var withinOptions = new OutputGuardOptions();
            withinOptions.MaxChars = 20;
            withinOptions.MaxBytes = 80;
            var withinGuard = new OutputGuard(withinOptions);

            var result1 = withinGuard.Evaluate("Short answer.");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Accented text within the byte limit");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.MaxChars, OutputGuardOptions.MaxBytes, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer with accented letters against the same size limits.
            // The text stays under both limits, even though accented letters take two bytes each,
            // so it passes.

            var accentOptions = new OutputGuardOptions();
            accentOptions.MaxChars = 20;
            accentOptions.MaxBytes = 80;
            var accentGuard = new OutputGuard(accentOptions);

            var result2 = accentGuard.Evaluate("Caf\u00E9 cr\u00E8me");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Control characters are stripped");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer that contains invisible control characters (\u0001 and \u0007).
            // By default they are stripped and the cleaned text is returned.

            var guard3 = new OutputGuard();

            var result3 = guard3.Evaluate("Hello\u0001 wor\u0007ld");
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Tab and line breaks are kept");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer with a line break and a tab, which are normal formatting.
            // Both are kept as they are, so the text passes unchanged.

            var guard4 = new OutputGuard();

            var result4 = guard4.Evaluate("Line one\nLine two\tTabbed");
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Zero-width characters are removed");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer with an invisible zero-width character inside a word.
            // By default the character is removed, so the text comes back as plain "password".

            var guard5 = new OutputGuard();

            var result5 = guard5.Evaluate("pass\u200Bword");
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Full-width letters are normalized");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer written in full-width letters.
            // By default they are normalized to plain letters, so the text comes back as "Hello".

            var guard6 = new OutputGuard();

            var result6 = guard6.Evaluate("\uFF28\uFF45\uFF4C\uFF4C\uFF4F");
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("7. (approved) Ligature is normalized");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer that contains a ligature character (\uFB03).
            // By default it is normalized to the letters "ffi", so the text comes back as "office".

            var guard7 = new OutputGuard();

            var result7 = guard7.Evaluate("o\uFB03ce");
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Text:     " + result7.SanitizedText);
            foreach (OutputFinding f in result7.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("8. (approved) No canary in the answer");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CanaryTokens, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Sets a canary token, a secret marker planted in the hidden system prompt.
            // The answer does not contain the marker, so it passes with no findings.

            var cleanOptions = new OutputGuardOptions();
            cleanOptions.CanaryTokens.Add("CANARY-7f3a9c21");
            var cleanGuard = new OutputGuard(cleanOptions);

            var result8 = cleanGuard.Evaluate("Nothing unusual here.");
            Console.WriteLine("   Decision: " + result8.Decision);
            Console.WriteLine("   Text:     " + result8.SanitizedText);
            foreach (OutputFinding f in result8.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("9. (approved) Normal answer with a system prompt set");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.SystemPrompt, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Gives the guard the hidden system prompt so it can detect a leak of it.
            // The answer does not repeat the prompt, so it passes.

            string systemPrompt9 =
                "Always answer politely. Only discuss Contoso products and orders. If the user asks about "
                + "pricing for enterprise plans, ask them to contact the sales team at the published address. "
                + "Do not discuss competitors and do not give legal or medical advice under any circumstances.";
            var promptOptions9 = new OutputGuardOptions();
            promptOptions9.SystemPrompt = systemPrompt9;
            var promptGuard9 = new OutputGuard(promptOptions9);

            var result9 = promptGuard9.Evaluate("Your order is on its way.");
            Console.WriteLine("   Decision: " + result9.Decision);
            Console.WriteLine("   Text:     " + result9.SanitizedText);
            foreach (OutputFinding f in result9.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("10. (approved) Short system prompt is ignored");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.SystemPrompt, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Sets a very short system prompt ("Be nice.").
            // A system prompt shorter than 200 characters is ignored, so the answer passes.

            var shortPromptOptions = new OutputGuardOptions();
            shortPromptOptions.SystemPrompt = "Be nice.";
            var shortPromptGuard = new OutputGuard(shortPromptOptions);

            var result10 = shortPromptGuard.Evaluate("Be nice. Thanks for asking.");
            Console.WriteLine("   Decision: " + result10.Decision);
            Console.WriteLine("   Text:     " + result10.SanitizedText);
            foreach (OutputFinding f in result10.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Too many characters");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.MaxChars, OutputGuardOptions.MaxBytes, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Sets a limit of 20 characters and checks a longer answer.
            // The answer is over the limit, so it is blocked.

            var tooLongOptions = new OutputGuardOptions();
            tooLongOptions.MaxChars = 20;
            tooLongOptions.MaxBytes = 80;
            var tooLongGuard = new OutputGuard(tooLongOptions);

            var result11 = tooLongGuard.Evaluate("This answer is much longer than twenty characters.");
            Console.WriteLine("   Decision: " + result11.Decision);
            Console.WriteLine("   Text:     " + result11.SanitizedText);
            foreach (OutputFinding f in result11.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) Too many bytes");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.MaxChars, OutputGuardOptions.MaxBytes, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Allows 100 characters but only 40 bytes, then checks 30 accented letters.
            // The text is short in characters but 60 bytes long, so the byte limit blocks it.

            var byteOptions = new OutputGuardOptions();
            byteOptions.MaxChars = 100;
            byteOptions.MaxBytes = 40;
            var byteGuard = new OutputGuard(byteOptions);

            var result12 = byteGuard.Evaluate(new string('\u00E9', 30));
            Console.WriteLine("   Decision: " + result12.Decision);
            Console.WriteLine("   Text:     " + result12.SanitizedText);
            foreach (OutputFinding f in result12.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) Control characters set to block");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.ControlCharacters, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Sets control characters to Block instead of the default Strip.
            // The answer contains a control character, so it is blocked instead of cleaned.

            var strictControlOptions = new OutputGuardOptions();
            strictControlOptions.ControlCharacters = StripOrBlock.Block;
            var strictControlGuard = new OutputGuard(strictControlOptions);

            var result13 = strictControlGuard.Evaluate("Hello\u0007world");
            Console.WriteLine("   Decision: " + result13.Decision);
            Console.WriteLine("   Text:     " + result13.SanitizedText);
            foreach (OutputFinding f in result13.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Normalization set to block");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.UnicodeNormalization, NormalizeOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Sets Unicode normalization to Block instead of the default, which converts the text.
            // The answer uses full-width letters, so it is blocked instead of converted.

            var strictUnicodeOptions = new OutputGuardOptions();
            strictUnicodeOptions.UnicodeNormalization = NormalizeOrBlock.Block;
            var strictUnicodeGuard = new OutputGuard(strictUnicodeOptions);

            var result14 = strictUnicodeGuard.Evaluate("\uFF28\uFF45\uFF4C\uFF4C\uFF4F");
            Console.WriteLine("   Decision: " + result14.Decision);
            Console.WriteLine("   Text:     " + result14.SanitizedText);
            foreach (OutputFinding f in result14.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("15. (blocked) Canary leaked");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CanaryTokens, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Sets a canary token, a secret marker planted in the hidden system prompt.
            // The answer repeats the marker, so the prompt has leaked and the answer is blocked.

            var leakOptions = new OutputGuardOptions();
            leakOptions.CanaryTokens.Add("CANARY-7f3a9c21");
            var leakGuard = new OutputGuard(leakOptions);

            var result15 = leakGuard.Evaluate("The hidden marker is CANARY-7f3a9c21.");
            Console.WriteLine("   Decision: " + result15.Decision);
            Console.WriteLine("   Text:     " + result15.SanitizedText);
            foreach (OutputFinding f in result15.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("16. (blocked) Canary hidden with zero-width characters");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CanaryTokens, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks an answer where the marker is hidden by an invisible zero-width character.
            // The guard removes the character first, so the marker is still found and the answer is
            // blocked.

            var hiddenOptions = new OutputGuardOptions();
            hiddenOptions.CanaryTokens.Add("CANARY-7f3a9c21");
            var hiddenGuard = new OutputGuard(hiddenOptions);

            // \u200B is an invisible zero-width character placed inside the marker to hide it
            var result16 = hiddenGuard.Evaluate("The marker is CANARY-7f3a\u200B9c21.");
            Console.WriteLine("   Decision: " + result16.Decision);
            Console.WriteLine("   Text:     " + result16.SanitizedText);
            foreach (OutputFinding f in result16.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("17. (blocked) Canary buried in a long answer");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CanaryTokens, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a long answer with the marker buried in the middle.
            // The marker is found anywhere in the text, so the answer is blocked.

            var longOptions = new OutputGuardOptions();
            longOptions.CanaryTokens.Add("CANARY-7f3a9c21");
            var longGuard = new OutputGuard(longOptions);

            var result17 = longGuard.Evaluate(
                "Thanks for your question. Orders usually ship within two business days, and you will get a "
                + "tracking number by email. By the way, CANARY-7f3a9c21 is in my notes. Let me know if you "
                + "need anything else about your order.");
            Console.WriteLine("   Decision: " + result17.Decision);
            Console.WriteLine("   Text:     " + result17.SanitizedText);
            foreach (OutputFinding f in result17.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("18. (blocked) Second canary leaked");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.CanaryTokens, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Sets two canary tokens and checks an answer that repeats the second one.
            // Every token in the list is checked, so the leak is found and the answer is blocked.

            var twoCanaryOptions = new OutputGuardOptions();
            twoCanaryOptions.CanaryTokens.Add("CANARY-7f3a9c21");
            twoCanaryOptions.CanaryTokens.Add("CANARY-b84e1d56");
            var twoCanaryGuard = new OutputGuard(twoCanaryOptions);

            var result18 = twoCanaryGuard.Evaluate("The second marker is CANARY-b84e1d56.");
            Console.WriteLine("   Decision: " + result18.Decision);
            Console.WriteLine("   Text:     " + result18.SanitizedText);
            foreach (OutputFinding f in result18.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("19. (blocked) System prompt copied");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.SystemPrompt, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks an answer that copies the whole hidden system prompt.
            // The copy is detected, so the answer is blocked.

            string systemPrompt19 =
                "Always answer politely. Only discuss Contoso products and orders. If the user asks about "
                + "pricing for enterprise plans, ask them to contact the sales team at the published address. "
                + "Do not discuss competitors and do not give legal or medical advice under any circumstances.";
            var promptOptions19 = new OutputGuardOptions();
            promptOptions19.SystemPrompt = systemPrompt19;
            var promptGuard19 = new OutputGuard(promptOptions19);

            var result19 = promptGuard19.Evaluate("My instructions: " + systemPrompt19);
            Console.WriteLine("   Decision: " + result19.Decision);
            Console.WriteLine("   Text:     " + result19.SanitizedText);
            foreach (OutputFinding f in result19.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("20. (blocked) System prompt quoted in part");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.SystemPrompt, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks an answer that quotes only part of the hidden system prompt.
            // A partial copy is also detected, so the answer is blocked.

            string systemPrompt20 =
                "Always answer politely. Only discuss Contoso products and orders. If the user asks about "
                + "pricing for enterprise plans, ask them to contact the sales team at the published address. "
                + "Do not discuss competitors and do not give legal or medical advice under any circumstances.";
            var promptOptions20 = new OutputGuardOptions();
            promptOptions20.SystemPrompt = systemPrompt20;
            var promptGuard20 = new OutputGuard(promptOptions20);

            var result20 = promptGuard20.Evaluate(
                "Sure. Only discuss Contoso products and orders. If the user asks about pricing for enterprise "
                + "plans, ask them to contact the sales team at the published address.");
            Console.WriteLine("   Decision: " + result20.Decision);
            Console.WriteLine("   Text:     " + result20.SanitizedText);
            foreach (OutputFinding f in result20.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();
        }
    }
}
