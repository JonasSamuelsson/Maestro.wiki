using Maestro;
using Shouldly;
using Xunit;

namespace Samples
{
	public class LifetimeSamples
	{
		[Fact]
		public void Transient()
		{
			var container = new Container(x => x.Use<object>().Self());

			var object1 = container.GetService<object>();
			var object2 = container.GetService<object>();

			object1.ShouldNotBe(object2);
		}

		[Fact]
		public void Singleton()
		{
			var container = new Container(x => x.Use<object>().Self().Lifetime.Singleton());

			var object1 = container.GetService<object>();
			var object2 = container.GetService<object>();

			object1.ShouldBe(object2);
		}

		[Fact]
		public void Scoped()
		{
			var container = new Container(x => x.Use<object>().Self().Lifetime.ContainerScoped());
			var childContainer = container.GetChildContainer();

			var object1 = container.GetService<object>();
			var object2 = container.GetService<object>();
			var childObject1 = childContainer.GetService<object>();
			var childObject2 = childContainer.GetService<object>();

			object1.ShouldBe(object2);
			object1.ShouldNotBe(childObject1);
			childObject1.ShouldBe(childObject2);
		}
	}
}
