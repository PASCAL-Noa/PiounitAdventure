using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestUnit
{
    public class TestMenu
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        [TestCase(0, 3, 2)]
        [TestCase(1, 3, 0)]
        [TestCase(2, 3, 1)]
        public void IndexSelectionMenuOption(int selectedIndex, int optionCount, int requested)
        {
            selectedIndex = (selectedIndex - 1 + optionCount) % optionCount;
            Assert.That(selectedIndex, Is.EqualTo(requested));
        }
    }
}
