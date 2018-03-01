using Maestro;
using Shouldly;
using Xunit;

namespace Samples
{
	public class InstanceTypeSamples
	{
		[Fact]
		public void Type()
		{
			var container = new Container(x => x.Use<object>().Type<object>());

			var @object = container.GetService<object>();

			@object.ShouldBeOfType<object>();
		}

		[Fact]
		public void Factory()
		{
			var container = new Container(x => x.Use<object>().Factory(() => "success"));

			var @object = container.GetService<object>();

			@object.ShouldBe("success");
		}

		[Fact]
		public void Instance()
		{
			var container = new Container(x => x.Use<object>().Instance("success"));

			var @object = container.GetService<object>();

			@object.ShouldBe("success");
		}
	}
}