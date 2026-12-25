using Xunit;
using Todo.Core;
using System.Linq;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");

            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }

        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");

            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");

            var found = list.Find("buy").ToList();

            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void Save_CreatesJsonFile()
        {
            var list = new TodoList();
            list.Add("Buy milk");

            string path = Path.GetTempFileName();

            try
            {
                list.Save(path);

                Assert.True(File.Exists(path));
                Assert.Contains("Buy milk", File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Load_RestoresTasks()
        {
            var list = new TodoList();
            var item = list.Add("Read book");
            item.MarkDone();

            string path = Path.GetTempFileName();

            try
            {
                list.Save(path);

                var loadedList = new TodoList();
                loadedList.Load(path);

                Assert.Equal(1, loadedList.Count);
                Assert.Equal(item.Id, loadedList.Items[0].Id);
                Assert.Equal("Read book", loadedList.Items[0].Title);
                Assert.True(loadedList.Items[0].IsDone);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}