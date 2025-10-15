using System;
using System.Threading.Tasks;
using BlogSite.Core.DbModel;
using BlogSite.Core.LogicModels;
using BlogSite.Core.Services;
using BlogSite.WxApi;
using Lamar;
using Microsoft.Extensions.Logging;
using Rhino.Mocks;
using Rhino.Mocks.Constraints;

namespace BlogSite.Testing
{
    public static class MockObjectFactory
    {
        static Container container;

        static Container Container { get {
                if (container == null)
                    CreateContainer();
                return container;
            } }
        public static void CreateContainer()
        {
            

            ServiceRegistry services = new ServiceRegistry();
            services.Scan(_ =>
            {
                _.AssemblyContainingType<ApplicationDbContext>();
                _.AssemblyContainingType<Registry>();

                _.SingleImplementationsOfInterface();
                _.WithDefaultConventions();
                _.LookForRegistries();
            });
            services.ForSingletonOf<ApplicationDbContext>().Use<MockContext>();
            services.ForSingletonOf<IUserInfoService>().Use(GetMockUserRoleRepository());
            services.For(typeof(ILogger<>)).Use(typeof(MockLogger<>));

            container = new Container(services);
        }

        public static T GetInstance<T>()
        {
            return Container.GetInstance<T>();
        }

        static IUserInfoService GetMockUserRoleRepository()
        {
            var service = MockRepository.GenerateStub<IUserInfoService>();
            service.Expect(r => r.GetCurrentUser()).Repeat.Any().Return(Task.FromResult(new UserInfo()
            {
                Name = "Test User",
                Role = "normal"
            }));
            return service;
        }

       
    }
}
