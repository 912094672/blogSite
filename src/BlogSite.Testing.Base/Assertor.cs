namespace BlogSite.Testing.Base
{
    public class Assertor
    {
        public static void AreEqual<T>(T a, object b)
        {
            Assert.That(a,Is.EqualTo(b));
        }

        public static void IsFalse(bool isTrue)
        {
            Assert.That(isTrue, Is.False);
        }

        public static void Less<T>(T a, object b)
        {
            Assert.That(a, Is.LessThan(b));
        }
    }
}
