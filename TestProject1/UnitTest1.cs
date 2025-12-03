using WindowsFormsApp1;
namespace TestProject1
{
    [TestFixture]
    public class LoginTests
    {
        private LoginManager loginManager;

        [SetUp]
        public void Setup()
        {
            loginManager = new LoginManager("admin", "123");
        }

        [Test]
        [TestCase("", "")]
        public void ValidateCredentials_BothFieldsEmpty_ReturnsBothEmpty(string username, string password)
        {
            var result = loginManager.ValidateCredentials(username, password);
            Assert.That(result, Is.EqualTo(LoginResult.BothEmpty));
        }

        [Test]
        [TestCase("", "123")]
        [TestCase("admin", "")]
        public void ValidateCredentials_OneFieldEmpty_ReturnsOneEmpty(string username, string password)
        {
            var result = loginManager.ValidateCredentials(username, password);
            Assert.That(result, Is.EqualTo(LoginResult.OneEmpty));
        }

        [Test]
        [TestCase("admin", "123")]
        public void ValidateCredentials_BothCorrect_ReturnsSuccess(string username, string password)
        {
            var result = loginManager.ValidateCredentials(username, password);
            Assert.That(result, Is.EqualTo(LoginResult.Success));
        }

        [Test]
        [TestCase("wronguser", "wrongpass")]
        [TestCase("user123", "pass456")]
        public void ValidateCredentials_BothIncorrect_ReturnsBothIncorrect(string username, string password)
        {
            var result = loginManager.ValidateCredentials(username, password);
            Assert.That(result, Is.EqualTo(LoginResult.BothIncorrect));
        }

        [Test]
        [TestCase("admin", "wrongpass")]
        [TestCase("wronguser", "123")]
        public void ValidateCredentials_OneCorrect_ReturnsOneCorrect(string username, string password)
        {
            var result = loginManager.ValidateCredentials(username, password);
            Assert.That(result, Is.EqualTo(LoginResult.OneCorrect));
        }

        [Test]
        public void ValidateCredentials_CustomCredentials_WorksCorrectly()
        {
            var customManager = new LoginManager("taha", "secure123");
            var result = customManager.ValidateCredentials("taha", "secure123");
            Assert.That(result, Is.EqualTo(LoginResult.Success));
        }
    }
}