using Amazon.EC2.Model;
using BlogSite.WxApi.WxServices;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Testing.WxService
{
    public class JwtTests
    {
        [Test]
        public void ShallConvertUsernameToJwt()
        {
            string user = "Jingda";
            JwtService jwtService = new JwtService(JwtService.ReadWriteRsa());
            var jwt = jwtService.CreateJwtByUsername("Jingda");
            var actual = jwtService.GetUserNameByJwt(jwt);
            Assertor.AreEqual(user, actual);

            JwtService jwtService1 = new JwtService(JwtService.ReadOnlyRsa());
            var actual2 = jwtService1.GetUserNameByJwt(jwt);
            Assertor.AreEqual(user, actual2);

        }

        [Test]
        [Ignore("this UT is to generate key pairs")]
        public void PrintRSA()
        {
            RSA rsa = RSA.Create();
            using (FileStream fs = new("./full.pem", FileMode.OpenOrCreate))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(rsa.ExportRSAPrivateKeyPem());
            }
            using (FileStream fs = new("./public.pem", FileMode.OpenOrCreate))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(rsa.ExportRSAPublicKeyPem());
            }


        }
    }
}
