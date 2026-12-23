using ApoGirl.Core.Text;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>엔딩 자막을 한 문장씩 나누기.</summary>
    public sealed class SentenceSplitterTests
    {
        [Test]
        public void Split_CutsAfterSentenceEnds()
        {
            CollectionAssert.AreEqual(new[] { "무서웠고, 웃었고, 배고팠다.", "다 맞는 말이었다." }, SentenceSplitter.Split("무서웠고, 웃었고, 배고팠다. 다 맞는 말이었다."));
            CollectionAssert.AreEqual(new[] { "마침표가 없어도" }, SentenceSplitter.Split("마침표가 없어도"));
            CollectionAssert.IsEmpty(SentenceSplitter.Split(" "));
        }

        [Test]
        public void Split_KeepsQuotesWhole()
        {
            CollectionAssert.AreEqual(new[] { "교관이 물었다.", "\"어디서 배웠니? 말해 봐.\"", "\"보건실에서요.\"" }, SentenceSplitter.Split("교관이 물었다. \"어디서 배웠니? 말해 봐.\" \"보건실에서요.\""));
            CollectionAssert.AreEqual(new[] { "마지막 장에는 '고마워요'라고만 적혀 있었다." }, SentenceSplitter.Split("마지막 장에는 '고마워요'라고만 적혀 있었다."));
        }

        [Test]
        public void Split_DoesNotCutAtEllipsisOrDecimals()
        {
            CollectionAssert.AreEqual(new[] { "아니… 98.3에 아직 소리가 남아 있었다." }, SentenceSplitter.Split("아니… 98.3에 아직 소리가 남아 있었다."));
        }

        [Test]
        public void Wrap_BreaksOnlyBetweenSentences()
        {
            Assert.AreEqual("짧은 글. 그대로.", SentenceSplitter.Wrap("짧은 글. 그대로.", 20));
            Assert.AreEqual("첫 문장이다. 둘째다.\n셋째 문장은 길다.", SentenceSplitter.Wrap("첫 문장이다. 둘째다. 셋째 문장은 길다.", 14));
        }
    }
}
