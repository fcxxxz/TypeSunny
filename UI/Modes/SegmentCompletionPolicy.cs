namespace TypeSunny.UI.Modes
{
    /// <summary>
    /// 段尾结算判定：输入到达段尾后，是否允许结束本段并进入结算流程。
    /// 普通跟打、看打、字帖、临摹四种输入路径共用同一套策略，避免各自维护尾字判定导致行为不一致。
    /// </summary>
    internal static class SegmentCompletionPolicy
    {
        /// <param name="inputLength">已上屏的输入字数（按文本元素计，不含 IME 未上屏的组合串）</param>
        /// <param name="targetLength">本段目标字数</param>
        /// <param name="tailMatched">
        /// 段尾是否已匹配目标：普通跟打/字帖/临摹模式为末字是否正确；
        /// 看打模式（IsLookingType）为原有的模糊尾判（末 3 字 + 长度容差）结果。
        /// </param>
        /// <param name="disableBackspaceInEffect">“禁用回改”当前是否实际生效（赛文类文本源不受限制）</param>
        /// <param name="allowShorterInput">
        /// 是否允许少于目标字数的输入也能结算。看打模式沿用原有模糊尾判（允许少打少量字后按尾部匹配结算），故为 true；
        /// 普通跟打/字帖/临摹模式要求输入长度必须到达段长。
        /// </param>
        public static bool ShouldFinish(
            int inputLength,
            int targetLength,
            bool tailMatched,
            bool disableBackspaceInEffect,
            bool allowShorterInput = false)
        {
            if (targetLength <= 0)
                return false;

            bool lengthReached = inputLength >= targetLength;
            if (lengthReached && tailMatched)
                return true;

            if (allowShorterInput && tailMatched)
                return true;

            // 禁用回改时用户无法回删修正尾字：若仍坚持“尾字必须打对才结算”，
            // 尾字打错后输入会永久卡在段尾（无法继续、无法退格、无法结算）。
            // 此时与段中错字保持一致：尾字计入错字统计，输入长度到达段尾后正常结算本段。
            return disableBackspaceInEffect && lengthReached;
        }
    }
}
