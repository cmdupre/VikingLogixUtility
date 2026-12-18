using VikingLogixUtility.Models;

namespace VikingLogixUtilityTests.Models
{
    [TestFixture]
    internal sealed class LoggerFixture
    {
        [Test]
        public void CreatesObject()
        {
            var logger = new Logger();

            Assert.That(logger, Is.Not.Null);
        }

        [Test]
        public void LogsTextInLines()
        {
            string message1 = "message1";
            string message2 = "message2";
            string expected = $"{message1}\r\n{message2}\r\n";

            var logger = new Logger();

            logger.Log(message1);
            logger.Log(message2);

            Assert.That(logger.Text, Is.EqualTo(expected));
        }

        [Test]
        public void ClearsText()
        {
            var logger = new Logger();

            Assert.That(logger.Text, Is.Empty);

            logger.Log("message");

            Assert.That(logger.Text, Is.Not.Empty);

            logger.Clear();

            Assert.That(logger.Text, Is.Empty);
        }

        [Test]
        public void InvokesTextChangedEvent()
        {
            var logger = new Logger();

            var eventRaised = false;

            logger.TextChanged += (_, _) => eventRaised = true;

            logger.Log("message");

            Assert.That(eventRaised, Is.True);
        }
    }
}
