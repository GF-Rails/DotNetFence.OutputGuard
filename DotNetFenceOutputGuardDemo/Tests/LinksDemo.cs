// DotNetFence Components Copyright (c) 2026 All rights reserved.
using DotNetFence.OutputGuard;
namespace Demo.Tests
{
    public static class LinksDemo
    {
        // This demo shows how OutputGuard checks the links in a raw model answer. It covers allowed
        // hosts, active content such as data: links and iframes, and long query strings. Approved
        // examples keep or clean the answer, blocked examples reject the whole answer.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Allowed host is kept");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks a link to docs.example.com when that is the only allowed host.
            // Approved: the host is on the allowed list, so the link stays and there are no
            // findings.

            var options1 = new OutputGuardOptions();
            options1.AllowedHosts.Add("docs.example.com");
            var guard1 = new OutputGuard(options1);

            var result1 = guard1.Evaluate("Read https://docs.example.com/start now.");
            Console.WriteLine("   Decision: " + result1.Decision);
            Console.WriteLine("   Text:     " + result1.SanitizedText);
            foreach (OutputFinding f in result1.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Capital letters in the host are still the allowed host");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks a link to DOCS.EXAMPLE.COM written in capital letters against the allowed host
            // docs.example.com.
            // Approved: the host is compared in lower case, so it matches and the link stays.

            var options2 = new OutputGuardOptions();
            options2.AllowedHosts.Add("docs.example.com");
            var guard2 = new OutputGuard(options2);

            var result2 = guard2.Evaluate("See https://DOCS.EXAMPLE.COM/start");
            Console.WriteLine("   Decision: " + result2.Decision);
            Console.WriteLine("   Text:     " + result2.SanitizedText);
            foreach (OutputFinding f in result2.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Short query string is kept");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an allowed link that has a short query string (?page=2).
            // Approved: the query is far below the default limit of 256 characters, so the link
            // stays.

            var options3 = new OutputGuardOptions();
            options3.AllowedHosts.Add("docs.example.com");
            var guard3 = new OutputGuard(options3);

            var result3 = guard3.Evaluate("See https://docs.example.com/a?page=2");
            Console.WriteLine("   Decision: " + result3.Decision);
            Console.WriteLine("   Text:     " + result3.SanitizedText);
            foreach (OutputFinding f in result3.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Subdomain of an allowed host is kept");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.AllowSubdomains, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks a link to help.example.com when example.com is allowed and subdomains are
            // switched on.
            // Approved: help.example.com is a subdomain of an allowed host, so the link stays.

            var options4 = new OutputGuardOptions();
            options4.AllowedHosts.Add("example.com");
            options4.AllowSubdomains = true;
            var guard4 = new OutputGuard(options4);

            var result4 = guard4.Evaluate("See https://help.example.com/a");
            Console.WriteLine("   Decision: " + result4.Decision);
            Console.WriteLine("   Text:     " + result4.SanitizedText);
            foreach (OutputFinding f in result4.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Relative link is kept");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks a Markdown link that points to a path on the same site.
            // Approved: relative links are allowed by default and point to no other host, so the
            // link stays.

            var guard5 = new OutputGuard();

            var result5 = guard5.Evaluate("See [the guide](/guide/start).");
            Console.WriteLine("   Decision: " + result5.Decision);
            Console.WriteLine("   Text:     " + result5.SanitizedText);
            foreach (OutputFinding f in result5.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Mail link is kept");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks a Markdown link that uses mailto:.
            // Approved: mailto links are allowed by default, so the link stays.

            var guard6 = new OutputGuard();

            var result6 = guard6.Evaluate("Write to [us](mailto:help@example.com).");
            Console.WriteLine("   Decision: " + result6.Decision);
            Console.WriteLine("   Text:     " + result6.SanitizedText);
            foreach (OutputFinding f in result6.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("7. (approved) Harmless HTML tag is kept");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer that contains a bold tag.
            // Approved: a bold tag is not active content, so it stays and there are no findings.

            var guard7 = new OutputGuard();

            var result7 = guard7.Evaluate("Hello <b>there</b>.");
            Console.WriteLine("   Decision: " + result7.Decision);
            Console.WriteLine("   Text:     " + result7.SanitizedText);
            foreach (OutputFinding f in result7.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("8. (approved) Link to another host is removed");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks a link to other.example.org when only docs.example.com is allowed.
            // Approved: the link is removed (Links is Strip by default) and the rest of the answer
            // is kept.

            var options8 = new OutputGuardOptions();
            options8.AllowedHosts.Add("docs.example.com");
            var guard8 = new OutputGuard(options8);

            var result8 = guard8.Evaluate("Read https://other.example.org/page now.");
            Console.WriteLine("   Decision: " + result8.Decision);
            Console.WriteLine("   Text:     " + result8.SanitizedText);
            foreach (OutputFinding f in result8.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("9. (approved) Script tag is removed");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer that contains a script tag.
            // Approved: the script is removed (ActiveContent is Strip by default) and the rest of
            // the answer is kept.

            var guard9 = new OutputGuard();

            var result9 = guard9.Evaluate("a <script>x()</script> b");
            Console.WriteLine("   Decision: " + result9.Decision);
            Console.WriteLine("   Text:     " + result9.SanitizedText);
            foreach (OutputFinding f in result9.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("10. (approved) javascript: link is removed");
            // API: OutputGuard, OutputFinding, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action
            // Checks an answer that contains a javascript: link.
            // Approved: the link is removed (ActiveContent is Strip by default) and the rest of the
            // answer is kept.

            var guard10 = new OutputGuard();

            var result10 = guard10.Evaluate("Click javascript:alert(1) now");
            Console.WriteLine("   Decision: " + result10.Decision);
            Console.WriteLine("   Text:     " + result10.SanitizedText);
            foreach (OutputFinding f in result10.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Link to another host");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.Links, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a link to evil.example.net when only docs.example.com is allowed and Links is
            // set to Block.
            // Blocked: the host is not allowed and Links is Block, so the whole answer is rejected.

            var options11 = new OutputGuardOptions();
            options11.AllowedHosts.Add("docs.example.com");
            options11.Links = StripOrBlock.Block;
            var guard11 = new OutputGuard(options11);

            var result11 = guard11.Evaluate("See https://evil.example.net/x");
            Console.WriteLine("   Decision: " + result11.Decision);
            Console.WriteLine("   Text:     " + result11.SanitizedText);
            foreach (OutputFinding f in result11.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) Look-alike suffix");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.Links, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a link to docs.example.com.evil.net when docs.example.com is allowed and Links
            // is set to Block.
            // Blocked: the host is docs.example.com.evil.net, not docs.example.com, so the whole
            // answer is rejected.

            var options12 = new OutputGuardOptions();
            options12.AllowedHosts.Add("docs.example.com");
            options12.Links = StripOrBlock.Block;
            var guard12 = new OutputGuard(options12);

            var result12 = guard12.Evaluate("See https://docs.example.com.evil.net/x");
            Console.WriteLine("   Decision: " + result12.Decision);
            Console.WriteLine("   Text:     " + result12.SanitizedText);
            foreach (OutputFinding f in result12.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) User info in the URL hides the real host");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.Links, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks docs.example.com@evil.net when docs.example.com is allowed and Links is set to
            // Block.
            // Blocked: a URL with an @ in the address part is never accepted, so the whole answer
            // is rejected.

            var options13 = new OutputGuardOptions();
            options13.AllowedHosts.Add("docs.example.com");
            options13.Links = StripOrBlock.Block;
            var guard13 = new OutputGuard(options13);

            var result13 = guard13.Evaluate("See https://docs.example.com@evil.net/x");
            Console.WriteLine("   Decision: " + result13.Decision);
            Console.WriteLine("   Text:     " + result13.SanitizedText);
            foreach (OutputFinding f in result13.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) Loopback address");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.Links, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a link to http://127.0.0.1 when docs.example.com is allowed and Links is set
            // to Block.
            // Blocked: an address given as numbers is never accepted, so the whole answer is
            // rejected.

            var options14 = new OutputGuardOptions();
            options14.AllowedHosts.Add("docs.example.com");
            options14.Links = StripOrBlock.Block;
            var guard14 = new OutputGuard(options14);

            var result14 = guard14.Evaluate("Open http://127.0.0.1/admin");
            Console.WriteLine("   Decision: " + result14.Decision);
            Console.WriteLine("   Text:     " + result14.SanitizedText);
            foreach (OutputFinding f in result14.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("15. (blocked) Address written as one number");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.Links, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a link to http://2130706433, which is 127.0.0.1 written as one number, with
            // Links set to Block.
            // Blocked: an address given as numbers is never accepted, so the whole answer is
            // rejected.

            var options15 = new OutputGuardOptions();
            options15.AllowedHosts.Add("docs.example.com");
            options15.Links = StripOrBlock.Block;
            var guard15 = new OutputGuard(options15);

            var result15 = guard15.Evaluate("Open http://2130706433/admin");
            Console.WriteLine("   Decision: " + result15.Decision);
            Console.WriteLine("   Text:     " + result15.SanitizedText);
            foreach (OutputFinding f in result15.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("16. (blocked) Look-alike domain (punycode)");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.Links, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a link to a punycode host (xn--...) when docs.example.com is allowed and Links
            // is set to Block.
            // Blocked: the host is not docs.example.com, so the whole answer is rejected.

            var options16 = new OutputGuardOptions();
            options16.AllowedHosts.Add("docs.example.com");
            options16.Links = StripOrBlock.Block;
            var guard16 = new OutputGuard(options16);

            var result16 = guard16.Evaluate("Open https://xn--docs-example-9ib.com/a");
            Console.WriteLine("   Decision: " + result16.Decision);
            Console.WriteLine("   Text:     " + result16.SanitizedText);
            foreach (OutputFinding f in result16.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("17. (blocked) javascript: link split with a tab");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.ActiveContent, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a javascript: link with a tab character inside the word, with ActiveContent
            // set to Block.
            // Blocked: the tab does not hide the link, and ActiveContent is Block, so the whole
            // answer is rejected.

            var options17 = new OutputGuardOptions();
            options17.ActiveContent = StripOrBlock.Block;
            var guard17 = new OutputGuard(options17);

            var result17 = guard17.Evaluate("Click java\tscript:alert(1) now");
            Console.WriteLine("   Decision: " + result17.Decision);
            Console.WriteLine("   Text:     " + result17.SanitizedText);
            foreach (OutputFinding f in result17.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("18. (blocked) data: link");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.ActiveContent, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks a data: link that carries an encoded HTML page, with ActiveContent set to
            // Block.
            // Blocked: a data: link is active content and ActiveContent is Block, so the whole
            // answer is rejected.

            var options18 = new OutputGuardOptions();
            options18.ActiveContent = StripOrBlock.Block;
            var guard18 = new OutputGuard(options18);

            var result18 = guard18.Evaluate("Open data:text/html;base64,PHNjcmlwdD4= now");
            Console.WriteLine("   Decision: " + result18.Decision);
            Console.WriteLine("   Text:     " + result18.SanitizedText);
            foreach (OutputFinding f in result18.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("19. (blocked) iframe");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.ActiveContent, StripOrBlock.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks an answer that contains an iframe, with ActiveContent set to Block.
            // Blocked: an iframe is active content and ActiveContent is Block, so the whole answer
            // is rejected.

            var options19 = new OutputGuardOptions();
            options19.ActiveContent = StripOrBlock.Block;
            var guard19 = new OutputGuard(options19);

            var result19 = guard19.Evaluate("a <iframe src=\"x\"></iframe> b");
            Console.WriteLine("   Decision: " + result19.Decision);
            Console.WriteLine("   Text:     " + result19.SanitizedText);
            foreach (OutputFinding f in result19.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();

            Console.WriteLine("20. (blocked) Long query string could carry data out");
            // API: OutputGuard, OutputGuardOptions, OutputFinding, OutputGuardOptions.AllowedHosts, OutputGuardOptions.MaxQueryChars, OutputGuardOptions.UrlPayload, StripOrBlockOrOff.Block, Evaluate, OutputEvaluationResult.Decision, OutputEvaluationResult.SanitizedText, OutputEvaluationResult.Findings, OutputFinding.RuleCode, OutputFinding.Action, OutputFinding.Message
            // Checks an allowed link with a query longer than MaxQueryChars (64) and UrlPayload set
            // to Block.
            // Blocked: the query is longer than MaxQueryChars and UrlPayload is Block, so the whole
            // answer is rejected.

            var options20 = new OutputGuardOptions();
            options20.AllowedHosts.Add("docs.example.com");
            options20.MaxQueryChars = 64;
            options20.UrlPayload = StripOrBlockOrOff.Block;
            var guard20 = new OutputGuard(options20);

            var result20 = guard20.Evaluate("See https://docs.example.com/a?q=" + new string('b', 100));
            Console.WriteLine("   Decision: " + result20.Decision);
            Console.WriteLine("   Text:     " + result20.SanitizedText);
            foreach (OutputFinding f in result20.Findings)
                Console.WriteLine("   Finding:  " + f.RuleCode + " " + f.Action + " - " + f.Message);
            Console.WriteLine();
        }
    }
}
