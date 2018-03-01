using Maestro;
using Shouldly;
using Xunit;

namespace Samples
{
	public class InterceptorSamples
	{
		[Fact]
		public void SetProperty()
		{
			var container = new Container(x =>
			{
				x.Use<Target>().Self().SetProperty(_ => _.Dependency);
				x.Use<object>().Instance("success");
			});

			var target = container.GetService<Target>();

			target.Dependency.ShouldBe("success");
		}

		[Fact]
		public void Decorate()
		{
			var container = new Container(x => x.Use<Target>().Self().Intercept(_ => _.Dependency = "success"));

			var target = container.GetService<Target>();

			target.Dependency.ShouldBe("success");
		}

		[Fact]
		public void Intercept()
		{
			var target1 = new Target();
			var container = new Container(x => x.Use<Target>().Factory(() => target1).Intercept(_ => new Target { Dependency = target1 }));

			var target2 = container.GetService<Target>();

			target2.Dependency.ShouldBe(target1);
		}

		private class Target
		{
			public object Dependency { get; set; }
		}
	}
}