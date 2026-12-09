using System;
using TypeSunny.UI.Modes;

namespace TypeSunny.Tests
{
    internal static class SegmentCompletionPolicyTests
    {
        private static int _failures;

        private static int Main()
        {
            Run("length not reached returns false", LengthNotReachedReturnsFalse);
            Run("length reached with matched tail returns true", LengthReachedWithMatchedTailReturnsTrue);
            Run("length reached with wrong tail and disabled backspace returns true", LengthReachedWithWrongTailAndDisabledBackspaceReturnsTrue);
            Run("length reached with wrong tail and editable input returns false", LengthReachedWithWrongTailAndEditableInputReturnsFalse);
            Run("allowShorterInput accepts matched tail shorter than target", AllowShorterInputAcceptsMatchedTail);
            Run("allowShorterInput keeps wrong tail unfinished while short", AllowShorterInputKeepsWrongTailUnfinished);
            Run("allowShorterInput with reached length and disabled backspace returns true", AllowShorterInputLengthReachedWrongTailDisabledBackspaceReturnsTrue);
            Run("non-positive target length never finishes", NonPositiveTargetLengthNeverFinishes);
            Run("over-length input with disabled backspace and wrong tail returns true", OverLengthWrongTailDisabledBackspaceReturnsTrue);
            Run("over-length input with matched tail returns true", OverLengthMatchedTailReturnsTrue);
            Run("default allowShorterInput is false", DefaultAllowShorterInputIsFalse);

            if (_failures == 0)
            {
                Console.WriteLine("All SegmentCompletionPolicy tests passed.");
                return 0;
            }

            Console.WriteLine(_failures + " SegmentCompletionPolicy test(s) failed.");
            return 1;
        }

        private static void LengthNotReachedReturnsFalse()
        {
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(4, 5, false, false));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(4, 5, true, false));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(4, 5, true, true));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(0, 5, false, true));
        }

        private static void LengthReachedWithMatchedTailReturnsTrue()
        {
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(5, 5, true, false));
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(5, 5, true, true));
        }

        // Core regression target: when disabled backspace is in effect the user cannot delete a
        // wrong tail character, so the segment must still be allowed to finish once the input
        // length reaches the segment length.
        private static void LengthReachedWithWrongTailAndDisabledBackspaceReturnsTrue()
        {
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(5, 5, false, true));
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(10, 10, false, true));
        }

        // Existing behavior must be preserved: editable input waits for the user to correct the
        // tail character instead of finishing with a wrong last word.
        private static void LengthReachedWithWrongTailAndEditableInputReturnsFalse()
        {
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(5, 5, false, false));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(10, 10, false, false));
        }

        private static void AllowShorterInputAcceptsMatchedTail()
        {
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(4, 5, true, false, true));
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(4, 5, true, true, true));
        }

        private static void AllowShorterInputKeepsWrongTailUnfinished()
        {
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(4, 5, false, true, true));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(2, 5, false, false, true));
        }

        private static void AllowShorterInputLengthReachedWrongTailDisabledBackspaceReturnsTrue()
        {
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(5, 5, false, true, true));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(5, 5, false, false, true));
        }

        private static void NonPositiveTargetLengthNeverFinishes()
        {
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(0, 0, false, false));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(1, 0, true, true));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(0, -3, true, true));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(1, -1, true, true, true));
        }

        // IME commits more than one character at once (or the user types past the segment end):
        // with disabled backspace the wrong tail must not trap the input at the segment end.
        private static void OverLengthWrongTailDisabledBackspaceReturnsTrue()
        {
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(7, 5, false, true));
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(7, 5, false, true, true));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(7, 5, false, false));
        }

        private static void OverLengthMatchedTailReturnsTrue()
        {
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(7, 5, true, false));
            AssertTrue(SegmentCompletionPolicy.ShouldFinish(9, 5, true, true));
        }

        // Normal/copybook/tracing modes call ShouldFinish without the optional argument; they
        // must never finish before the input length reaches the segment length.
        private static void DefaultAllowShorterInputIsFalse()
        {
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(2, 10, true, true));
            AssertFalse(SegmentCompletionPolicy.ShouldFinish(9, 10, true, false));
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                Console.WriteLine("PASS: " + name);
            }
            catch (Exception ex)
            {
                _failures++;
                Console.WriteLine("FAIL: " + name);
                Console.WriteLine(ex.Message);
            }
        }

        private static void AssertTrue(bool condition)
        {
            if (!condition)
                throw new Exception("Expected true, got false.");
        }

        private static void AssertFalse(bool condition)
        {
            if (condition)
                throw new Exception("Expected false, got true.");
        }
    }
}
