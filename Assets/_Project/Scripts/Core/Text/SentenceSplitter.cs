using System.Collections.Generic;

namespace ApoGirl.Core.Text
{
    /// <summary>
    /// 글 한 컷을 문장으로 나눈다 (엔딩 자막이 한 문장씩 떠오르게). 마침표·물음표·느낌표 뒤 빈칸에서 나누고,
    /// 따옴표 안에서는 나누지 않는다. 닫는 따옴표는 앞 문장에 붙는다. 말줄임표(…)로는 나누지 않는다.
    /// </summary>
    public static class SentenceSplitter
    {
        public static List<string> Split(string text)
        {
            var sentences = new List<string>();
            if (string.IsNullOrWhiteSpace(text))
            {
                return sentences;
            }

            var start = 0;
            var quote = '\0';
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c == '\'' || c == '"')
                {
                    if (quote == '\0') quote = c;
                    else if (quote == c) quote = '\0';
                }

                if (quote != '\0' || i + 1 >= text.Length || !char.IsWhiteSpace(text[i + 1]))
                {
                    continue;
                }

                // 문장 끝: 마침표류, 또는 마침표류 바로 뒤에 닫힌 따옴표
                var last = (c == '\'' || c == '"') && i > start ? text[i - 1] : c;
                if (last == '.' || last == '?' || last == '!')
                {
                    Add(sentences, text.Substring(start, i + 1 - start));
                    start = i + 1;
                }
            }

            Add(sentences, text.Substring(start));
            return sentences;
        }

        private static void Add(List<string> sentences, string sentence)
        {
            sentence = sentence.Trim();
            if (sentence.Length > 0)
            {
                sentences.Add(sentence);
            }
        }

        /// <summary>한 줄이 maxChars보다 길면 문장 사이에서 줄을 바꾼다 (낱말 가운데서 끊기지 않게). 문장은 나누지 않는다.</summary>
        public static string Wrap(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxChars)
            {
                return text;
            }

            var result = new System.Text.StringBuilder();
            var line = 0;
            foreach (var sentence in Split(text))
            {
                if (line > 0 && line + 1 + sentence.Length > maxChars)
                {
                    result.Append('\n');
                    line = 0;
                }
                else if (line > 0)
                {
                    result.Append(' ');
                    line++;
                }

                result.Append(sentence);
                line += sentence.Length;
            }

            return result.ToString();
        }
    }
}
