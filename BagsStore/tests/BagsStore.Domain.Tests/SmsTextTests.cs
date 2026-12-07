using BagsStore.Domain.Enums;
using BagsStore.Domain.Rules;
using Shouldly;
using Xunit;

namespace BagsStore.Domain.Tests;

public class SmsTextTests
{
    [Fact]
    public void Plain_ascii_is_gsm7_single_segment()
    {
        var a = SmsText.Analyze("Hi Ama, we received your payment of GHS 250.00. Order ABC123XYZ9.");
        a.Encoding.ShouldBe(SmsEncoding.Gsm7);
        a.Segments.ShouldBe(1);
    }

    [Fact]
    public void Gsm7_splits_at_153_characters_per_segment()
    {
        SmsText.Analyze(new string('a', 160)).Segments.ShouldBe(1);
        SmsText.Analyze(new string('a', 161)).Segments.ShouldBe(2);
        SmsText.Analyze(new string('a', 306)).Segments.ShouldBe(2);
        SmsText.Analyze(new string('a', 307)).Segments.ShouldBe(3);
    }

    [Fact]
    public void Extended_characters_count_double()
    {
        // 80 euro signs = 160 GSM characters (2 each) -> still one segment; 81 -> two.
        SmsText.Analyze(new string('€', 80)).Segments.ShouldBe(1);
        SmsText.Analyze(new string('€', 81)).Segments.ShouldBe(2);
    }

    [Fact]
    public void An_emoji_or_curly_quote_switches_to_ucs2_with_70_character_segments()
    {
        var a = SmsText.Analyze("Thanks \u2019 for shopping");   // right single quotation mark
        a.Encoding.ShouldBe(SmsEncoding.Ucs2);
        SmsText.Analyze(new string('\u2019', 70)).Segments.ShouldBe(1);
        SmsText.Analyze(new string('\u2019', 71)).Segments.ShouldBe(2);
    }
}
