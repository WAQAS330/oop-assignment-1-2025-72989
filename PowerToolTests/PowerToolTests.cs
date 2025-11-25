using Xunit;

namespace PowerToolTests
{
    public class PowerToolUnitTests
    {
        [Fact]
        public void Borrow_ShouldSetBorrowedToTrue()
        {
            var tool = new PowerTool("Makita", "XFD131", "Drill", "123", 20, false);
            tool.Borrow();
            Assert.True(tool.CheckBorrowed());
        }

        [Fact]
        public void ReturnTool_ShouldSetBorrowedToFalse()
        {
            var tool = new PowerTool("Makita", "XFD131", "Drill", "123", 20, true);
            tool.ReturnTool();
            Assert.False(tool.CheckBorrowed());
        }

        [Fact]
        public void ChangePrice_ShouldUpdatePrice()
        {
            var tool = new PowerTool("Makita", "XFD131", "Drill", "123", 20, false);
            tool.ChangePrice(50);
            Assert.Equal(50, tool.CheckPrice());
        }

        [Fact]
        public void CheckPrice_ShouldReturnCorrectValue()
        {
            var tool = new PowerTool("Makita", "XFD131", "Drill", "123", 45.5, false);
            Assert.Equal(45.5, tool.CheckPrice());
        }

        [Fact]
        public void CheckBorrowed_ShouldReturnCorrectStatus()
        {
            var tool = new PowerTool("Makita", "XFD131", "Drill", "123", 20, true);
            Assert.True(tool.CheckBorrowed());
        }

        [Fact]
        public void Constructor_ShouldAssignCorrectValues()
        {
            var tool = new PowerTool("Ryobi", "R500", "Saw", "R123", 30, false);
            Assert.Equal("Ryobi", tool.Manufacturer);
            Assert.Equal("R500", tool.Model);
            Assert.Equal("Saw", tool.ToolType);
        }

        [Fact]
        public void ConstructorEssential_ShouldSetDefaults()
        {
            var tool = new PowerTool("Bosch");
            Assert.Equal("Bosch", tool.Model);
            Assert.Equal("UNSPECIFIED", tool.Manufacturer);
            Assert.Equal("GENERAL", tool.ToolType);
        }
    }
}
