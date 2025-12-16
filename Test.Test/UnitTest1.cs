using Test.App;

namespace Test.Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Repo repo = new();

            var item = repo.AddItem("Item1", "Description1");
            Assert.IsNotNull(item);
            Assert.That(item.Name, Is.EqualTo("Item1"));
            Assert.That(item.Description, Is.EqualTo("Description1"));
            Assert.That(item.Id, Is.EqualTo(1));

            var fetchedItem = repo.GetItem(item.Id);
            Assert.That(item, Is.EqualTo(fetchedItem));
        }
    }
}