using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Testing
{
    [TestFixture]
    public class TestFixture
    {
        [OneTimeSetUp]
        public void SetUp()
        {
            MockObjectFactory.CreateContainer();
        }
    }
}
